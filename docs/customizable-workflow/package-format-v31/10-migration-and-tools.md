# 10. Migration and tools

This part covers how every package reaches 31 and the tools that ship with the version: the
migration from 30 (#1447), summarised here with its step-by-step detail kept on the issue; the
condition converter's logic, which ships in the Milestone 39 library built in #1447; the byte-equivalence
harness and its fixtures; the snapshot test the migration writes (#1449); the conformance suite;
the author documentation to rewrite; the satellites' work; and what moved to Milestones 40 and 41.
The engine's preview setting and dev registry are in [part 09](09-engine-and-pages.md#2-the-dev-preview-setting-and-devs-registry).
The points this part left open were
[decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1447#issuecomment-6980651765)
on 2026-11-18, and what that decision left to the build was [decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1393#issuecomment-6984396609) the same day, with
`migration-report.json`'s shape [decided too](https://github.com/Consultologist/Consultologist-Blazor/issues/1389#issuecomment-6984743967).

## 1. The migration in summary

The detail, and every later correction, is on #1447. In one paragraph: **one library rewrite from
30, chained from older versions; the comparison with 30 a way to find problems, never a gate, and
31 not required to match 30 byte for byte (§ 3); account packages
migrated and published by the operator, with hand edits made by the operator, pins moved always,
and owners told before and after.**

### 1.1 The tool

- **`WorkflowPackageMigration30To31`** in `Consultologist.PackageFormat`, beside the 24 → 25,
  25 → 26 and 27 → 28 rewriters. **It reads specVersion 30;** an older package is first raised
  through the existing chain in the same run
  ([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1447),
  [class name](https://github.com/Consultologist/Consultologist-Blazor/issues/1388#issuecomment-6957680891)).
- **Callers in Milestone 39:**
  - `scripts/migrate-workflow-package.cs --to 31`, for the public repository;
  - the operator's bulk run over account packages (§ 1.5);
  - the byte-equivalence harness (§ 3).

  #1447 also names the Editor as a caller. The Editor can't show or edit 31 packages as editable
  until Milestone 41, so **the Editor's "upgrade to 31" arrives with Milestone 41** ([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1393#issuecomment-6984396609));
  the operator's bulk migration does it in Milestone 39.
- **Output:** the migrated package as a folder (part 01's layout), a list of notices, a migration
  report, and a snapshot test (§ 4). The shape of the result matches the earlier rewriters', so
  every caller treats every rung alike.
- **The migration never writes an unknown member** ([part 01](01-files-and-scopes.md)).

### 1.2 What the rewrite does mechanically

Every rewrite decided in parts 01 to 07 is listed here, with the part that defines the 31 form.

| At 30 | At 31 | Part |
|---|---|---|
| one `manifest.json` with every node, prompts as files | files and folders. **All nine top-level folders are written, each with its `index.json`, even when empty** (`"items": []`): `nodes/`, `checks/`, `functions/`, `renderers/`, `snippets/`, `macros/`, `formats/`, `deliverables/`, `tests/`; each function folder gets its `snippets/`, `macros/`, `formats/` and `renderers/`. Flow folders get their `index.json` | [01](01-files-and-scopes.md) |
| the manifest's `nodes`, `macros` and `snippets` lists | moved into `nodes/index.json`, `macros/index.json` and `snippets/index.json`, members by bare id; the manifest keeps identity and inputs | [01](01-files-and-scopes.md) |
| `templating` in the manifest | dropped; `lock.json` and `requires` record the Scriban version | [01](01-files-and-scopes.md) |
| optional members omitted | every member written, `null` for none | [01](01-files-and-scopes.md) |
| `\r\n` line endings | normalised to `\n`, as import and publish do | [01](01-files-and-scopes.md) |
| node headers | **`reproducible` written on every node**, from the derived value (`rendered` and `computed` `true`, `agent` `false`, a flow node from its body, a `call` from its function), and the migration report lists each node whose 30 claim differed ([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1385#issuecomment-6982429387)); **`producer` written on every node and check**, from its kind (`"generated"` for `agent`, `"computed"` for every other, [decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1385#issuecomment-6981863868)); **`modelDerived`, `runDependent` and `profileCarrying` written on every node and check**, from the values the resolver derives ([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1478#issuecomment-6982835861), [decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1388#issuecomment-6992455660)); `format` written on flow nodes, from `ret` | [01](01-files-and-scopes.md), [02](02-types-and-inputs.md) |
| an id now reserved (`parts`, `items`, `value`, …) | renamed, with every reference rewritten (§ 1.9) | [01](01-files-and-scopes.md) |
| `format` with `producer` | `kind` and `format` on every node | [02](02-types-and-inputs.md) |
| `prose` and `agent_*` formats; `x-generated` | **the plain format of the same shape:** `prose` and `agent_plaintext` → `plaintext`, `agent_markdown_block` → `markdown_block`, `agent_markdown_inline` → `markdown_inline`; object formats keep their names. **`prose` that a deliverable composes is `markdown_block`** (a node with no format is `prose`): a node a deliverable's `sources` name, and every leaf a source that is a flow reaches through its `ret`s, so the Markdown 30's composer kept is not escaped in the deliverable ([part 06 § 6.4](06-checks-deliverables-profile.md#64-strict-formats)); prose that only prompts read stays `plaintext`; `agent_plaintext`, a `rendered` node and a `let` of `text` stay `plaintext` though a deliverable composes them, and are escaped there ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1507#issuecomment-7082078968), [decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1507#issuecomment-7086202369)). `x-generated` is dropped: the node's `producer` says who wrote the value ([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1385#issuecomment-6981863868)) | [02](02-types-and-inputs.md), [07](07-compiled-documents.md) |
| a format file | **`$schema` written** as `urn:consultologist:spec:31:dialect` | [02](02-types-and-inputs.md) |
| an object format (catalogue or package) whose `required` lists only some properties | every property listed in `required`, the optional ones made nullable (§ 1.8) | [02](02-types-and-inputs.md) |
| a classifier: a node of format `classification` whose `with` lists its values | **a package format of its answers**, `formats/<node id>_answer.json` (cut to 64 characters, A10-034; `_answer_2`, … when a format already has the name), listed after the package's other formats: `classification`'s shape with `value` an **`enum` of the `with` values in written order**, `{ "$schema": …, "type": "object", "additionalProperties": false, "required": ["value"], "properties": { "value": { "type": "string", "enum": [<values>] } } }`, one per classifier, even for two with the same values. A reply outside the values does not fit the format, so the node takes its `onInvalid`, as 30 refused it, never a silent match of no gate; reads keep `node.<id>.value.value` (§ 2.2), and a `case` on it lists its values as any enum's, with no hand edit. The prompt ends as 30's did before its last line; 30's *"Answer with exactly one of: <values>."* is dropped, so the prompt ends with the format's instruction only (A10-064, [ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1508#issuecomment-7199237966), item 7), an expected difference (§ 3.2). A `with` with no values keeps `classification`, and A10-030 says `with` was dropped ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1508#issuecomment-7171415045), item 1) | [02](02-types-and-inputs.md) |
| inputs as an array with `type`, `values`, `fields`, `items`, `expectedContent` | an object keyed by id: `text` → `markdown_block`; `enum` + `values` → **a plain `enum`, with no invented titles**; `date` → `"date"`; `fields` → `properties` + `required` listing every field, optional ones made nullable; `expectedContent` → `channel`; `description: null` added ([grammar](https://github.com/Consultologist/Consultologist-Blazor/issues/1385#issuecomment-6919612460), [enums](https://github.com/Consultologist/Consultologist-Blazor/issues/1385#issuecomment-6962669466)) | [02](02-types-and-inputs.md) |
| 30's "one or many" union inputs | **their array form**, since inputs refuse a top-level `anyOf`; a `string.contains` on one is a hand edit, since 30 searched the list written as text where 31's `in` on a list is membership (§ 2.3, [ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1508#issuecomment-7171415045), item 2) | [02](02-types-and-inputs.md) |
| a long free-text `string` field | unchanged; a notice **suggests** a text format, never applied automatically | [02](02-types-and-inputs.md) |
| bare `input.x` reads, in conditions, expressions and templates | **`input.x.value`**, or **`input.x.content`** for a text-format input, since a bare `input.<id>` is refused | [02](02-types-and-inputs.md) |
| `labelField` on an input | `itemLabel` on **each loop** that iterates the input (several loops get the same value) | [04](04-loops-and-functions.md) |
| a node's `when` gate | `if` ([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1383#issuecomment-6959885064)); a `case` branch keeps `when` | [03](03-expressions.md) |
| a `case` with no `else` whose branches miss some values (which 30 skipped) | **an explicitly empty branch for the missing values**, `{ "when": [<values>], "nodes": [], "ret": null }`, so every `case` is exhaustive and those values still read as skipped, with the reason *"case '<id>': arm for <value> does nothing"*. The `case` keeps its shape and keys: `example-conditional-sections`' `route` gains `{ "when": ["omit"], "nodes": [], "ret": null }` ([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1385#issuecomment-6981863868)) | [04](04-loops-and-functions.md) |
| string conditions (Scriban) | JSON Logic, by the converter (§ 2); `==`/`!=` written `===`/`!==`; `!x` on text → `blank(x)`, each listed in the migration report (§ 2.3); text compared with a literal → `in` a list of that literal, with `trim` on each text read of an input (an item of an input's list too; 30 trimmed an input's text at its end; `trim` trims both), and a nullable list's `size` compared → with its null test (§ 2.2) | [03](03-expressions.md) |
| `let` (a Scriban expression) | `kind: computed` with JSON Logic in `expression`, by the converter | [03](03-expressions.md) |
| a `terms_subset` check node | a file in `checks/`, `kind: computed`, `format: check_result`, `failWith` a literal; every reader of `node.x` rewritten to `check.x` | [06](06-checks-deliverables-profile.md) |
| deliverables with `sources`, composed by the engine | a file in `deliverables/` whose generated template **reproduces today's composer bytes**, with `whenEmpty` chosen as § 1.10 says; each source read as `{{ node.<id>.content | string.strip }}`, as 30's composer trimmed each part, never the whole ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1508#issuecomment-7199237966), item 3); a macro's snippet is not stripped (R5) | [06](06-checks-deliverables-profile.md) |
| the deliverable header's signature | **piped through a package renderer that tests it trimmed** ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1509#issuecomment-7207709261), item 2): the template ends `{{ profile.signature \| renderer.signature_after_blank_line }}` where 30 appended the block after a blank line, and the migration writes `renderers/signature_after_blank_line.md` (`input` and `format` `markdown_block`, as the profile's signature is, [part 06 § 10.1](06-checks-deliverables-profile.md#101-the-closed-list); [ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1543), ruling 2), whose body is `{{ if value != null && (value \| string.strip) != "" }}`, a blank line, then `{{ value }}{{ end }}`: a blank or absent signature leaves the signature and the line before it out, as 30 appended nothing, and a signature is written as 30's own bytes (a renderer's text is never escaped, so a signature holding Markdown is read as Markdown, as at 30). A snippet read only by deliverables whose body, trimmed, ends with the read after one blank line or one line ending pipes it through `signature_after_blank_line` or `signature_after_line_end` (one line ending in place of the blank line; `composer-macros`' `author_line`, `example-v12-constructs`' `closing`); a signature with text after it, and a deliverable whose only piece is the signature, keep `{{ profile.signature }}`. Each renderer is written only into a package that needs it and listed in `renderers/index.json` in the order first used (the macros before the deliverables); a notice (A10-089: *"The signature is written through renderer '\<id\>', which leaves it and the line before it out when the signature is blank, as specVersion 30 did."*). A body `if` on the trimmed read is refused (S05-007, [part 05 § 2.5](05-templates-and-macros.md)), and so is a guard node, whose rule would read the profile (S03-018). Each use of a signature renderer that shares its line with the text before it is warned (S05-061, W-2, [part 05 § 5.4](05-templates-and-macros.md#54-media-type-warnings)), which stays a warning: the renderer's output begins with its own line endings. Its bodies are not hard-break sites, and the byte comparison's fixture signature is unchanged, so a letter with a signature keeps 30's bytes | [05](05-templates-and-macros.md), [06](06-checks-deliverables-profile.md) |
| a deliverable with a source that did not run (an `if` with no `else`, or a `case` with an empty branch, that took no branch), which 30 skipped | **an `if` that says each such source ran** ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1543), ruling 3): for each source that may not run, one term, `{ "===": [ { "var": "node.<source>.state" }, "completed" ] }`, the terms joined by `and`, after 30's own `if` by `and` (an own `if` that is an `and` gains the terms after its own; any other is the first member of a new `and`), so the deliverable is skipped where 30 skipped it (30 skipped a deliverable when **any** source took no branch) instead of composed from the others and released; a notice says so (A10-079: *"\<file\>, if: written to skip the deliverable when a source did not run (\<reads, joined by ", "\>), as 30 skipped it."*). The deliverable's own `if` keeps the term on the state, read once the source has run; beside each term the migration keeps the source's **decision** (the next row), which the gates of the nodes only such deliverables need read in its place ([#1556](https://github.com/Consultologist/Consultologist-Blazor/issues/1556), ruling 4). When 30's own `if` is a hand edit (the converter refused it), nothing is joined to it; a second hand edit on that `if` names the term (one term, or the `and` of the terms), verbatim, for the operator to join to the condition by `and` (A10-084: *"a source may not run, and 30 skipped the deliverable when one did not; join \<term\> to 30's condition by and."*). The term is `.state === "completed"` where the deliverable's `if` can read the source's state, else `.value !== null`; a source that may not run and whose run it cannot read at all is a hand edit, whatever runs beside it (A10-086: *"a source may not run, and the migration cannot read whether \<sources\> ran; write the if that skips the deliverable when a source did not run, as 30 skipped it\<, joining \<term\> for the others\>."*, the last clause only when other sources have a term), and 30's own `if` is kept as converted ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1508#issuecomment-7199237966), item 8). `edge-source-no-branch`'s `note` (sources `summary`, which always runs, and `letter_case`, a `case` with no `else`) gets `{ "===": [ { "var": "node.letter_case.state" }, "completed" ] }` and is skipped in `no-branch` as 30 skipped it. A source that always runs adds no term and cancels no other's, and so does a `while`: 30 composed a while that ran no pass as empty text and released the deliverable, as 31 does; beside another source its blank-line separator is kept, which no `if` can drop: an expected difference, `while-no-pass-separator` (§ 3.2; `composer-sources` `summary_then_opening`). A new package is warned instead (A11-010) ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1508#issuecomment-7179739459), Q3) | [06](06-checks-deliverables-profile.md) |
| a node only deliverables with a condition need (30 ran only what an applicable deliverable needed) | **each leaf of it gets those deliverables' migrated `if`**, one or joined by `or` (a `for` has no `if`, so its body's leaves take it), **with each term the row above joins for a source that may not run replaced by that source's decision**, so a leaf only such a deliverable reads is skipped when 30 skipped the deliverable, and no gate waits for a flow to run. It is read from the deliverables once every pass has written: the passes that read the gates (the nodes, the templates, the macros and the checks) run again on them, on a working set read anew, and each notice and hand edit is said once ([#1549](https://github.com/Consultologist/Consultologist-Blazor/issues/1549), ruling 3, [as answered](https://github.com/Consultologist/Consultologist-Blazor/issues/1549#issuecomment-7260490511)). A classifier (as 30 took one: a node of kind `classifier`, or of any `enum` format, not only `classification`) and what a migrated condition reads but for the terms on its sources are never gated. Nor is a leaf of a gated node that 30 ran whatever the deliverables; a `while` is gated as any other node, its body's leaves taking the `if`, so its passes run with them skipped where 30 ran none of them ([#1549](https://github.com/Consultologist/Consultologist-Blazor/issues/1549), ruling 14). **A gate reads a source flow's decision, not its state** ([#1556](https://github.com/Consultologist/Consultologist-Blazor/issues/1556), ruling 4): 30 skipped a deliverable by each source flow's branch decision, which it made before the flows ran, from what the flow reads (`DecideFireSet`, stage one), so a node only that deliverable needed made no model call; a flow's state exists only once it has run, and two flows cannot wait for each other's. *The decision:* a flow that is top-level and may take no branch at 30 has one, the converted logic it is written with: for an `if` with no `else`, its rule as the flow's header holds it (not converted again); for a `case` with no `else` that misses a value, `{ "===": [ { "var": <subject> }, <value> ] }` for each value a 30 branch lists, in branch order, one or joined by `or` (30 takes a listed branch even when it holds no node, so its value is in the decision); a `case`'s decision therefore says whether the flow takes a branch, not which one. Anything else has none: a hand-edited `if` or `case`, a nested flow, a source that may not be valued for another reason (an `if` with an `else` whose `ret` is a flow that may take no branch). *Where it is kept:* by the migration only, beside the term the row above joins for the source (`Migrated.FlowDecisions`, `Migrated.SourceRanTerms`); the package holds it only in the gates. *What a gate reads:* from each deliverable that reaches the node, the deliverable's `if` as written, 30's condition first, with each source-ran term replaced by its source's decision, joined by `and` as written (a leaf no source-ran term touches takes each deliverable's whole `if`); a flow's own decision is left out of the gate of that flow's own leaves (the flow decides them; with nothing left they are not gated, and what they read outside the flow takes the decision), a node the flow only reaches through a read keeps it. What a decision reads is what a top-level flow's decision read at 30, which is never gated, so no gate reads a state and no flow waits on another, within one deliverable or across two; a shared node takes the `or` of each deliverable's part, so it no longer runs for a deliverable whose source flow takes no branch. `<macro>_applies` judgements take the same gates (the macros row). *The fallback:* a source-ran term whose source has no decision keeps the earlier rule for that source: what it reaches (the flow, its body, what its leaves read) takes, from every deliverable that reaches it, the `if` without the undecided terms (decided terms still replaced), and always runs when one of them has nothing left; any other node keeps the term, the one read of a state a gate makes. It is said once per deliverable (A10-095: *"In '\<file\>', whether the source \<reads, joined by ", "\> ran can't be written as a condition its nodes can read: the nodes it reaches run whenever the rest of the condition holds."*). This is what the migration writes: a package written at 31, and a node added later to a migrated one, get their gates at publish, kept in `resolve.json` (Milestone 40, [#1547](https://github.com/Consultologist/Consultologist-Blazor/issues/1547)). `MigrateNodesTests.Decisions.cs` runs 30's engine and the migrated package on the same request for each mix (two source flows, the same across two deliverables, a shared node, an `if` and a `case` as the source, `cover_note` and its judgement, a source flow that takes its branch while 30's condition is false) and finds the same model calls. A deliverable with no `if`, or one left as a hand edit, gates nothing; a notice (A10-087: *"\<file\>, if: written so that the node runs only when deliverable \<ids, joined by " or "\> applies, as 30 ran only what an applicable deliverable needed."*) ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1508#issuecomment-7199237966), item 1). A gated source runs whenever its deliverable applies, so R15's row above judges it by 30's always-valued and joins no term for it | [04](04-loops-and-functions.md) |
| 30's completion reply: the documents as password-protected PDFs, or the link-only email | **the root deliverables folder → `delivery: ["pdf"]`**, `bundle: null`, and no destination folder: the `pdf` kind sends the same message and falls back to the link-only email as 30 did (part 06 § 8; [ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1507#issuecomment-7082078968)) | [06](06-checks-deliverables-profile.md) |
| built-in renderers in C# (`concept_bullets`, `concept_context`) | **built-in Scriban renderers in the registry**, versioned and locked, their ids reserved; piped as `\| renderer.concept_bullets` | [05](05-templates-and-macros.md) |
| whitespace forms #1412 refuses, `-` on a tag | rewritten to the accepted forms | [05](05-templates-and-macros.md) |
| simple `{{ if }}…{{ end }}` blocks in prompts | lifted into parts | [05](05-templates-and-macros.md) |
| a `{{ for m in macro.<folder> }}… {{ m.prompt }}` loop over a macro folder | **unrolled into one placement per macro in the folder**, in the folder's order: a placement inside a `for` is refused (A07-009), so each macro is placed at the top level of its template, and its own `if` decides it. `example-macros`' `prompts/summary.md` is the fixture ([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1507#issuecomment-7073314647)) | [05](05-templates-and-macros.md) |
| a body `if` around a macro placement (`{{ if input.include_counselling == true }}{{ macro.x }}{{ end }}`) | **hoisted into the placement's header `if`**, joined with the macro's own `if` by `and`: a placement inside an `if` is refused (A07-009). `example-macros`' `standing_draft.md` is the fixture ([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1507#issuecomment-7073314647)) | [05](05-templates-and-macros.md) |
| a bare read of a node or an input in a template (`{{ input.consult_draft }}`) | **its `.content` form for text, its `.value` form otherwise**: a bare read of an object or a list is refused (A07-007, A07-008). `example-macros` is the fixture ([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1507#issuecomment-7073314647)); A date input read whole is written `{{ input.x.value | date.to_string "%d %b %Y" }}`, 30's `09 Nov 2026` ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1508#issuecomment-7199237966), item 2); a new package keeps the ISO form (#357) | [05](05-templates-and-macros.md) |
| a `for` over a loop node (`{{ for e in node.<loop> }}`), whose 30 list held only the items that ran | **over `.value`**, the completed items' values ([part 04 § 2.5](04-loops-and-functions.md#25-reading-a-loop-from-outside)), each written as the item (`e.content` → `e`), where the body reads only each item's text (its `ret` a text format, or nothing of the item read); otherwise **over `.items`** with the body wrapped in `{{ if e.state == "completed" }} … {{ else }}{{ end }}`, inside the loop's own marks, unless it already tests the item's state (30's `skipped`), so an item its `until` or `max` left `not_run` writes no fixed text. A new package is warned instead (A11-011) ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1508#issuecomment-7179739459), Q4) | [04](04-loops-and-functions.md), [05](05-templates-and-macros.md) |
| a `for` whose `.content` is read (by a prompt, a rendered body, an expression or a deliverable), whose items 30 trimmed as it composed them | **a `rendered` node that strips each item**, written as the last node of the loop's body and made its `ret` ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1509#issuecomment-7207709261), item 1): its id the old `ret`'s with `_stripped` (fitted as a classifier's id is), `producer: computed`, the old `ret`'s label, `description: null`, the old `ret`'s `.content` text format (`markdown_block` or `markdown_inline`, else `plaintext`), its `if` `{ "===": [ { "var": "node.<old ret id>.state" }, "completed" ] }` and its body `{{ node.<old ret id>.content \| string.strip }}`, reading its sibling by bare id (a rooted key is refused inside the loop's own body, S03-014); the loop's `ret` names it by its rooted key (`composer-sources`' `node.topic_loop.topic_gate_stripped`). The reads of the loop's `.content` stay as written: the engine builds it from the stripped items. A loop returned by a loop is stripped at each level, the outer node reading the inner loop's `.content`, and the formats of the loops and flows that return it follow the new `ret`. A loop read only through `.items` or `.value` is left as it was. A notice (A10-088: *"Loop '\<id\>' returns each item through the new node '\<new id\>', which strips the item's text as specVersion 30 did."*). A loop whose items have no one text format (an `if` or a `case` of a Markdown and a plain branch) gets no node and keeps its `ret` and format: a hand edit on its `index.json`, member `ret` (A10-090: *"loop '\<id\>' returns items of more than one text format, so its items are not stripped as specVersion 30 stripped them; strip each branch's text where it is written."*), which, unlike the other hand edits of § 1.4, publish does not refuse (for the owner; no fixture has the shape). The node's texts are 31's alone, an expected difference (`loop-item-strip-node`, § 3.2) | [04](04-loops-and-functions.md), [05](05-templates-and-macros.md) |
| a single line ending inside a paragraph of a Markdown body, which 30's pipeline broke (a single line ending was a hard break) | **ended with `\`, an explicit hard break** ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1509#issuecomment-7209167166), item 4), since 31's pipeline reads it as a space ([part 02 § 5.2](02-types-and-inputs.md)). The sites are the bodies of deliverables, `rendered` nodes, macros and snippets (one or a folder's item) whose `format` is `markdown_block` or `markdown_inline`, **a body a prompt reads or places included** ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1543), ruling 1: the engine sends a prompt as the template's text and never renders its Markdown, so the model sees exactly what the reader sees): every site publish's warning names in a migrated package (W-3, [part 05 § 2.6](05-templates-and-macros.md#26-placement-forms-and-whitespace)), found by the same finder, so a migrated package with no hand edit is warned nowhere. Never a site: a prompt or a part, which are not Markdown values; a file the migration writes itself (the stripping nodes, the signature renderers). A package renderer is never one: no 30 file becomes a package renderer, so a migrated package's `renderers/` files are only the signature renderers the migration writes; publish's warning does judge a renderer's body, an author's own renderer at 31 among them. A line ending is found as publish's warning finds it: a single line ending inside a paragraph (in a list item, a quote, an alert or a footnote too), not in a fence, indented code, a table or a heading, not at a paragraph's last line, not before a list item or a heading, not inside a tag, not one a `~}}` or `-}}` ending the line or a `{{-` opening the next removes. **Beside a line of only tags and white space it follows the tags' roles** ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1543), ruling 2; each tag's role from publish's own typing of the 31 set written so far, part 05 § 2.6): a line ending after such a line is skipped when any of its tags is not an inline read (after a statement, a placement or a renderer a `\` could end a paragraph), and one before such a line when any of its tags is a statement, a placement or a renderer, whose output may be nothing; so `Sincerely,` above a line of only `{{ profile.name }}` gets its `\`, and so does each line but the last of a letterhead of single inline reads. A line ending between a line of text and a line whose only reads are `markdown_block` reads, above or below it, gets **no** `\`: the next row writes a blank line there ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1543#issuecomment-7228887738), item 3). A `\` or two spaces already there is a break, so migrating twice writes no second `\`. The `\` is written after any trailing spaces, and `~` does not strip it. A notice per file (A10-091: *"In '\<file\>', 1 line ending inside a paragraph ends with \\ (an explicit hard break), where specVersion 30 broke the line."*, and for any other count *"In '\<file\>', \<n\> line endings inside a paragraph end with \\ (an explicit hard break), where specVersion 30 broke the line."*, [ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1543), ruling 10). A10-092, the notice of a body a prompt reads whose line endings were kept, is retired with the exception it named (ruling 1). The pass runs after the block-reads pass, which the next row describes and before the derived flags. The `\` is an expected difference (`explicit-hard-break`, § 3.2), in a prompt that places such a body too. No package of the fixtures has such a line ending at a site, so none gains a `\` | [05](05-templates-and-macros.md), [06](06-checks-deliverables-profile.md) |
| a `markdown_block` read with text before or after it on its line (`Sincerely, {{ profile.closing }}`; 30's `text` inputs and their fields are `markdown_block` at 31, so `End of the {{ item.value.title }} section.` too), which 31 refuses ([part 05 § 2.6](05-templates-and-macros.md#26-placement-forms-and-whitespace), S05-066, S05-067) | **separated from that text by a blank line, on both sides** ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1543#issuecomment-7228887738) on 2026-11-27, which replaces a `\` before the read: `\` breaks only inside a paragraph, and a block value may start or end with a list, a table, a heading or a code block), dropping nothing. Text **before**: two line endings are written directly before the read's tag, the tags part 05 steps over kept on the read's line (`Seen at: {{ r }}` becomes `Seen at: `, an empty line, `{{ r }}`; `Referred for: {{ if x }}{{ r }}{{ end }} (…)` moves the guard whole with its read). Text **after**: two line endings directly after the read's tag and the tags that stay with it. **A line of text next to a line whose only reads are block reads**, above or below it: one more line ending, so a blank line stands between them (`Sincerely,` above a line of only `{{ profile.closing }}`). The sites are the hard-break pass's, and the reads and roles are publish's, so a migrated package with no hand edit is refused and warned neither. **Where a blank line would break the read's line out of its Markdown block** (the read's line lies inside a container other than the document's top level, as the parse of the body with its tags masked places it: a table row, a list item, a quote, an alert, a footnote or a definition item, whatever the line starts with, so `| Plan | {{ r }} |` in a table and `  with note: {{ r }}` continuing a list item are among them; or the text before it starts with a block marker, `-`, `*`, `+`, `>`, a list number `1.` or `1)`, `#` to `######`, with more text after the marker or none; or the text after it would start a block on its own line, a marker after its leading white space, or a tab or four spaces before it, indented code), nothing on the line is moved, and no blank line is written beside it either (a list item's line above a line of only `{{ r }}` gets none, so the read's line is a hand edit too), and it is a hand edit on the body (A10-094: *"the read \<read\> at line \<n\> stands in a line that a blank line would break out of its Markdown block (a list item, a quote, a heading or indented text), and at specVersion 31 a markdown_block read stands alone on its line; rewrite the line."*); publish refuses the package (S05-066 or S05-067), or warns (S05-065, beside a line of only the read), until it is made. **A read a `~` joins to the text beside it** (part 05 § 2.6 judges the line as the engine renders it: `{{ r ~}}` above a line of text, `Dear {{# … ~}}` above `{{ r }}`), **or whose `~}}` would remove a line ending the separation writes** (`{{ r ~}} (dictated)`, where the blank line would be a single line ending again; `{{~` removes no line ending), is left as written, no blank line written beside its line, and is a hand edit on the body with A10-094's second reason (*"the read \<read\> at line \<n\> is joined to the text beside it by a ~, and at specVersion 31 a markdown_block read stands alone on its line; remove the ~ or rewrite the line."*, [ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1549), ruling 6); a 30 `-` there is 31's `~` by then. **An author's own `\` or two spaces** between a line of text and a line whose only reads are block reads is left as written: no blank line, no notice; publish warns there (S05-065, its blank-line sentence; ruling 6). The owner's ruling names the marker-only case; its extension to every line whose block would break (the markers, then the containers the parse places the line in, the build's final review) is a decision of the build, for the owner. A notice per file with a read separated (A10-093: *"In '\<file\>', the read \<read\> now starts its own line, after a blank line: at specVersion 31 a markdown_block read stands alone on its line."*, and with several *"In '\<file\>', the reads \<reads, joined by ", "\> now start their own lines, after a blank line: at specVersion 31 a markdown_block read stands alone on its line."*), naming each separated read once, a read whose blank line stands only below its line among them. The pass runs after the stripping nodes and directly before the hard-break pass; it is idempotent: a blank line already there is left, and migrating twice writes nothing more. The reads separated are counted per file (`Migration31Result.MovedReads`), and the blank lines are an expected difference (`block-read-own-line`, § 3.2). **The owner is told the files** ([§ 1.5](#15-account-packages-by-the-operator), A11-020, [ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1549), ruling 4), and that an author who wants the value inside a line may read it from a `markdown_inline` input, which refuses a line ending. In the fixtures: `composer-macros` `snippets/body_echo.md` (`node.letter_body.content`, both sides), `edge-unruled-whitespace` `snippets/clinic_line.md` (`input.clinic.content`, before) and `edge-unset-object` `snippets/intake_line.md` (`input.intake.value.reason` behind its guard, both sides); no vendored package has the shape and none gets an A10-094, and none has a `~` on or beside a block read in a site, or a hard line ending beside a line of only block reads | [05](05-templates-and-macros.md), [06](06-checks-deliverables-profile.md) |
| a member read through an object that can be null (`{{ input.patient.age }}` of an input not required; a field that can be null; a node's `.value` when it may not run), which rendered empty at 30 | **wrapped in its guard**, the form A11-009 accepts: `{{ if input.patient.value }}{{ input.patient.value.age }}{{ end }}`, each object the read steps through joined by `&&`, the tag's outer marks moved onto the guard; a `for` over such a list is wrapped whole. In a lifted part's text, which holds no `if` (A07-002), a path the part's own `if` does not assert is a hand edit (A10-080, § 1.4) ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1508#issuecomment-7179739459), Q5) | [05](05-templates-and-macros.md) |
| `onInvalid: flag` (a reply that did not fit was kept) | **`retry`**: one more attempt with the validation error, then the node fails; a notice (A10-013) says so, and the owner's before-and-after notification lists it ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1508#issuecomment-7171415045), item 3) | [05](05-templates-and-macros.md) |
| `failIfEmpty` on agent nodes | the failure sentence, or null (part 05 § 1.2); 30's true, false or absent is what the migration converts from | [05](05-templates-and-macros.md) |
| optional macros: per-run choices with a `default` | **boolean inputs** (§ 1.3) | [02](02-types-and-inputs.md), [05](05-templates-and-macros.md) |
| a macro the model chose: a macro a prompt places whose instruction left the choice to the model (30's mechanics sentence begins *"If so, write …"*, so every one was optional, where 31 requires an offered macro's marker exactly once, part 05 § 8.6) | **a classifier gates it** ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1508#issuecomment-7171840295), item 1): for each agent that places it (its prompt, or a snippet its prompt places), a `judgement` agent node `<macro id>_applies` (fitted to 64 characters, A10-034; numbered `_applies_2`, … when a node has the id, S10-006), written as that agent's sibling immediately before it (inside its loop or branch), its `if` the macro's offer condition (its own `if`, its placements', and a choice input's, § 1.3) and then that agent's gate (the gated-node row above: a source flow's decision, never its state), joined by `and`, so where 30 did not run the placing prompt no judgement is asked ([#1549](https://github.com/Consultologist/Consultologist-Blazor/issues/1549), ruling 14; each placing agent's node takes its own agent's gate, so one beside a prompt that always runs takes the offer alone), its prompt the reads the placing prompt makes outside any `if` or `for` (an input, a node, a check, the item; never a part, a macro or a snippet, whose text would stand for the question), each on its own line, then an **empty question line**, a hand edit (A10-077, § 1.4) that publish refuses until it is written (A11-013). The macro's `if` gains `{ "===": [ { "var": "node.<classifier>.value.answer" }, true ] }`, joined by `and` after the rest (one per placing agent); with more than one, a condition 30 did not have (each node's model chose on its own), the macro's `if` is a hand edit too (A10-078). The "otherwise nothing" clause of the instruction is not rewritten by code, which cannot find it reliably: the hand edit says to remove it. A macro with an empty instruction, one whose instruction is a template (`{{ "" }}`, another macro's text: A10-042), one placed by the engine (`before`, `after`: D3, A10-003) and one whose placements disagree (A10-036) keep their hand edits and get no classifier. A `condition` member that compiles to this node at publish is #1534 (Milestone 40) | [05](05-templates-and-macros.md) |
| no tests | one snapshot test (§ 4) | [07](07-compiled-documents.md) |

### 1.3 Per-run macro choices become boolean inputs

Decided on [#1447](https://github.com/Consultologist/Consultologist-Blazor/issues/1447#issuecomment-6957669427),
[#1385](https://github.com/Consultologist/Consultologist-Blazor/issues/1385#issuecomment-6957666238)
and [part 02](https://github.com/Consultologist/Consultologist-Blazor/issues/1385#issuecomment-6962669466):
inputs have no `default` member, so each optional macro at 30 becomes an optional boolean input,
and the macro's offer condition reads it so that a run that doesn't answer gets 30's default:

| 30's `default` | The macro's `if` at 31 | Unanswered (`null`) means |
|---|---|---|
| `false` | `{ "===": [ { "var": "input.<id>.value" }, true ] }` | not offered |
| `true` | `{ "!==": [ { "var": "input.<id>.value" }, false ] }` | offered |

When 30's macro already had an `if`, the two are joined with `and`. **The input takes the macro's
id and label.** An id that's already an input's id gets the suffix `_macro` (`letrozole` →
`letrozole_macro`), and the rename is in the migration report
([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1447#issuecomment-6980651765)).
The Create page shows the input in three states (unset, yes, no), and unset is sent as `null`. The
new input is written:

```jsonc
"include_billing_note": {               // the macro's id
  "label": "Include the billing note",  // the macro's label
  "description": null,
  "format": "boolean",
  "required": false,
  "channel": null
}
```

Re-evaluating a `default` member is #1456 (Milestone 40).

**A `MacroChoices` entry keyed by a macro's id sets the one boolean input that macro's `if` reads, and is refused
otherwise** ([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1507#issuecomment-7073314647)). At 30 a choice is keyed by the macro's id; at 31 the input may have another id, so
the entry is mapped through the macro's `if`, not through the id. For `letrozole`, renamed `letrozole_macro` because an input
`letrozole` exists (§ 1.9), a rerun's `{ "letrozole": true }` sets `letrozole_macro`, the input the macro's `if` reads, and
leaves the input `letrozole` alone. When the macro's `if` reads no single boolean input (or the id names no macro), the entry is
refused with a sentence. A migrated package with a
colliding choice is tested for this.

### 1.4 Hand edits, with notices

When the rewrite can't decide, it still writes the package, with **one notice per edit**, and
validation fails with sentences until each is made, as the 25 migration did. The cases:
- a body `if` too complex to lift into a part;
- macros placed on deliverables with conditions or model judgement (#1406);
- a condition or `let` the converter can't map (§ 2.3);
- **the question of a classifier the migration wrote** for a macro 30's model chose (§ 1.2), on the prompt's last line,
  with the "otherwise" clause taken out of the macro's instruction (A10-077: *"node '<id>' decides whether macro '<macro
  id>' is offered, which 30's model chose; write its yes-or-no question on the prompt's last line, and remove the
  "otherwise" clause from the macro's instruction."*); until it is written, publish refuses the node (A11-013);
- **a macro placed by more than one agent**, which gets a classifier each (§ 1.2): its `if` needs every answer yes, so it
  is split into one macro per placing node or its condition chosen (A10-078: *"macro '<id>' is placed by <n> nodes, with a
  classifier each (<ids>), and its if needs every answer yes, where 30's model chose at each node on its own; split the
  macro into one per placing node, or choose its condition."*);
- **a member read through an object that can be null where no guard can stand** (§ 1.2): in a lifted part's text, which holds no
  `if`, a path the part's own `if` does not assert (A10-080: *"the template reads <path> at line <n> through <object path>, which can
  be null, where no {{ if <object path> }} can enclose the read; move the read where that guard can stand."*); until it is moved,
  publish refuses the read (A11-009);
- **a `markdown_block` read whose line a blank line would break out of its Markdown block** (§ 1.2; [ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1543#issuecomment-7228887738),
  item 4, extended by the build for the owner): a line inside a table, a list item, a quote, an alert, a footnote or a
  definition item, as the parse places it (`| Plan | {{ … }} |`, a list item's continuation line `  with note: {{ … }}`, a
  line of only the read below a list item's line), `- {{ … }}`, `> Signed: {{ … }}`, `# {{ … }}`, or text after the read
  that would start a block, on the body (A10-094: *"the read <read> at line <n> stands in a line that a blank line would break
  out of its Markdown block (a list item, a quote, a heading or indented text), and at specVersion 31 a markdown_block read
  stands alone on its line; rewrite the line."*), and a read a `~` joins to the text beside it, or whose `~}}` would remove
  the line ending a separation writes (A10-094's second reason: *"the read <read> at line <n> is joined to the text beside
  it by a ~, and at specVersion 31 a markdown_block read stands alone on its line; remove the ~ or rewrite the line."*,
  [ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1549), ruling 6); until the line is rewritten,
  publish refuses the read (S05-066, S05-067), or warns beside a line of only the read (S05-065);
- **a package whose worst case passes the instances one job may open** at the deployment's configured `RunLimits.JobInstances`
  (10,000 unless set) in the bulk publish (§ 1.5) and the weekly summary, the starting value in the script, which publish refuses (A11-001): the migration counts the package it wrote as publish does, and the hand edit is on the
  outermost loop's `max` on the heaviest path, with A11-001's count and limit (A10-081: *"up to <n> steps could run in one job
  through <loop key>, and this engine runs at most <limit> for one job, so publish refuses the package; the migration guesses no
  max: lower a loop's max or split the workflow."*). **No `max` is written** ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1508#issuecomment-7179739459), B2, and
  [its clarification](https://github.com/Consultologist/Consultologist-Blazor/issues/1508#issuecomment-7179842619)): until one is chosen the package keeps its 30 version and its pin, and the bulk publish
  records it *"not migrated: <reason>"*. `example-nested-note` is the fixture: two loops over lists known only at run time, each returning its items through
  its stripping node (§ 1.2), open 120,814;
- **a 30 prompt that reads `profile.*`** ([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1388#issuecomment-6992455660)): at 31 a prompt never reads the profile
  (part 05), so the read is a hand edit, and the owner is told about it in the after-notice
  (§ 1.5), with what replaced it.

Notices that need no edit (a renamed id, a `!x` converted to `blank(x)`, a suggested text format)
are listed in the migration report and block nothing.

**The choices live beside the hand edits** ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1508#issuecomment-7171415045), 6). The three choices the migration
cannot make itself, the renames (§ 1.9), each deliverable's `whenEmpty` (§ 1.10) and the format each
snippet folder's items take, are a package's `options.json`, kept beside its hand edits:
`{ "renames": {…}, "whenEmpty": {…}, "folderFormats": {…} }`, every member required, each an object of
text, `{}` for none, and no other member. The script reads it (`--options <file>`, in place of its
repeatable `--rename`, `--when-empty` and `--folder-format`, which are refused together with it), as do the
tests and the operator's bulk publish, so the choices have one source, and the migration report records it
(§ 3.2). A file the migration cannot read is refused, exit **2**: a member that is no option
(*"options.json has the member '<member>', which is not an option of the migration; its members are
renames, whenEmpty and folderFormats."*), a choice missing or not an object of text (*"options.json must
give <member> as an object whose values are text; write {} for none."*), an empty id or choice, which
the flags refuse too (A10-082: *"options.json gives <member> an empty id or an empty choice; name each id
and its choice."*), or a `whenEmpty` that is not `release`, `hold` or `fail` (*"options.json gives
deliverable '<id>' a whenEmpty that is not release, hold or fail."*). A leading byte-order mark is dropped,
as a package file's is, and a file that is not strict JSON is refused with A10-019's sentence (*"The file
'options.json' does not read: it names the member '<member>' twice; fix it, then migrate."*). A package with
no `options.json` takes the defaults (§§ 1.9, 1.10; part 01 § 3), and the bulk publish (§ 1.5) says so in
its record (A10-083: *"No options.json was given, so the migration's defaults were used: a reserved id takes
its kind as a suffix, every deliverable's whenEmpty is release, and a snippet folder's items take
<folder>_item."*).

The script exits **0** when the package migrated cleanly, **1** when hand edits remain, its summary
ending *"written; hand edits remain"* (as #1447 decided), and **2** when it refused, writing no package
(unreadable input, or a version below 5)
([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1447#issuecomment-6985122999)).
A dry run (no `--write`) that finds hand edits also exits **1**, though it writes nothing, and its
summary ends *"(dry run; pass --write to apply)"* in place of *"written; hand edits remain"*
([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1508#issuecomment-7171415045), 8, D30).

Each notice reads:
> *"Hand edit needed in <file>, <member>: <reason>."*

### 1.5 Account packages, by the operator

- **The operator runs the migration** over every account package and **publishes the migrated
  version as a new version of each owner's package,** making any hand edits, so every package
  migrates. Each package's choices are its `options.json` beside its hand edits (§ 1.4), `{}` for
  each when the operator makes none.
- **Pins move always** for a package that publishes at 31: each account pin moves to the migrated
  version at publish. **Publishing a migrated package moves its latest version and the account's pin
  together:** from that publish both name the 31 version, so the account's jobs of it run at 31
  (moving the pins back is § 1.7).
- **Record storage is set up before 31 is on** (index § 5, step 4; part 09 § 3.7): the records
  account's blob service (`ConsultGenerationRecordStorage__BlobServiceUri`), where each 31 job's
  `record.json` is written.
- **A package that cannot be published at 31 keeps its 30 version and its pin**
  ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1508#issuecomment-7179842619), the
  clarification of B2): a publish refusal such as A11-001, or a migration refusal. Nothing is published at 31 for
  it, and no `max` or other value is guessed to force it through. It keeps running at 30 until 30 is retired
  (#1450). The bulk publish records it *"not migrated: <reason>"*, with the refusal's sentence, and names its
  owner in the before-and-after notification (#1447) with the reason and the deadline (A11-015: *"This package
  stops working when specVersion 30 is retired."*). Where its core idea is still wanted, a new 31 package that
  does it within the format is written (content work).
- **An agent reviews each package before the bulk publish** ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1556), ruling 2), an
  end-of-build step. It reads the 30 source, the migrated source, the notices and the hand edits. It
  checks the package's run in § 1.6's dry run on dev, with fictional inputs only. It records *close
  enough*, *needs a hand edit* or *ask the owner*, with its reasons, judging each difference as § 3
  says. The operator doesn't publish a package until its result is *close enough*, or the owner has
  accepted it. No comparison tool is built for the review. It may read the operator's run over a
  folder (`OperatorRunTests.TheOperatorsRun`, with `BYTE_EQUIVALENCE_PACKAGES`;
  [the library](../package-format-library.md), "The operator's run") where a package's
  `migration_snapshot` scenario exists; nothing requires it.
- **The bulk publish** is the engine's operator route `Operator/MigratePackage`, one account package a call, driven by
  `scripts/bulk-publish-v31.cs` over every account's active account package below 31 ([the engine at specVersion
  31](../engine-v31.md), "The bulk publish"; [registry operations](../registry-operations.md), "The bulk publish"). It
  migrates the package the account's pin names (A11-016 when it does not: *"<package> is not the account's active
  account package; the bulk publish migrates only the account package an account's pin names."*), lays the operator's
  hand edits over it, and publishes it as that account's next version, or with no `--publish` runs that publish in
  memory and writes nothing. A hand edit counts as made only when the file its notice names is among the operator's
  edits; the migration and the snapshot count the package against the engine's configured limits; the record and the
  owners' list are written after every package; a package the engine did not answer for is recorded *"unknown:
  <fault>"*, since it may have been published, and listed for the operator to check (A11-017: *"The engine did not
  answer for this package; check whether it was published before sending this list."*); and a rerun carries the earlier
  record's published and unknown rows forward, so no package that was or may have been published drops out of the
  owners' list. A storage fault in the publish is the route's 500, so the row is `unknown`; a rerun after one that came
  once the version was stamped and the latest pointer moved, but before the pin did, publishes nothing again: the pin
  moves to the version whose stamp says it was migrated from the pinned version, and the answer is `published` with it
  ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1549), ruling 13). **That pin moves only while
  it is still exactly the version migrated from**
  ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1575), ruling 3), with the conditional write
  the restore uses (§ 1.7): a pin already exactly the 31 version is left as it is, and the answer is `published`; a pin
  its owner changed or removed is left alone, and the answer is `pin changed`, with the 31 version and the pin found.
  **A first publish moves the pin with the same conditional write**
  ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1575), the final review): the pin is read
  with its ETag before the migration resolves it, so a pin changed or removed while its package is migrated and
  published is left alone, and the answer is `pin changed`. A pin written `@latest` follows the latest pointer, so on a
  rerun it reads as already at 31 and the answer is `not migrated`; the restore counts it (§ 1.7). The bulk publish records that row as
  answered, lists it in the owners' list under `published` with its outcome, exits 1 at least, and does not carry it
  forward. The engine's list gives each package's owner's pin as stored (or none) and the package's latest version
  beside the exact version the pin resolves to, and before a `--publish` run sends its first publish it saves them in
  `pins-before-publish.json`, one entry per package, never rewritten or removed by a later run (a rerun adds only
  packages not saved yet; a dry run writes nothing to it), for the rollback (§ 1.7;
  [ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1570), ruling 5). **A `--publish` run publishes
  nothing while the list counts a package it could not read** (its latest pointer or its owner's pin;
  [ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1575), ruling 3): it stops once the list is
  read, exit 2, before it saves a pin, sends anything or writes any file. A dry run still lists what it read and reports
  how many it could not.
- **Recorded as a migration:** the version's publish record says *"migrated by the operator from
  <old version>"*, with the migration report attached: its hand edits, its notices and the choices
  the package was migrated with (§ 3.2). The bulk publish compares no text, so the report holds
  none ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1556), ruling 2). The Editor and History show it
  ([part 09](09-engine-and-pages.md#62-the-job-header)).
- **Owners are told** (the standing "tell the user early" rule): before the bulk run, a visible
  notice says their packages will be migrated, their pins moved, and that editing returns with
  Milestone 41; after it, each owner sees the notices and the hand edits. **The
  notice also says that 31 jobs are refused until the account's time zone is set, and when a
  profile field the package reads is missing** (part 06 §§ 10.4, 10.7); those refusals apply to
  31 jobs only ([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1388#issuecomment-6992455660)).
  **An owner whose signature or closing has several lines is told** how to keep them
  ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1543), ruling 2; part 06 § 10.3): from 31 a
  single line ending inside a paragraph is a space, so the bulk publish reads the account's chosen signature block and
  its closing and, for each that has one, lists once for the owner (`account` in the owners' list) A11-018: *"Your
  signature has <n> lines. From specVersion 31, end each line with \\, or leave a blank line between them."*, or
  A11-019, the same with *"Your closing"*, `<n>` the text's lines that are not blank. A text that already ends its
  lines with `\` or separates them by blank lines is not told. It is said whatever became of the owner's packages, in
  a dry run too, and when the pin names another package (A11-016) or the package cannot be read (A11-007): the account
  is read first. Only the count is written, never the text. **It reaches only the owners the bulk publish visits**:
  those with an active account package below 31, since the script calls the route for those alone; an owner whose
  account is pinned to a public package (`general`, say) is not visited, so is not told by it (for the owner).
  **An owner whose package has a read the migration moved to its own paragraph is told which files**
  ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1549), ruling 4): the route's answer ends
  with `movedReads`, the files of `Migration31Result.MovedReads` (A10-093's files, after the operator's hand edits
  are counted again: a file an edit deleted, or rewrote so that no read is separated, is not named) in ordinal order,
  in a dry run and for a package with hand edits left too, and absent when none; the owners' list ends with the
  owner's `movedReads`, one A11-020 per package that has any, in any row's outcome: *"In '<package>', a value now
  starts its own paragraph in <files, joined by ", ">: at specVersion 31 a markdown_block value stands alone on its
  line. To keep a value inside a line, read it from a markdown_inline input, which refuses a line ending."* Only file
  names are written, never a read's text. The answer for a rerun that finds its version already published has no
  migration result; it names the files its stored notices' A10-093 name, the files the migration moved: the operator's
  hand edits are not counted again, so a file a hand edit of the first run rewrote so that no read stands apart is named
  by the rerun though the first run's answer did not name it (for the owner: the migration report is a published
  contract, `additionalProperties: false`, and holds no member for it).
- **A package that can't be migrated faithfully may stay at 30** ([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1388#issuecomment-6992455660)): its pin is unchanged,
  and its owner is told why, until the Milestone 41 Editor lets them migrate it themselves. It
  keeps 30's load path until retirement (#1450).
- **No backfill:** old versions stay readable and old records keep their meaning; old specs keep
  their load path until retirement (#1450).

### 1.6 The order

The order is index [§ 5](index.md#5-phasing)'s, and its step numbers are used here; this section
only adds the migration's detail to the steps that concern it. Every deploy is preceded by a
drain, so no job spans two builds ([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1388#issuecomment-6992455660));
the first engine release that includes the drain, and a rollback to an engine without it, use the hold instead
([DURABLE_JOBS.md](../../DURABLE_JOBS.md), "Draining before a release").

- **Index step 1, the contracts:** the content repositories release before the engine
  ([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1447#issuecomment-6924905094)),
  each from its `m39-build` branch, with the engine's submodule pins moved to the released commits, all
  before `m39-build` is merged into `main` ([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1570) on 2026-12-01,
  ruling 6). Each release, and any change to its repository's publishing, is a separate PR that the owner
  approves:
  - `consultologist-package-format`: the spec text, its schemas (including `resolve.json`'s and
    `lock.json`'s), `bounds.json`, the built-in renderers and the conformance suite (§ 5);
  - `consultologist-agents`: the catalogue at 31, added **beside** the 5–30 catalogue. `agents/v31/`
    holds the formats the catalogue owns (`classification.json` and `concept_list.json`, listed in
    `formats/index.json`: pure shape, `$schema` and a `$id` in each, every property listed in
    `required` with the optional ones nullable, § 1.8), `bindings.json` keyed by format and producer
    with no instructions (each format's instruction is its `description`, part 02 § 5.1) and
    `agents.json` (each bound agent version's `strictRejects`). Its one new agent is `judgement`
    version 1 (`agents/judgement.yaml`); the others it binds are existing agent versions. **No 5–30
    format, agent, binding, catalogue version or pin is retired or changed:** the branch's own check
    (`scripts/check-v31.py`) holds the files the engine at 30 reads byte-identical to `main`. The
    engine reads `agents/v31/` from its pinned submodule, not from the registry, and attests its agents
    against git only (`V31AgentsCatalogue`): each must have its `agents/<name>.yaml` at that version.
    On a merge to `main`, the repository's publish workflow creates the Foundry version of each changed
    `agents/<name>.yaml`, so the release creates `judgement` version 1; no step of it publishes
    `agents/v31/`. **The operator checks that `judgement` version 1 exists in Foundry before any 31
    run,** because the engine's startup check does not;
  - `consultologist-provenance`: the new record contract (storage 12).
- **Index step 2, the build, ends with a dry run on dev:** the build behind
  `WorkflowPackages__PreviewSpecVersions=31` on `canada-east-ai-function-dev`, with dev's own
  registry in `consultdevcaeast`: the example packages migrated and smoke-run there, and the bulk
  migration run over copies of account packages, all with fictional inputs
  ([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1447#issuecomment-6957669427)).
  The copies are the account packages' sources only (they hold no patient text), published to
  dev's registry under the same owners' ids, readable only by the operator, and deleted when the
  dry run ends ([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1393#issuecomment-6984396609)).
  The dry run measures real durations against the 30-minute job limit (part 09 § 3.4; [decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1388#issuecomment-6992455660)).
  The review of each account package (§ 1.5) uses the dry run's jobs. Only after the contracts are
  released and these dev tests are done is `m39-build` merged into `main`; the first production engine
  release has 31 off.
- **Index step 3, the satellites,** are released and verified against migrated public packages
  (§ 7).
- **Index step 4, the bump:** #1571 (area 19) turns 31 on, released after the hold or a drain as
  `DURABLE_JOBS.md` says, and only when the owner approves it. Once that release is live, 31 is on for
  every eligible account. The preview setting is removed as part of that deployment, since the engine
  does not start while it lists a version the build already admits (part 09 § 2.1). Before it, record
  storage is set up (§ 1.5) and the operator checks that `judgement` version 1 exists in Foundry
  (step 1).
- **Index step 5, the public example packages,** migrate in one PR in `consultologist-workflows`,
  tagged one per push, with a live smoke run each.
- **Index step 6, account packages:** the notice to owners, the operator's bulk run (migrate, hand
  edits, publish, which moves the package's latest version and the account's pin together), then each
  owner's report (§ 1.5).
- **Index step 7, the production and operator pins move,** on the package author's word.
- **Afterwards, retirement of old specs** is #1450 (Milestone 40).

### 1.7 Rollback: pins back

Until old specs retire (#1450), the 30 load path stays, so **the operator can move account and
production pins back** to the pre-migration versions if the new release misbehaves. Each move is
recorded and announced to owners. The engine keeps running 30 throughout
([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1447#issuecomment-6924497114)).

- **Account pins go back with `scripts/restore-pins-v31.cs`**
  ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1570), ruling 5; [registry
  operations](../registry-operations.md), "Restoring the pins"), over the engine's operator route `Operator/RestorePin`,
  one account a call. It previews by default (`--write` writes) and reads the pins the bulk publish saved before its
  first publish (§ 1.5) and the bulk publish's record. For each package published, it moves the owner's pin from the 31
  version the bulk publish gave it to the exact version the saved pin resolved to, **only while the pin is still exactly
  that 31 version**, checked in the same conditional write that moves it: a pin changed since is left alone and
  reported. A write that worked but whose answer was lost (the conditional write answers false, and the pin read again
  is the saved version) is reported restored. **The engine checks the 31 version itself**
  ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1575), ruling 3), before it reads the pin: it
  refuses unless that version is a published specVersion 31 version of the package whose stamp says it was migrated from
  the version to restore. It always writes an exact 5–30 version, never `@latest` or a name alone, since **`@latest`
  still means 31**: the package's latest version stays the 31 one. It never moves a latest version, changes a published
  version or another setting, or starts a job. A package the bulk record does not have as published is reported and not
  sent (an `unknown` one counts as not restored; a `pin changed` one counts as not restored only when the pin its row
  found may run the 31 version: `@latest`, exactly the 31 version, any other pin of the package that is not an exact
  version (a name alone among them), or a bulk row with no `pin` member, though not a row saying the account has no pin;
  the restore moves only a pin that is exactly the 31 version, so that pin is the owner's to set, and the operator tells
  the owner). A package whose latest bulk row is *"not migrated: The package is already at specVersion 31."* (a later
  run replaced its published row) is reported `not published: already at specVersion 31`, not sent, and the run exits 1:
  its pin may be at 31, and the restore can't account for it. A package whose saved version is not the version the
  engine migrated from (the bulk row's `oldVersion`: the owner published another version after an earlier `--publish`
  run saved the pins), or whose row has no `oldVersion`, is reported as `saved version differs from the version
  migrated`, with both versions, and not sent: restoring to the version migrated instead is the owner's decision. Each
  result of a `--write` run is recorded with its time and the old pin; the new pin only in a `restored` row (written, or
  found there already), and the pin found in a row that did not write (always for `changed` and for `pin changed`);
  running it again is safe. The tool sends owners nothing: the operator announces a rollback to the owners the restore
  record names. Moving forward again is the bulk publish's rerun, which moves each pin to the version already migrated
  from it, only while the pin is still exactly the restored version (`pin changed` otherwise), and publishes nothing
  new. Building the tool does not approve running it: **the owner approves each production run.**
- **The rollback is rehearsed on dev before the bump** ([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1388#issuecomment-6993324671)): after the
  dry-run migration, the operator moves the pins back (the restore tool, above), runs a 30 job to
  completion, moves the pins forward again (the bulk publish's rerun), and records how long each move
  took. A rollback that hasn't been
  rehearsed doesn't count towards the go/no-go gate (index § 5).
- **The dry run also estimates the record's size and storage cost per job:** rows per job, bytes
  per row and the canonical record blob, from the dry run's jobs, reported before the bump (index § 5, step 4). It's one of the gate's conditions.
- **The dry run also measures the orchestration history's size and replay time** ([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1388#issuecomment-6993822677)) for the
  largest example package. The history must stay under 10 MB and no step's replay may take over
  2 seconds; if it's exceeded, the bump waits and #1493 (sub-orchestrations with a shared ceiling, Milestone 40) is pulled forward. (part 09 § 3.1). It's one of the gate's conditions.
- **A 30 version published after a rollback is migrated again before pins move** ([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1388#issuecomment-6992455660)), so a
  fix made at 30 while pins were back isn't lost when they move forward.
- **Library break points:** when an engine upgrade adds a break point (part 07 § 4.4), the
  operator has a republish path ([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1388#issuecomment-6992455660)): the affected 31 versions are republished, their
  `lock.json` taken at the new versions after the corpus re-render, and their pins moved, with
  the owners told as for the migration.

### 1.8 Every property required

At 31 every property of every format is listed in `required`, and an optional one is nullable
(part 02 § 3.3). The migration rewrites today's formats to match ([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1385#issuecomment-6959885810), [#1447](https://github.com/Consultologist/Consultologist-Blazor/issues/1447#issuecomment-6959888494)):
- **package formats and inputs' object fields** in each migrated package;
- **the 31 catalogue's formats** (`agents/v31/formats/`), written so and released in the contracts
  release (index § 5, step 1; § 1.6); the 5–30 catalogue's formats are unchanged.

Agents then return explicit `null`s for optional fields where they used to leave the key out.
**The record and History treat an explicit `null` as absent,** and the byte-equivalence report
(§ 3.2) notes the difference rather than failing on it.

### 1.9 Reserved ids are renamed

An id that 31 reserves (`input(s)`, `node(s)`, `check(s)`, `function(s)`, `test(s)`, `snippet(s)`,
`macro(s)`, `part(s)`, `renderer(s)`, `format(s)`, `deliverable(s)`, `param(s)`, `item(s)`,
`pass(es)`, `run(s)`, `profile(s)`, `value(s)`, `content(s)`) is renamed by the migration
([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1383#issuecomment-6961890910)).
**Object field names are never renamed:** they have no reserved list, since a field is always read
after `.value`, so 30's `title` fields keep their name
([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1385#issuecomment-6981863868)):

- **In example packages each rename is hand-chosen:** `example-nested-note`'s loop `parts` becomes
  **`sections`**, so `nodes/parts/…` becomes `nodes/sections/…` and `node.parts.…` becomes
  `node.sections.…` everywhere, `ret` values included. A hand-chosen rename is the `renames` of the
  package's `options.json` (§ 1.4): `{ "parts": "sections" }`.
- **In account packages the kind is added as a suffix:** a `for` loop `parts` becomes `parts_for`.
- **A rename that collides** with an existing id gets a numeric suffix (`_2`, `_3`, …), the id
  shortened first so the whole stays within 64 characters, and is listed in the report ([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1388#issuecomment-6992455660)).
- **Every rename is reported,** and every reference to it is rewritten: reads, `ret`, `in`,
  conditions, templates, test keys.

### 1.10 `whenEmpty` for migrated deliverables

[Decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1447#issuecomment-6980651765):
- **Account packages:** `"release"`, which keeps 30's behaviour (30 produces an empty deliverable
  as is).
- **Example packages, hand-chosen:** `"hold"` for `test/general`, `"fail"` for
  `example-nested-note`, and `"release"` for the rest. A hand choice is the `whenEmpty` of the
  package's `options.json` (§ 1.4), by deliverable id: `{ "consult": "hold" }` for `test/general`
  (whose `folderFormats` is `{ "standards": "standard_section" }`), `{ "note": "fail" }` for
  `example-nested-note`; a deliverable it does not name takes `"release"`.

## 2. The converter

### 2.1 Where it lives

**The conversion logic ships in the Milestone 39 library** (`Consultologist.PackageFormat`),
because the migration uses it; only the Editor's screen (a page, and the converter inside every
condition builder) waits for Milestone 41
([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1423#issuecomment-6957670275)).
The tool and the migration therefore never disagree. The converter isn't part of the format: the
format and the checker only ever see JSON Logic.

**Its surface** ([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1393#issuecomment-6984396609)).

```csharp
public static class WorkflowConditionConverter
{
    // 30's Scriban condition or let expression → canonical JSON Logic, typed against the package.
    public static ConversionResult FromScriban(string expression, ConversionScope scope);
}

public sealed record ConversionResult(
    JsonNode? Logic,                    // null when it can't convert
    string? ResultFormat,               // the type the checker gives it (boolean for a condition)
    IReadOnlyList<string> Reads,        // what it reads (input.x.value, node.x.value, item, pass, run.x)
    IReadOnlyList<string> Notices);     // one sentence per reason it can't convert
```

`ConversionScope` carries what the expression can read at its place (the package's inputs and
their formats, the nodes in scope and their formats, the loop context) so the result is
type-checked as the 31 checker will check it. The reverse direction, JSON Logic to text, is the
printer (part 03), which the converter reuses; there is one printer.

### 2.2 What it maps

30's conditions are Scriban boolean expressions (since 25, `WorkflowConditionAt25`), and 30's
`let`s are single Scriban expressions over pure builtins (`WorkflowLetAt30`). The converter maps
the subset that has a counterpart in 31's operation set (part 03), **using the table below as
written** ([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1447#issuecomment-6980651765));
the operations themselves, their signatures and their null rules are part 03's.

| At 30 (Scriban) | At 31 (JSON Logic) |
|---|---|
| a read: `node.x.value.y`, `node.x.content`, `item.id`, `item.value.y`, `pass.number`, `run.x` | `{ "var": "<the same path, with its root>" }` |
| a read of an input: `input.x`, `input.x.y` | `{ "var": "input.x.value" }` (or `input.x.content` for a text-format input), `{ "var": "input.x.value.y" }` |
| `a == b`, `a != b` | `{ "===": [a, b] }`, `{ "!==": [a, b] }` |
| `x == "lit"`, `x != "lit"`, with `x` text | `{ "in": [ trim(x)…, ["lit"] ] }`, `{ "!": [ { "in": [ trim(x)…, ["lit"] ] } ] }` (text is never compared with a literal by `===`, part 03 § 7), with `trim` on each text read of an input in `x`, an item of an input's list too (30 trimmed an input's text at its end; `trim` trims both), with a notice; a literal that starts with white space is a hand edit (A10-085); with `""` and `x` a text input read whole, with its null test (below); another comparison of an input's text with blank text is a hand edit (§ 2.3) |
| `a < b`, `a <= b`, `a > b`, `a >= b` | the same operators, two operands |
| `a && b`, `a \|\| b` | `and`, `or` (flattened: `a && b && c` is one `and`) |
| `!a`, with `a` boolean | `{ "!": [a] }` |
| `!a`, with `a` text | `{ "blank": [a] }` (§ 2.3) |
| `+ - * / %` on numbers | the same operators |
| `(x \| array.size)`, `x.size` on a list | `{ "size": [x] }`; compared, for a list that can be `null`, with its null test (below) |
| `string.downcase x`, `string.strip x` | `{ "lower": [x] }`, `{ "trim": [x] }` |
| `string.starts_with x "p"`, `string.ends_with x "p"` | `starts_with`, `ends_with` |
| `string.contains x "p"`, with `x` text | `{ "in": ["p", x] }` (on a list: a hand edit, § 2.3) |
| `date.parse "YYYY-MM-DD"` | the literal string, typed `date` by its comparison |
| a number, `true`, `false`, a quoted string | the JSON literal |
| `{ a: x, b: y }` (a `let`'s object) | the `object` operation (part 03) |
| `[x, y]` | a JSON array |

- **Equality is always written strict** (`===`/`!==`); `==`/`!=` are never written (#1386).
- **A 30 classifier's reads keep `.value.value`:** its format is the package format of its answers
  (§ 1.2), `classification`'s shape (`{ value: string }`) with `value` an `enum` of its values
  ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1508#issuecomment-7171415045), item 1), so a macro gated on a classifier's *yes* reads
  `{ "===": [ { "var": "node.<id>.value.value" }, "yes" ] }`. The built-in `judgement` (part 02
  § 4) is for classifiers written at 31; the migration doesn't rewrite a 30 classifier into it
  ([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1385#issuecomment-6982429387)).
- **The output is canonical:** the same input always gives the same bytes (RFC 8785 ordering for
  any object), so migrated packages diff cleanly and the round-trip fixtures are stable.
- **The size of a list that can be `null` keeps 30's meaning**
  ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1508#issuecomment-7171415045), item 2; revisited in #1533).
  30 read an absent list as `[]` and counted 0; 31's `size(null)` is `null`. A comparison of such a
  `size` is written so that a `null` list counts 0: `size(x) == 0` is
  `{ "or": [ { "===": [x, null] }, { "===": [ { "size": [x] }, 0 ] } ] }`; `size(x) > 0` and
  `size(x) != 0` are `{ "and": [ { "!==": [x, null] }, { ">": [ { "size": [x] }, 0 ] } ] }`; any
  other comparison with a number is the `or` form when it holds at 0 and the `and` form when it
  doesn't, and one with anything else is `{ "if": [ { "===": [x, null] }, c0, c ] }`, where `c` is
  the comparison and `c0` the same comparison with 0 in place of the `size`. The migration report still lists each such `size` (A10-027).
- **Text compared with a literal is compared on the input trimmed** (the same ruling; [ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1508#issuecomment-7199237966), item 6):
  `x == "lit"` on text is exact membership in a list of that literal, and each text read of an input
  in `x` is written `{ "trim": [read] }`, around the read itself where an operation stands over it
  (`input.x == "lit"` is `{ "in": [ { "trim": [ { "var": "input.x.content" } ] }, ["lit"] ] }`;
  `string.downcase input.x == "lit"` is `{ "in": [ { "lower": [ { "trim": [x] } ] }, ["lit"] ] }`). 30
  trimmed an input's text (a field's and an element's too) at its end before it compared; `trim`
  (part 03 § 5.2), the one trimming operation 31's JSON Logic has, trims both ends, so an input's text
  with trailing white space answers as at 30, and one with **leading** white space, which 30 kept,
  now matches where 30's did not. Production's 31 start already normalises an input's text as 30's
  did (`V31JobStarter` calls `ConsultGenerationJobStarter.NormalizeInputs`, whose
  `CanonicalText.Normalize` turns CRLF into LF and trims the end), so in production the written `trim`
  changes an answer only through leading white space (`" yes"` now matches `"yes"`); its end-trim
  matters where inputs reach the engine as given (the byte-equivalence harness, publish's in-package
  tests). An item of a loop over an input's list (`item.value` and its fields, and a nested loop's
  item over a list field of such an item) is an input's text, which 30 trimmed per element and per
  field, so its text reads are trimmed the same. A read the author already trimmed (`| string.strip`)
  gets no second `trim`; a node's text, or an item of a node's list or of a snippet folder, which 30
  compared as it was, gets none. A `null` text is in no list of text (`trim` of `null` is `null`), as
  30's `null` equalled no text. Each one is listed in the migration report (A10-074), whose clause on
  the trim is said only where a `trim` was written. A literal that starts with white space, compared with an input's
  text, could match at 30 and never matches a trimmed text, so no trim fits: a hand edit (§ 2.3).
- **Blank text is the exception.** 30 read an input's text not given, or given as white space alone,
  as `""` (a field's text too), where 31's start leaves out a text input absent or blank, which then
  reads `null` (part 02 § 8), and keeps a field as given. So a text input read whole compared with
  `""` is written with its null test, as a nullable list's `size` is: `input.x == ""` is
  `{ "or": [ { "===": [x, null] }, { "in": [x, [""]] } ] }` and `input.x != ""` is
  `{ "and": [ { "!==": [x, null] }, { "!": [ { "in": [x, [""]] } ] } ] }`, `x` the input's
  `{ "var": "input.x.content" }` (or `.value`), so an input not given or blank answers as at 30; each
  one is listed in the migration report (A10-075). Any other comparison of an input's text with
  blank text (`string.downcase input.x == ""`, `input.x == " "`, `input.x.y == ""`, and an item of an
  input's list's `item.value.y == ""`) is not written: a hand edit (§ 2.3). A node's text, or an item
  of a node's list or of a snippet folder, compared with `""` is `in [""]` as above: 30 kept it as
  written.

### 2.3 What it refuses, and `!x` on text

Anything outside the table gives `Logic: null` and one notice per reason, which the migration
turns into a hand edit (§ 1.4), with a notice. In particular:
- a builtin or pipe with no 31 operation;
- a comparison the 31 checker refuses by type (for example `<` on text), using **the checker's own
  sentence** (part 03);
- a read of `profile.*` in a condition, which 31 refuses (#1408);
- an assignment, a template, or more than one statement;
- `string.contains` on a list: 30 wrote the list as text and searched it, which 31's `in` on a list
  (membership) is not, so the hand edit's reason says so (A10-073,
  [ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1508#issuecomment-7171415045), item 2);
- a comparison of an input's text with blank text other than a text input read whole with `""`
  (§ 2.2): 30 read the input's text not given or blank as `""` and 31 reads it as `null` or as given,
  so no form is written that would answer otherwise, and the hand edit's reason says so (A10-076);
- a comparison of an input's text with a literal that starts with white space (§ 2.2): 30 kept the
  input's leading white space and could match it, and the `trim` written on the input never leaves
  any, so the hand edit's reason says so (A10-085, [ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1508#issuecomment-7199237966), item 6).

**`!x` on text converts to `blank(x)`**
([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1447#issuecomment-6980651765)).
It differs from 30 for **empty and whitespace-only text**
([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1507#issuecomment-7042190908)).
At 30 only `null` is falsy for a text: `""` is truthy, and an unset optional text input reads `""`,
so `!input.x` never holds at 30. `blank` counts `null`, `""` and whitespace-only text as blank,
which is what an author writing `!x` on a text meant. So **the migration report lists every such
conversion**.

**`strip(x) == ""` on text converts to `blank(x)`** (part 05 § 7), and `!=` to its negation. Where
`x` can be `null` at 31 and 30 read it as text (a node that did not run, a field of an object input
left out), `blank(null)` holds where 30's comparison did not; that difference is **expected**
([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1508#issuecomment-7171415045), item 8),
and the migration report lists each such conversion (A10-050).

### 2.4 How it's tested

- **Fixtures for every row** of § 2.2 and every refusal of § 2.3, with the expected bytes.
- **Semantic equivalence** ([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1393#issuecomment-6984396609)). For every condition in the public packages and the
  fixture set, 30's evaluator on the Scriban string and 31's evaluator on the converted JSON Logic
  are run on generated fictional inputs, including `null` and absent values, and **must agree,**
  except the documented `blank(x)` cases (§ 2.3: `!x` on empty and whitespace-only text, `strip(x) == ""` on a
  `null` text), which are listed as expected
  differences in the byte-equivalence report (§ 3), never silently accepted.
- **The Editor's round trip** (expression → JSON Logic → expression, over a fixture set covering
  every operation) is Milestone 41's, with its screen (#1423).

## 3. Byte-equivalence

**What the comparison is for** ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1556), rulings 1 and 2, 2026-11-30). 31 is meant to be a more
robust engine than 30. 30 may hold errors that are only being found now, so 31 may differ from it.
Comparing the two is a way to find problems, such as a model call whose result nothing uses.
Matching 30 byte for byte is not required. An agent judges each difference and decides whether it
is close enough: it records what 30 did, what 31 does, and why that is acceptable. **A difference
still needs the owner** when 31:
- loses, changes or repeats clinical text;
- releases something a check would have blocked;
- makes a model call whose result nothing uses, or sends the model patient text that 30 didn't;
- delivers to a different place, or delivers something 30 wouldn't have.

The comparison and its tests stay as regression tests, and an expected-difference rule never hides
a lost result.

### 3.1 The harness

- **Built first** (build area 1), as a safety net for an all-at-once release
  ([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1388#issuecomment-6905990797)).
  It finds the differences an agent judges (§ 3, above); it is not a standard 31 must match.
- **What it does:** renders the 30 package and the migrated 31 package on fixed fictional inputs,
  with model outputs **stubbed deterministically from the formats**, and compares **every prompt
  and every deliverable**, byte for byte.
- **The stubs** are generated from each node's format, deterministically, seeded by the node's
  key, item path and pass, so the same package and inputs always give the same stubs
  ([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1447#issuecomment-6980651765)).
  Format examples are Milestone 40 (#1402), so stubs don't rely on them.
- **The same deterministic harness** runs in-package tests offline (#1449) and the corpus re-render
  that must be byte-identical before any library upgrade (#1390).

### 3.2 The report

- **Reported, never a gate.** Each difference is listed with its file, its site and both texts'
  hashes, and marked **expected** where the rewrite declares and explains it (for example a
  whitespace form #1412 refuses, or a `!x` converted to `blank(x)`). An optional field that 30 left
  out and 31 sends as `null` (§ 1.8) is noted, never counted as a failure. The report **never
  blocks publish**, for public or account packages
  ([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1447)). The comparison
  runs for the fixture packages and the public packages. The bulk publish compares no text (the
  engine cannot run 30 offline), so an account package's report holds `texts: []` and counts of 0,
  which mean *not compared*, not *no difference* ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1556), ruling 2); the Editor shows no
  counts for it.
- **What it also lists:** every renamed id (§ 1.9), every `_macro` suffix (§ 1.3), every `!x`
  converted to `blank(x)` (§ 2.3), every suggestion made, and every node whose `reproducible` claim at 30 differed. Each is a string of `notices` in the report (below), so a notice that needs no edit is listed, never lost between the hand edits and the compared texts.
- **Expected differences.** A difference is marked **expected** only when the rewrite declares it and
  rules explain all of its bytes, each naming its ruling or section. Each difference within a text is credited on its own
  ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1508#issuecomment-7171415045), item 5): each rule
  undoes the difference it declares wherever it finds it, whatever else differs, and is credited only where that brings
  31's text nearer 30's; what is left after every rule is the unexplained remainder. A text with a rule credited and a
  remainder is **partly explained**, named with its rules and not expected; the report counts the explained, the partly
  explained and the unexplained. The rulings so far, each listed in the report with its reason:
  - **`!x` on text → `blank(x)`:** the two differ for **empty and whitespace-only text** ([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1507#issuecomment-7042190908); § 2.3).
  - **Two captures refused at 30 complete at 31:** `example-prior-letters` / `no-prior-letters` and
    `example-structured-intake` / `all-optional-inputs-unset`, because an empty list settles at 0 items and the job runs
    ([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1507#issuecomment-7042190603); part 04 § 2.4). `example-conditional-documents` / `encounter-kind-unset` is still refused: no deliverable's
    `if` holds.
  - **Reading `.content` of a skipped deliverable** reads `null` and no longer fails the job (ruling 1, [decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1507#issuecomment-7055767482)).
  - **A refused deliverable is withheld, not erased** (ruling 3, [decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1507#issuecomment-7055767482)): the rest of the job reads it as `null`,
    its state and check result stay readable, it is never delivered, and it is kept in the record under the usual retention.
    Only checks read a deliverable (part 06 § 6.7), so no compared text of a published package holds it, and no rule of the
    comparison names it (retired, [ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1508#issuecomment-7171415045), item 8).
  - **A required text input supplied blank** is refused at the start, as a missing one is (ruling 6, [decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1507#issuecomment-7055767482)).
  - **Every deliverable refused by its check:** the job is **Completed**, each deliverable refused with its sentence, not
    Failed (ruling 7, [decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1507#issuecomment-7055767482)).
  - **A macro body's trailing whitespace:** 31 drops exactly one final line ending (part 05 § 8.6), 30 trims all trailing
    whitespace (`TrimEnd()`); each body whose text differs is listed, naming this ruling ([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1507#issuecomment-7073314647), 1).
  - **Plain text escaped into a Markdown deliverable** (part 06 § 6.4): unescaping the 31 text gives 30's bytes. A `let` of text is escaped too, and its computed value unescapes it ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1508#issuecomment-7171415045), item 7, #13); so are plain-text items joined into a Markdown loop's `.content`, which a prompt that reads the loop holds escaped (D23, [ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1508#issuecomment-7171415045), item 8). A rendered or computed node's text is read stripped as well as whole, since a migrated deliverable composes each source stripped ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1508#issuecomment-7199237966), item 3). Unescaping also drops the two spaces the escape writes before each line ending at 31 ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1509#issuecomment-7209167166), item 1). The rule is `escaped-plain-text`.
  - **An explicit hard break the migration wrote** ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1509#issuecomment-7209167166),
    item 4; § 1.2): a single line ending inside a paragraph of a Markdown body, which 30's pipeline broke and 31's does
    not, ends with `\`; 31's text holds that `\` before the line ending, where 30's has none. The rule
    `explicit-hard-break`, after `escaped-plain-text`, removes a `\` directly before a line ending in any compared text,
    **a prompt's included**: a body a prompt reads or places is a site now
    ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1543), ruling 1), so a `\` in a prompt is
    part of this difference. It applies only in a package whose sources, with any hand edits laid over, hold a break the
    migration wrote (`Migration31Result.HardBreaks`, recounted for each overlaid body), and is credited only where that
    brings 31's text nearer 30's. No fixture has such a break, so it credits no text of the suite; a constructed package
    pins it (`ByteEquivalenceTests.ABackslashAPromptReads_IsExplainedByTheHardBreakRule`, a prompt placing a snippet
    written line per line, and unexplained once a word is also lost).
  - **A `markdown_block` read separated by a blank line** ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1543#issuecomment-7228887738)
    on 2026-11-27, item 6; § 1.2): a block read that had text beside it on its line, which 31 refuses, or a line of text
    next to its line, is separated from that text by a blank line the migration wrote; 31's text holds the line endings
    of that blank line where 30's has the read inside the line, or one line ending. The rule `block-read-own-line`,
    directly after `explicit-hard-break`, **only ever deletes line endings** from 31's text (two where the read stood
    inside a line, one where a line of text stood next to the read's line), at the places of the reads the migration
    separated (taken from the separated tags' positions in the migrated sources, hand edits laid over: the read's line of
    only tags, the blank line, the line of text anchored by its first literal word; never any tag-ended line), only in a
    package with such a read (`Migration31Result.MovedReads`, file → count), and is credited only where that brings
    31's text nearer 30's. It deletes no `\` and no other character, so it can never excuse a lost word. Where a read
    rendered empty, its trailing space and the blank line beside it are one run of white space that neither this rule
    nor `empty-read-trailing-space` brings nearer alone, so the comparison tries a pair of rules, one of them this one,
    kept only where the two together do (`edge-unruled-whitespace`'s `problems`). It credits `composer-macros`'
    `echoes` (its `body_echo` snippet), `sections_note` and the `letter_body` prompt (the hand-edit overlay's
    `section_intro` and `section_close`, separated by hand in the form the pass writes), `edge-unset-object`'s `note` in
    `intake-unset` and `edge-unruled-whitespace`'s `problems`.
  - **A format's description sent** ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1508#issuecomment-7171415045), item 7, #3): 31 sends the
    `description` of a format, at the top or on a property, where 30's sent format had none at that place; beside § 1.8's
    change the rule `sent-format` sets it aside. A description that differs from 30's, a title, `$schema` or `$id` stay
    unexpected.
  - **A classifier's answers sent as its format** ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1508#issuecomment-7171415045), item 7, #3, format descriptions sent): 30 sent
    a classifier no format and ended its prompt with *"Answer with exactly one of: <values>."*, which the migration drops
    ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1508#issuecomment-7199237966), item 7); 31 sends the answers' format (§ 1.2) after the prompt, as every `custom` binding is sent.
    The rule `sent-format` explains exactly that: 30's last line taken off 30's text, and the custom trailer and a format of
    `value` alone, closed, an `enum` of the values 30's line lists in its order, with nothing else sent but a description
    (no title or `$id`), off 31's.
  - **A reply is never a template** ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1508#issuecomment-7171415045), item 7, #5): 30 rendered a
    reply holding `{{` as a template before it composed; 31 never does. The rule `reply-never-a-template` puts back, where
    31's text holds such a reply as written, or stripped as a migrated deliverable reads a source (`| string.strip`; [ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1508), 2026-11-26, item 3), the reply as 30 rendered it (with no variable), and explains a job 30 failed
    because a reply did not render (*"Node '<id>' reply failed to render"*) where 31 completed that node and the job: the
    status, and each deliverable only 31 composed (`composer-sources` `awkward-texts`, `unparseable-reply`).
  - **An input's trailing white space is kept** ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1508#issuecomment-7171415045), item 7, #6): where
    31's text holds an input's text value whole and 30's holds it with its trailing white space trimmed
    (`input-trailing-whitespace`; `composer-sources` `item-names-and-bounds`).
  - **A failed job's prompts follow its dispatch order** ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1508#issuecomment-7171415045), item 7, #9):
    both jobs failed at the same reply, refused at both (an empty one by the node's `failIfEmpty`, or one its format
    refused under `onInvalid: fail`, as an answer outside a classifier's values), and each sent what its dispatch order
    reached first; a text only one side has is explained (`failed-job-dispatch-order`; `composer-sources` `failed-item`,
    `edge-answer-outside-set` `answer-outside-set`).
  - **`onInvalid: flag` is retried** ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1508#issuecomment-7171415045), item 3; § 1.2):
    30 kept a reply that did not fit its format and ran on; at 31 the node asks once more with the validation error, then
    fails. The status and each text only 30 has are explained (`flag-becomes-retry`; `edge-flag`), and in that node's
    prompt the retry's text at its end, so another rule may credit the rest (31 sends the format's description).
  - **A `before`/`after` node macro is a marker** ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1508#issuecomment-7171415045), item 7, #10; D3, § 1.4):
    30's engine placed the macro's body before or after the node's reply, joined by a blank line; at 31 the model writes
    its marker where the hand-edited instruction says. 30's reply never held a marker for it, so the comparison writes
    the marker into the captured reply where the instruction asks, alone on the reply's first line (before) or its last
    (after); a macro the model chose is never given one (above). The rule `before-after-macro-marker` explains the
    placing prompt's instruction, and in a text that holds the body only the white space between the body and the reply
    (`composer-macros`).
  - **A `while` that ran no pass beside another source** (the controller's ruling on #1508, as the owner
    [ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1508#issuecomment-7179739459) for a flow that ran
    nothing, Q3; § 1.2): both compose the while as empty text, but 30's composer dropped its part with its separator, where
    31's template keeps the blank line between it and the next source; no `if` can drop a separator and keep the text
    (`while-no-pass-separator`; `composer-sources` `summary_then_opening`).
  - **A loop's item, stripped by the node the migration wrote** ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1509#issuecomment-7207709261),
    item 1; § 1.2): a `for` whose `.content` is read returns each item through a `rendered` node that strips it, as 30
    trimmed each item it composed, so the texts that read the loop are 30's (`composer-sources` `awkward-texts`: the
    prompts `opening`, `closing`, `plan_gate.draft_plan`, `tone_case.plain_line` and the deliverables `topics` and
    `topics_then_opening` equal); the node's own text is 31's alone. The rule `loop-item-strip-node` credits it exactly
    where the node is one the migration wrote (`Migration31Result.StripNodes`, or an edit's own laid over it from
    `strip-nodes.json`) and its text is the old `ret`'s text for that item, trimmed. It is not a rule that loop items are
    trimmed: no text that 30 and 31 both produce is excused by it.
  - **An item that did not run** ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1508#issuecomment-7199237966),
    item 4; Q4 stands): past a loop's `max`, or with its body skipped, an item writes nothing at 31 (§ 1.2's guard), where
    30's template loop wrote its fixed text for it; that text is 30's alone (`loop-item-not-run`; `edge-items-not-run`).
    30's fixed text for an item that never ran was 30's defect. The rule matches the guard body's text with each read as a
    wildcard on one line, and **an identity read stops before the literal text that follows it in the body** (the next
    piece of literal text, white space counted, before the following tag, after later tags, or the body's tail), so its
    wildcard cannot swallow another item's result ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1543),
    ruling 5); a body with no literal text after an identity read is credited nothing. A comparison rule never excuses a
    lost result: an item's result lost from 31's text is reported unexplained.
  - **A chosen macro's final line ending** ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1508#issuecomment-7199237966),
    item 5; no migration change; R5): a macro the model chose whose body ends in a line ending stands where its marker
    stood with that one line ending dropped, as 31 renders every body (part 05 § 8.6), where 30 wrote the body whole: the
    white space after the body's last word is 30's less one line ending (`chosen-macro-final-line-ending`;
    `edge-unruled-whitespace`).
  - **An empty read's trailing space** ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1508#issuecomment-7199237966),
    item 5; no migration change): a 30 macro written as a snippet (D4) whose line ends in text, white space and one read
    keeps that white space at 31 where the read rendered empty, which 30's macro trimmed: the spaces or tabs before the
    line ending, or the text's end, are 31's alone (`empty-read-trailing-space`; `edge-unruled-whitespace`).
  - **An item named by its position** (part 04 § 2.7; an empty `itemLabel` field too,
    [ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1508#issuecomment-7171415045), item 4): the loop's
    label and the position at 31, where 30 gave the input's label (`position-names-from-the-loop`).
  - **A count over an accepted name** ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1543),
    ruling 6): a count computed from an accepted name follows the name. The rule `count-over-accepted-name`, directly
    after `position-names-from-the-loop`, credits a number in 31's text only where a `computed` row of the run takes
    `size` of one text read (a row's `.content`, the expression reading that path alone), the row's value is what the
    expression gives on 31's text, that value stands exactly once in the compared text, and 30's text for that read (the
    capture's deliverable or `rendered` node whose 31 text is the counted one) is equal to 31's or its own difference is
    wholly explained by the other rules (never by this one); the number is then put back as the expression gives it on
    30's text. `composer-sources` / `item-names-and-bounds`: `deliverable.tally`, 30's `Topic section length: 414`
    against 31's `404`, the topics' names following the loop (`Topics 4` against `Requested topics 4`). A number one
    more, or a counted text that also loses a word, stays unexplained.
  - **A macro the model chose, gated by its classifier** ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1508#issuecomment-7171840295), items 1
    and 2; § 1.2): the classifier's prompt is 31's alone, and the comparison answers it from the capture, `answer: true`
    exactly where 30's reply for the placing node held the macro's marker (`macro.<id>.content`, with the macro's 30 id where the migration renamed it); a captured reply is
    replayed as 30's model wrote it, no marker added for a macro the model chose (for one 30's engine placed before or after
    the reply, below, 30's reply never held a marker, and the comparison writes it in). The rule `macro-choice-classifier` explains the classifier's prompt, and the
    placing prompt only where it holds the macro's 31 instruction in place of its 30 one, that one or it with one
    "otherwise" clause removed, where the classifier answered yes, and lacks that 30 instruction where it answered no.
  - **One message per deliverable, where 30 sent one per job** ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1507#issuecomment-7082078968), 1): a migrated package delivers each
    deliverable by `pdf` in its own message. No compared text carries it, so the report says it in its `notices`. A job whose
    every deliverable is blocked still sends the link-only email, as 30's reply did: a 30 behaviour kept, not a difference ([ruled](https://github.com/Consultologist/Consultologist-Blazor/issues/1507#issuecomment-7086202369)).

  Rulings 2, 4 and 5 of the same list ([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1507#issuecomment-7055767482)) are not differences of the comparison: a failed loop item still
  fails the job (2, 31 keeps 30), a `while` with `checkFirst` reading its own body is refused at publish (4), and a numeric
  `enum` is supported (5).
- **It notes a package whose estimated worst case passes the job limit** (30 minutes, or a
  total-work limit, part 09 § 3.4) ([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1388#issuecomment-6992455660)), with the estimate. The dry run on dev measures real
  durations (§ 1.6).
- **Where it goes:** for each migrated account version, the migration report is attached to its
  publish record: its hand edits, its notices and its choices (`options`), with no compared text. The
  Editor and History show it. For the public packages, the report with its compared texts is attached
  to the migration PR.
- **Its shape** ([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1389#issuecomment-6984743967)). One JSON document (`migration-report.json`) beside the publish
  report in the version's folder: the old and new versions, the hand edits made, the **`notices`** (an array of strings, `[]` for none), the
  **`options`** the package was migrated with (its `options.json`, § 1.4), the **`counts`** of the texts that differ
  (`{ "explained", "partlyExplained", "unexplained" }`), and one entry per compared text with
  `{ "site", "oldHash", "newHash", "equal", "expected", "explanation", "rules", "unexplained" }`, with
  `explanation` `null` unless `expected` is true, `rules` the ids of the rules credited (`[]` for none) and `unexplained`
  whether a remainder no rule explains is left. Like the other derived files, it never lives in source.

### 3.3 The fixtures

Captured from today's engine **before** any 31 code changes it:
- every public package's prompts and notes on fictional inputs (`example-nested-note`,
  `example-conditional-sections`, `test/general` and the rest);
- **generated deliverable templates** reproducing today's composer bytes (#1406);
- **the built-in Scriban renderers matching the C# renderers** (`concept_bullets`,
  `concept_context`, #1397);
- **the converter's** fixtures and equivalence vectors (§ 2.4).

The Editor's round trip (#1410) is no longer one of Milestone 39's safety nets; it moved to
Milestone 41 with the Editor
([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1447#issuecomment-6924328714)).

## 4. The snapshot test

**The migration writes one test per package** from its migrated run
([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1447#issuecomment-6924070749)),
so every migrated package starts with one test pinning its behaviour. It follows #1449's grammar
([part 07](07-compiled-documents.md)): fictional `inputs`, every input listed; fixed `profile` and
`run` values for exactly what the package reads; `outputs` stubbed per agent node, item and pass
from the harness (§ 3.1), keyed by key with root; and `expect` holding the resulting prompts and
deliverables **by hash**, since exact text would put a whole note into the package and a hash pins
the same bytes ([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1447#issuecomment-6980651765)).

- **Its id is `migration_snapshot`, at `tests/migration_snapshot.json`**
  ([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1389#issuecomment-6979256096)).
- Like every test, it runs offline in CI, and at publish, where a failure blocks publish. Its
  result goes in the publish report, never in a job's record.

## 5. The conformance suite

Released with the spec in `consultologist-package-format` (index § 5, step 1; § 1.6), exported by the
library's generators as for every spec bump
([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1388#issuecomment-6957680891)):

- **A valid and an invalid package for every refusal sentence** in parts 01 to 07; each invalid
  package carries the exact sentence it must produce.
- **Golden tests:** every built-in operation's output (any change to output bytes is a major
  version, #1390); the printer's text for every operation, with `=`/`≠`; the built-in renderers;
  Scriban dialect features (#1425).
- **Null and absence vectors** for every JSON Logic operation, one per rule in part 03's table.
- **Text-handling vectors** for `lower`, `trim`, `words` and `has_word` ([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1388#issuecomment-6992455660)), pinned to the
  .NET runtime and Unicode version `lock.json` records (part 07 § 4.1), so a runtime change that
  moves case mapping or word characters is caught.
- **Number vectors:** IEEE doubles, non-finite results giving `null`, and `integer` as a kind of
  `number` (part 03 § 7).
- **Markdown escape vectors:** CommonMark's backslash escapes for ASCII punctuation, and the
  first space or tab of each line as its character reference ([part 06](06-checks-deliverables-profile.md)).
- **Fixtures for the compiled documents:** fixture packages with their expected `resolve.json` and
  `lock.json` bytes and hashes, `requires` and `needs`, and the publish report (including the
  ceiling note and test results).
- **The schemas** of the 31 file kinds, of `resolve.json` and `lock.json` (with their media types,
  `application/vnd.consultologist.resolve+json` and `application/vnd.consultologist.lock+json`),
  of the publish report (`application/vnd.consultologist.publish-report+json`), and the dialect's
  meta-schema (`urn:consultologist:spec:31:dialect`).
- **The published constants:** `FormatBounds`, `SourceBounds` (as `bounds.json`,
  [part 01](01-files-and-scopes.md)), the reserved ids, the producer values (with those reserved
  for Milestone 40), and the Markdig extension list
  for the pinned Markdig version.
- **Migration vectors** ([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1393#issuecomment-6984396609)). 30 packages with their expected 31 output and notices, so an
  outside implementation of the migration can be checked too.

## 6. Author documentation

**Rewritten before the example packages publish at 31**
([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1388#issuecomment-6957680891)),
with JSON Logic throughout and `===`/`!==` in every example:

- the workflows repository's README (`consultologist-workflows`);
- the app's Help page;
- the spec's own examples (`package-format-v31.md` in the package-format registry);
- the pattern of computing a list, subject or argument in a `computed` node and naming it (#1473);
- the recipes in `docs/customizable-workflow/` that teach a 30 construct ([decided](https://github.com/Consultologist/Consultologist-Blazor/issues/1393#issuecomment-6984396609))
  (for example `macro-classifier-gating.md`, whose `when: node:<id> == yes` becomes a macro `if`
  in JSON Logic), each updated or marked as applying to 30, and the 31 migration documented for
  authors of the public repository (`migrate-workflow-package.cs --to 31`, the notices, the
  report).

The converter's own expression syntax is documented on its page, with the screen, in
Milestone 41 (#1423).

## 7. The satellites

Decided on [#1447](https://github.com/Consultologist/Consultologist-Blazor/issues/1447#issuecomment-6957669427):
not in lockstep any more. The contract is `WorkflowPackages/Current`, which changes **by addition
only** ([part 09 § 4](09-engine-and-pages.md#4-the-satellites-contract-workflowpackagescurrent)).
Each satellite is updated **before the cutover** to work with 30 and 31 alike:

| Satellite | Today | Its work |
|---|---|---|
| **Copilot agent** (`consultologist-copilot-agent`) | `IntakeCardBuilder` builds Teams intake cards from `Id`, `Label`, `Required`, `Type`, `Values`, `Items`, `Fields`; offers `Macros` as per-run choices | add the trailing `Format` member to its mirrored `WorkflowPackageInputResponse`; use `oneOf` titles from `Format` for enum choices where present, and the bare values for a plain `enum`; offer an optional boolean as three states (unset, yes, no), sending unset as `null`; treat an empty `Macros` as "no choices"; show *"This workflow needs the web app"* with a link for any input it can't render |
| **Zoom app** (`consultologist-zoom-app`) | mirrors the engine DTOs | the same |
| **SMART panel, email intake** | read the same endpoint or start jobs | checked against the contract; no change expected |

- **Filed as issues in their own repositories,** linked from the build parent issue.
- **Released and verified against migrated public packages** (on dev first) before the engine
  bump (§ 1.6).

## 8. What moved to Milestones 40 and 41

Milestone 39 ships one version; these were decided out of it, or filed for later, during the
design.

**Milestone 40: inputs to delivery, typed and verifiable**

| Issue | What |
|---|---|
| #1422 | Export `resolve.json` to CNCF Serverless Workflow (`workflow.sw.json`), a descriptive view; moved 2026-11-17, since a view needs no spec version |
| #1453 | Revisit null in JSON Logic: required guards, or a library's default null behaviour |
| #1455 | Review a `semantics` block for `resolve.json`; Milestone 39 relies on `specVersion` alone |
| #1456 | Re-evaluate a `default` member for inputs; Milestone 39 migrates macro choices to optional booleans |
| #1457 | The same macro placed twice in one node's template |
| #1399 | The interactive graph: Cytoscape.js compound nodes, drawn from `resolve.json` |
| #1454 | Graphviz as a diagram renderer, with ports |
| #1439 | The producer values reserved at 31 (`grounded`, model text verified against the input), and recording each value's model, agent version and settings; the node's `producer` member is already in 31 |
| #1438, #1440, #1441 | the `extracted` and `attention` producers, a name for `adata`, and grounding |
| #1479 | `via: "producer"`: an agent chosen by producer alone (the value is reserved, and refused, at 31) |
| #1445 | Recording an agent's tool calls |
| #1448 | `x-phi`: marking which values can contain patient data |
| #1450 | Retiring old spec versions: refuse publish, refuse new jobs, remove load paths; old records always readable |
| #1426, #1427 | Revisit inline schemas in `format`; revisit the name `channel` |
| #1451 | Markdown formats by flavour (CommonMark, GFM, Markdig) |
| #1420 | Importing functions from other packages |
| #1417 | Personal (account-level) macros |
| #1402, #1415 | Formats carrying fictional examples; closed formats verifiable; live-model tests (#1449) |
| #1442 | Input kinds beyond text and typed values |
| #1465 | Normalising line endings to Windows `\r\n` instead |
| #1466 | Revisiting the `reproducible` member |
| #1467 | Data types for snippets |
| #1468 | Dynamic sizes for snippet folders |
| #1469 | Scoping between built-in, catalogue and package ids |
| #1471 | Reviewing the allowed JSON Logic operation set |
| #1472 | A broader `has_word` |
| #1473 | Author documentation for computing a value and naming it |
| #1474 | Requiring a non-null `maxParallel` |
| #1475 | Revisiting the `for` forms refused in templates |
| #1476 | Narrowing the snippet guard to refuse only recursion |
| #1477 | Revisiting `requires.evaluator`, towards off-the-shelf components throughout |
| #1478 | Requiring model-derived or run-dependent values in reads (both flags are already written on every node header at 31) |

**No milestone (eventually)**

| Issue | What |
|---|---|
| #1458 | Move the JSON Logic evaluator from Corvus to json-everything's JsonLogic, paying its fee |
| #1459 | Move value validation from Corvus.JsonSchema to JsonSchema.Net, paying its fee |

Either swap must leave golden tests and a corpus re-render byte-identical.

**Milestone 41: the Editor at the new format**

| Issue | What |
|---|---|
| #1423 (UI) | The condition converter's page and its place in every condition builder, with the pattern tester; the logic is the Milestone 39 library built in #1447 |
| #1410 | Deliverables as tree items with their own panes, built from blocks; its byte-identical round trip |
| #1411 | The three-column deliverable builder |
| #1413 | The step-by-step debugger |
| #1414 | The lineage view (debugger and History) |
| #1418 | The macro pane |
| #1421 | A pane for every folder |
| #1470 | The Editor's suggestion to switch between `enum` and `oneOf` |
| (editing) | Editing and publishing 31 packages at all: until then they are view-only ([part 09 § 8](09-engine-and-pages.md#8-the-editor)), "Run tests" in the Editor (#1449), and the Editor's "upgrade to 31" |

## Refusals

Sentences this part's tools write. The grammar's sentences are in parts 01 to 07; the engine's
and the pages' in part 09. The wording below is the starting text. It follows the style rules in [index § 7](index.md#7-refusal-sentences) and is used as written in Milestone 39 and reviewed in #1483 (Milestone 40); every sentence is listed in [refusal-sentences.md](refusal-sentences.md).

- The script, when hand edits remain (#1447): *"written; hand edits remain"*
- A hand-edit notice: *"Hand edit needed in <file>, <member>: <reason>."*
- The hand-edit reason for a prompt reading the profile: *"the prompt reads profile.<field>, which a 31 prompt doesn't read; move it to a deliverable or a macro body."*
- A package left at 30, in the owner's notice: *"<package> stays at version 30 for now: <reason>. Its pin is unchanged; you can migrate it in the Editor when Milestone 41 arrives."*
- A colliding rename, in the report: *"Renamed '<id>' to '<new id>'; '<id>_<kind>' was already taken."*
- The worst-case note: *"<package> could run for about <n> minutes in the worst case; this engine stops a job after <limit> minutes."*
- The publish record of a migrated version (#1447): *"migrated by the operator from <old
  version>"*
- The bulk publish's record, for a package it cannot publish (§ 1.5): *"not migrated: <reason>"*, the reason the
  refusal's sentence; in the owners' list, beside the notice above: *"This package stops working when specVersion 30
  is retired."* (A11-015)
- The bulk publish, asked for a package no account's pin names (§ 1.5): *"<package> is not the account's active
  account package; the bulk publish migrates only the account package an account's pin names."* (A11-016)
- The bulk publish's owners' list, for a package the engine did not answer for (§ 1.5): *"The engine did not answer
  for this package; check whether it was published before sending this list."* (A11-017)
- A converter refusal on type: the 31 checker's own sentence (part 03), unchanged.
- A converter refusal for anything else: *"The condition '<expression>' uses
  <construct>, which has no JSON Logic form at 31: rewrite it by hand."*

## Proposed in this part

Nothing. Every point is decided; refusal sentences are used as written and reviewed in #1483 ([refusal-sentences.md](refusal-sentences.md)).
