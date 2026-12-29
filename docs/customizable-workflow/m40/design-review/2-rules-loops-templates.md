# Review 2: the rule language, loops, functions, gates, templates, macros, classifiers

Seat: the engineer who must build these.

## What was read

- **In full:** `design-32/index.md`, `CONVENTIONS.md`, `03-rule-language.md`,
  `05-loops-functions-gates.md`, `06-templates-and-macros.md`; of `01-files-and-members.md`
  §§ 2, 3, 6 to 14.2, 18, 19 and 20; `design-rulings.md` (R1 to R97); `gates.md`;
  31 part 04 §§ 1 to 4.
- **In part, where the three parts point:** part 04 § 7 (classifiers); part 07 § 1.4 (check loops);
  part 09 §§ 4.3, 4.7 and 6.2; part 10 by search; 31 part 03 §§ 4.1, 4.2, 5.1, 6.2; 31 part 05
  §§ 7.1, 8.4, 8.6; `macros-round.md` M1 to M20; `quick-rulings.md` #1485;
  `open-decisions-proposals.md` E45, E52, E60; `placements.md` "What may nest";
  `PlanRunner.Loops.cs` (item names and the loop heading).
- **Not opened:** parts 02 and 08 beyond searches; `producers.md`, `names.md`,
  `package-questions.md`, `input-kinds.md`, `formats.md`, `migration-round.md` beyond searches;
  issues #1547 and #1592; the fixtures.

## Counts

| Class | High | Medium | Low | Total |
|---|---|---|---|---|
| cannot work | 1 | 2 | 0 | 3 |
| contradiction | 0 | 1 | 3 | 4 |
| wrong against its source | 0 | 1 | 2 | 3 |
| gap | 0 | 2 | 1 | 3 |
| example breaks rules | 0 | 1 | 1 | 2 |
| stale | 0 | 0 | 2 | 2 |
| **Total** | **1** | **7** | **9** | **17** |

## Findings

### F1. The standard check loop falls into the "no derivable gate" case, and a `some` gate over `.items` cannot copy the per-item condition

- **Class:** cannot work
- **Severity:** high
- **Where:** part 05 § 7.4 and § 7.6 (case 1); part 05 § 7.3; part 07 § 1.4; part 03 § 3.2 and
  § 3.3; 31 part 04 § 2.6
- **Quotes:**
  - 05 § 7.6: "a reader inside a loop whose per-item condition reads anything other than
    `item.value` and values outside the loop: a node inside the loop, `item.id`, `item.content`,
    `item.title` or any other member of `item`"
  - 07 § 1.4: "The check's own `if` skips the items that did not run:
    `{ "===": [ { "var": "item.state" }, "completed" ] }`."
  - 05 § 7.3: "What a check reads is needed whenever the check's `if` holds"
  - 03 § 3.2: "A loop over `.items` then reads `item.state`, `item.value`, `item.nodes.<id>`"
  - 03 § 3.3: "A list operation's `item` has `.value`, and `.accumulator` in `reduce`, beside
    `.parent`."
- **Why it is a fault:** In a loop over another loop's `.items`, `item.value` is the produced value
  and `item.state` is the item's state. Inside `some` over the same list, `item.value` is the whole
  element, so the same facts are `item.value.value` and `item.value.state`. A gate that copies the
  per-item condition under `some` reads the wrong member. And the documented check-loop `if` reads
  `item.state`, which is "any other member of `item`": a top-level node read only by such a check
  is then in case 1, publish refuses, and the author must write `alwaysRun`. R47 says such a node
  "runs, as at 31". The two cannot both hold.
- **What would settle it:** a ruling by the owner. Either a node read by a check in a check loop is
  needed whenever the check loop is (the coarse gate, as P5 gives a `while`), or publish translates
  the per-item condition for a loop over `.items` (`item.state` to `item.value.state`) and case 1
  is narrowed. A count of fixture checks in check loops that read a node outside the loop would
  show how many packages are hit.
- **Confidence:** fairly sure. Not checked: #1547's body; whether a fixture has a check in a check
  loop that reads a top-level node only it reads.

### F2. A `some` gate over a snippet folder has no stored form: a rule may not read `snippet.*`

- **Class:** cannot work
- **Severity:** medium
- **Where:** part 05 § 7.4; part 03 § 1 and § 3.1; `design-rulings.md` R97
- **Quotes:**
  - 05 § 7.4: "Publish writes that gate with `some` over the loop's own list" and "nothing when
    the list is an input or a snippet folder."
  - 03 § 3.1: "A rule never reads `profile.*`, `snippet.*`, `part.*`, `macro.*` or `renderer.*`."
  - R97: "A rule still never reads `snippet.*`"
  - 03 § 1: "A derived gate is a rule that publish works out for a node."
- **Why it is a fault:** The part 01 § 8.1 loop runs over `snippet.standards`. A reader in its body
  with an `if` on `item.value.heading` needs a gate `some(<the folder>, …)`. No `var` path names a
  folder, and `join` was given a special string form for exactly this reason. Publish could expand
  the folder at publish into an `or` of one condition for each item, but the design does not say
  so, and that form counts against the 1,000-node bound differently.
- **What would settle it:** a ruling or a plan decision on the stored form for a folder loop
  (expanded at publish, or a reference string as in `join`), and for the case with no per-item
  condition ("the list has at least one item").
- **Confidence:** sure that the two texts clash. Part 10 K15 leaves "how derived gates use `some`"
  to slice 4, but does not name this (see F17).

### F3. Examples read a loop's body node by its qualified path; the rule is the bare id

- **Class:** example breaks rules
- **Severity:** medium
- **Where:** part 01 § 8.2 (line 980); part 06 § 15 (line 1181); part 09 § 6.2 (line 776);
  against part 05 §§ 2.3 and 4, and 31 part 04 § 1
- **Quotes:**
  - 01 § 8.2: `"while": { "===": [ { "var": "node.refine.judge.value.verdict" }, "revise" ] }`
  - 06 § 15, a `rendered` node inside the loop `sections`: `{{ node.sections.draft.content }}`
  - 05 § 4: "What a pass reads is unchanged: this pass's nodes by bare id"
  - 31 part 04 § 1: "`ret` is the only member that takes this qualified form: references elsewhere
    still resolve outward by bare id"
  - 31 part 04 § 3.5, the same loop: `{ "var": "node.judge.value.verdict" }`
- **Why it is a fault:** Part 01 is the reference for every shape. Its `while` example reads the
  body node `judge` as `node.refine.judge`, which by the kept rule is a read of the node `refine`
  with a member `judge`, and is refused. Part 05 § 2.6 writes the same kind of read correctly
  (`node.read_letter.value.answer`). A builder who follows part 01 builds a second read form.
- **What would settle it:** a correction. The sources support the bare id: `node.judge.value.verdict`
  and `{{ node.draft.content }}`.
- **Confidence:** sure. No ruling in `names.md`, `gates.md`, `producers.md` or
  `package-questions.md` mentions a change (searched, not read in full).

### F4. The reason given for R77 is false: a part's text is not a file

- **Class:** wrong against its source
- **Severity:** medium
- **Where:** part 06 § 13.2; part 01 § 12.1; part 04 § 7.6; `design-rulings.md` R77; against
  part 01 § 7.2 and 31 part 05 § 7.1
- **Quotes:**
  - 06 § 13.2: "A part's text is a file in its node's folder, and a macro is one file with no
    folder to hold it."
  - 01 § 7.2: "`prompt.parts.<id>.text` | array of strings | no | the part's lines | unchanged
    from 31"
  - 01 § 6: "A leaf node is `nodes/<id>.md`"
  - 31 part 05 § 7.1: "`parts`, in an agent node's header" and "`parts.<id>.text` | array of
    strings"
- **Why it is a fault:** A part is a member of the node's header, in 31 and in 32. An agent node is
  one file and has no folder. So the stated reason for "`prompt.parts` must be `null`" does not
  hold: a `classifier` struct could carry `parts` inline exactly as a node does. Three parts repeat
  the sentence, and a builder may read it as a new file kind.
- **What would settle it:** a ruling by the owner: keep R77 for another reason (E43's "the struct
  declares no parts"), or drop it. Then remove the sentence from the three parts.
- **Confidence:** sure of the clash. Not checked: whether the owner had another reason.

### F5. A `pair` of two loops' `.items` cannot be given a format, and no site can hold it

- **Class:** cannot work
- **Severity:** medium
- **Where:** part 03 § 9.4 and § 9.3; part 05 § 2.1; part 01 § 6 (`format`)
- **Quotes:**
  - 03 § 9.4: "The two names must match the properties of the format the node names. Publish
    checks it"
  - 03 § 9.4: "Not ruled: the type of each of the two members beyond 'the properties of the format
    the node names'; and whether a `pair` or a `join` may be written in a condition, where no node
    names a format."
  - 01 § 6: "`format` | a format name, or a named format narrowed | … never an inline schema"
  - 05 § 2.1: "`in` is a reference string that names a list. It is never an expression"
- **Why it is a fault:** The use #1485 names as new is "joining the outputs of two separate loops
  item by item", and the part's own first example pairs two `.items` lists. Each member is then an
  `.items` element (`item`, `title`, `state`, `reason`, `value`, `content`, `nodes`). No named
  format exists for that element, and a package format file cannot write one (`nodes` is keyed by
  body id). So the `computed` node that would hold the pair has no `format` to name, a loop's `in`
  cannot hold the expression, and a condition is "not ruled". The open note understates this: as
  written, the example has nowhere to live.
- **What would settle it:** a ruling before slice 3's plan: an engine-defined type for an `.items`
  element that a format may refer to, or `pair` allowed directly as the list of a list operation
  and of a loop's `in`.
- **Confidence:** fairly sure. Not checked: part 02 in full for a format of the `.items` element
  (searched, none found).

### F6. A `while` body node that nothing reads: refused outright, or allowed with `alwaysRun`

- **Class:** contradiction
- **Severity:** medium
- **Where:** part 05 § 4 and § 7.6
- **Quotes:**
  - § 4: "A body node that is neither returned nor read is still refused (31 part 04 § 10.1)."
  - § 7.6: "A node that nothing reads is refused at publish, unless it carries `alwaysRun` with
    its reason." and "Every node kind may carry it"
- **Why it is a fault:** For a node in a `while` body that nothing reads, one sentence refuses it
  with no way out and the other lets `alwaysRun` rescue it. The 31 sentence also offers a different
  fix ("name it with ret, read it from a body node or from the check"). The builder must pick which
  check runs and which sentence the author sees.
- **What would settle it:** a ruling: whether R53 replaces 31's refusal for `while` bodies, or the
  31 refusal stays and `alwaysRun` is refused there.
- **Confidence:** sure.

### F7. Moving a hand-wired classifier into a macro: its own `if`, its place and its number of calls are not said

- **Class:** gap
- **Severity:** medium
- **Where:** part 06 § 19 (the steps table) and § 13.1; part 09 § 4.7, step 51; part 01 § 12.1
- **Quotes:**
  - 09, step 51: "is moved into that macro's `classifier` struct (part 01 § 12.1), with its body
    unchanged. The classifier node is removed."
  - 01 § 12.1: "The struct has no `if`."
  - 06 § 13.1: "One `judgement` node for each macro with a question, in each node that places it"
    and "Inside a loop it runs once for each item"
  - `gates.md`, "Read and counted": "The 30-to-31 migration wrote its gates as an ordinary `if`."
- **Why it is a fault:** A hand-wired classifier is a node with an `if`, a `title` and one place in
  the graph. The struct has none of these. The step does not say what happens to the node's own
  `if` (dropped, or joined into the macro's `if`), nor what happens when the node sat at the top
  level and the macro is placed inside a loop or by two nodes: the one call becomes one for each
  item or each placing node, and the answers can differ between them. Part 09 lists why "the
  answers may still change" and names neither.
- **What would settle it:** a ruling on the node's `if`; and a rule for step 51 when the
  classifier's scope differs from the placing node's (leave it as a node with a notice, as step 53
  does).
- **Confidence:** fairly sure. Part 09 was not read in full. Not counted: how many of the 8
  fixture macros have the case.

### F8. Pairing: what "one source" means for publish is not defined, and § 9.2 reads as refusing lists that § 9.1 allows

- **Class:** gap
- **Severity:** medium
- **Where:** part 03 §§ 9.1, 9.2 and 9.4
- **Quotes:**
  - § 9.1: "both lists come from one source list, with every item kept | the list itself, a `map`
    of it, the `.items` of loops over it"
  - § 9.2: "an input list | the same [nothing can be proved about it at publish]" and "a model's
    reply list | nothing can be proved about it at publish"
  - § 9.4: "`pair` | lists that publish cannot prove come from one source with every item kept"
- **Why it is a fault:** A loop over `input.sections.value` is the commonest loop. Is
  `pair(input.sections.value, node.sections.items)` allowed ("the list itself" with "the `.items`
  of loops over it") or refused ("an input list")? The text supports both. The proof is also not
  stated: whether a `map` held in a `computed` node still counts, whether it is transitive (an
  input list with the `.items` of a check loop over the production loop's `.items`), and whether
  two reads of one reference inside different loop items are "one source".
- **What would settle it:** a plan decision that states the proof as a rule over references, with
  one accepted and one refused example for each row of § 9.1.
- **Confidence:** fairly sure. The same wording is in `quick-rulings.md` #1485, so the gap is in
  the source.

### F9. Two parts disagree on whether two points about a `judgement` answer are rules

- **Class:** contradiction
- **Severity:** low
- **Where:** part 03 § 7; part 04 § 7.2
- **Quotes:**
  - 03 § 7: "The proposal it answers adds two things that neither R65 nor R78 repeats: the
    refusal holds on an operand of `and`, `or` or `!`, and a nullable boolean of any other format
    keeps the plain `null` rules"
  - 04 § 7.2: "and also `!== true` and a bare read, alone as a condition or as an operand of
    `and`, `or` or `!`" and "The refusal covers the `judgement` format's `answer` only. A nullable
    boolean of any other format keeps the plain `null` rules"
- **Why it is a fault:** Part 04 states both as rules. Part 03, which owns the rule language,
  reports them as things no ruling repeats and does not say they hold. The checker's builder needs
  to know whether `{ "and": [ answer, x ] }` is refused.
- **What would settle it:** a correction of part 03 to state both. R65 refuses "a bare read", and
  an operand of `and` is one.
- **Confidence:** sure of the difference.

### F10. Part 01's macro example writes an instruction the macros round forbids

- **Class:** example breaks rules
- **Severity:** low
- **Where:** part 01 § 12.1 (example and its own bullet); part 06 § 7.3 and § 8.4;
  `macros-round.md` M4, M6, M16
- **Quotes:**
  - 01 § 12.1 example: "Place the following marker, alone on its own line, at the end of the
    plan:"
  - 01 § 12.1 bullet: "The sentence on how to write a marker is not written in the instruction."
  - 06 § 7.3: "It says what the text is and where it goes" and "It does not say how a marker is
    written."
  - 06 § 8.4, the same file: "A fixed paragraph of follow-up advice goes at the end of the plan."
- **Why it is a fault:** The reference example keeps 31's wording: it says how to write the marker
  and does not say what the text is. Part 06 shows the same file with a different, conforming
  instruction. The classifier's question also differs between the two ("the plan" in part 01,
  "the note" in part 06 § 13.6).
- **What would settle it:** a correction of part 01's example to part 06's.
- **Confidence:** sure.

### F11. "So no document changes" does not hold for an empty or a long item name

- **Class:** wrong against its source
- **Severity:** low
- **Where:** part 05 § 2.5 and § 8; part 06 § 15; part 01 § 8.1; R1; against 31 part 04 § 2.7 and
  `src/Consultologist.PackageFormat/V31/Run/PlanRunner.Loops.cs` (lines 309 to 327, 620)
- **Quotes:**
  - 05 § 2.5: "The migration writes that node, so no document changes"
  - 05 § 8: "written by rule, from the field the loop's `itemLabel` named"
  - 31 part 04 § 2.7: "a value that is empty after trimming falls back to the position name" and
    "a name is trimmed and cut to 120 characters ending in '…'"
- **Why it is a fault:** At 31 the heading is the item's name: the field trimmed, cut to 120
  characters, or the position name when the field is empty. The migrated node writes
  `## {{ item.value.<field> }}`, the raw field. A section whose title field is empty gets `## `
  where it had `## Sections 2`, and a long or padded title prints in full.
- **What would settle it:** a correction ("no document changes where the field is not empty, not
  padded and at most 120 characters"), or a heading node that reproduces the fallback.
- **Confidence:** sure of the 31 behaviour in the design and the code. Not checked: whether any
  fixture has such a field value.

### F12. Part 05 § 6 cites "(§ 7.2.1)" to "(§ 7.10)" for 31's sections, inside a part that has its own § 7

- **Class:** stale
- **Severity:** low
- **Where:** part 05 § 6, the list "What 32 keeps (31 part 04 § 7)"
- **Quotes:** "Record keys go through the call node … (§ 7.9)."; "A macro's `if` is evaluated
  where the macro is placed … (§ 7.10)."; "Calls nest at most 15 deep … (§ 7.8)."
- **Why it is a fault:** In this part § 7.9 is "What the record says when a node is skipped" and
  § 7.10 is "Gates and a macro's generated classifier". The same part uses "(§ 7.9)" for its own
  section in § 2.6. A reader who follows the reference lands on unrelated text.
- **What would settle it:** a correction: write "31 part 04 § 7.9" in each.
- **Confidence:** sure.

### F13. `index.md` and `CONVENTIONS.md` stop before the last rulings

- **Class:** stale
- **Severity:** low
- **Where:** `index.md`, "How far to trust this draft"; `CONVENTIONS.md`, "A later ruling
  overrides an earlier one"
- **Quotes:**
  - index: "R86 to R95 followed, also that day" (the rulings run to R97; part 03 cites R97)
  - index: "Nineteen decisions are left, each to a slice's plan." and then "Part 10 now holds 215
    open entries: 95 decisions for the owner"
  - index: "ruled 11 as R65 to R76"; `design-rulings.md`: "10 ruled as R65 to R70, and E29 as R71
    to R76"
  - CONVENTIONS: the order of rulings ends at "`migration-round.md` A1 to A21 (12-21)"
- **Why it is a fault:** The precedence list does not place `design-rulings.md` or the accepted
  proposals of `open-decisions-proposals.md`, which override much of what it lists. The index
  gives two different numbers for the decisions still open.
- **What would settle it:** a correction of both files.
- **Confidence:** sure of the quotes. Not checked: part 10's own count.

### F14. Three lists of what `item` carries in a loop over `.items` differ

- **Class:** contradiction
- **Severity:** low
- **Where:** part 03 § 3.1 (roots table) and § 3.2; part 05 § 2.4; part 07 § 1.4
- **Quotes:**
  - 03 § 3.1: "`item` | inside a loop: `.id`, `.value`, `.content` (a snippet folder's item only),
    `.parent`, and `.title`."
  - 03 § 3.2: "A loop over `.items` then reads `item.state`, `item.value`, `item.nodes.<id>` and
    the element's `title`"
  - 07 § 1.4: "`item.value`, `item.nodes.<id>.value`, `item.state` and `item.reason`"
- **Why it is a fault:** The table a checker would be built from omits `.state`, `.nodes` and
  `.reason`. Part 05 § 2.4's table omits them too. Whether `item.reason`, `item.content` and
  `item.item` are readable in such a loop is said in one place or none.
- **What would settle it:** a correction: one table of `item`'s members for each loop source, in
  part 03 § 3.1.
- **Confidence:** sure.

### F15. "A package's format file is an object, an array or an enum" against the union file

- **Class:** contradiction
- **Severity:** low
- **Where:** part 01 § 14.1, two places; part 05 § 5.3
- **Quotes:**
  - "A package's format file is an object, an array or an enum (plain or labelled, nullable or
    not). Any other scalar file … is refused"
  - "The union format of an `if` or a `case` … is a file too, with `anyOf` at its root"
- **Why it is a fault:** A file whose root is `anyOf` of `plaintext` and `classification` is none
  of the three. E4 and E57 were accepted in one batch and the list was not widened.
- **What would settle it:** a correction: add the union file to the list, and say it is allowed
  only as the `format` of an `if` or a `case`.
- **Confidence:** sure.

### F16. A macro placed through a snippet that has an `if`: whether its classifier is asked is not said

- **Class:** gap
- **Severity:** low
- **Where:** part 06 §§ 6.4, 10.1 and 13.1; part 05 § 7.10; R17
- **Quotes:**
  - 06 § 6.4: "a snippet placed in a part's text may place a part of that node, a macro and a
    snippet"
  - 06 § 13.1: "Where the macro is placed in a part, or sits in a folder with an `if`, the
    classifier is asked only when every `if` above it holds"
  - 06 § 6.1: "Its `if` is evaluated at each placement"
- **Why it is a fault:** R17 names a part and a macro folder. A snippet with an `if` can now carry
  a macro placement. If the snippet's `if` is false the macro cannot be offered, yet no text says
  the snippet's `if` is in the classifier's gate. The builder must guess, and one answer spends a
  model call for nothing.
- **What would settle it:** a correction that names the snippet's `if` among "every `if` above".
  E45's wording ("every `if` above at least one of the placements") supports that reading.
- **Confidence:** fairly sure.

### F17. "How derived gates use `some`" is cited as left to slice 4 by `gates.md`; that list does not hold it

- **Class:** wrong against its source
- **Severity:** low
- **Where:** part 03 § 15.4; part 10 K15; `gates.md`, "Left to slice 4's plan"
- **Quotes:**
  - 03 § 15.4: "Slice 4's plan: how derived gates use `some`, and the measurement of waiting
    (`gates.md`, 'Left to slice 4's plan')."
  - `gates.md`, the list in full: the measurement of waiting; the statement that gates cannot
    prevent every unused call; the other parts that change; the generated classifier's id and row
    key and round 8's conditions; the tests #1547 lists.
- **Why it is a fault:** The notes did not leave the form of a `some` gate to a plan. The design
  presents F1 and F2 as deferred work when no ruling deferred them.
- **What would settle it:** a correction of the citation, and F1 and F2 put to the owner.
- **Confidence:** sure.

## The five that matter most

1. **F1.** The documented check loop reads `item.state`, which the closed list of "no derivable
   gate" refuses; and `item.value` means two things in a loop over `.items` and in `some`.
2. **F3.** Part 01's reference `while` reads a body node by a qualified path that the kept rule
   refuses; two template examples do the same.
3. **F5.** The pairing round's own first example has no format it can be typed with and no site
   that can hold it.
4. **F4.** R77 rests on "a part's text is a file", which neither 31 nor part 01 supports.
5. **F2.** A gate over a snippet folder loop cannot be a rule, since a rule never reads
   `snippet.*`.

## The design as a whole

- Parts 03, 05 and 06 each restate part 01 and each other. The generated classifier is stated in
  full in parts 01, 04, 05 and 06. That is where F9, F10 and F14 come from.
- The "Not ruled" sections mix closed entries ("Answered", "Ruled") with open ones. A builder
  cannot see the open list at a glance. Remove the closed ones.
- The gate model is the least finished topic in this seat. It is described by cases and by two
  examples over a data list. It has no statement of the stored gate, of "per-item condition", or
  of what a reader in a part, a snippet or a check loop needs.
- Examples are fragments of one made-up package but differ between parts (`standards` has two
  items in part 01 and three in part 05; `draft_plan` has three bodies). One checked package in
  the repository would serve better than the per-part copies.
- Many statements end with "Not checked" or "Not tried on any package". The whole of functions
  (part 05 § 6) is in that state. A plan should not start from them without one worked package.
- Bare "(§ n)" references are ambiguous between this design and 31. Always name the document.
