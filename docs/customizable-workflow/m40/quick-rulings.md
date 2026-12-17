# Milestone 40 planning: the quick rulings

The issues the triage (`triage.md`) set aside for one-line rulings, as the owner ruled them. Each
entry gives the ruling, what the planning agent read or measured for it, and what happens to the
issue. Nothing here is built.

**On GitHub, done on the owner's word on 2026-12-17 for batch 1:** each ruling is posted on its
issue; #1455, #1461 and #1484 are closed; #1453 and #1477 are in Milestone 42. The issues designed
in a slice (#1465, #1474, #1485) and the two for the Placements round (#1457, #1476) stay open.

## Batch 1 (2026-12-17)

Ten issues, each read in full with its comments.

**#1471 was not a quick ruling.** The owner's comment of 2026-12-08 on the issue settles it
(round 6, `producers.md`). The triage listed it by its title. It is designed, in slice 3.

### Kept as 31 has it

| Issue | Ruling | What happens to the issue |
|---|---|---|
| #1453 `null` in the rule language | 32 keeps 31's rules: a comparison with `null` is false; arithmetic and dates give `null`. No required guards, and no alignment to a library's default. | moves to Milestone 42, beside #1458 (the evaluator) |
| #1455 a `semantics` block in `resolve.json` | none is added | closes |
| #1461 `all_pass` on an empty or `null` list | it keeps failing; `count_pass(list, 0, …)` accepts "nothing to judge" (round 6 kept both as built). A "not judged" outcome is raised in the gates round if that round needs it. | closes |
| #1477 `requires.evaluator` and standard components | nothing to decide without #1458 and #1459 | moves to Milestone 42, beside them |
| #1484 empty snippet-folder items | an empty body stays allowed | closes |

**Read for #1484:** no item is empty today. In the migrated `general` and `test/general` fixtures
all nine section standards have a body (201 to 598 bytes). The node `section_instructions` tests
`blank(item.content)` in a part's `if`, so the rule guards the case where someone clears a
standard. The live packages were not read.

**Not counted for #1453:** how many conditions compare an optional value.

### #1474: every parallel loop states its maximum

- **32 refuses `maxParallel: null` on a parallel loop.**
- **A sequential loop has no `maxParallel` at all.**
- **The migration writes 15** for every uncapped loop: the most the format allows. The value is
  the agent's judgement.
- **Measured:** all 40 parallel loops in the 25 migrated fixtures are uncapped today, so the
  change reaches every migrated package.
- **Slice:** 6, with the migration (the agent's placement).

### #1465: `\r\n` is the one form, everywhere

The owner switches the canonical line ending from `\n` to `\r\n` in this milestone.

1. **One form and one hash throughout:** stored package files, text inside a run, and delivered
   text. The hash in the record is then the hash of the bytes the clinician receives.
2. **The model boundary is the one exception** (the owner). The engine converts `\r\n` to `\n` in
   everything it sends to a model, as a fixed step, and converts replies back.
3. **The record hashes the `\r\n` form of a prompt.** The design states that what is sent is that
   text with `\r\n` made `\n`, so the sent bytes can be reproduced from the recorded ones. This is
   lossless because no lone `\n` or lone `\r` exists inside the engine.
4. **Every line ending in a reply becomes `\r\n`** before anything is checked, stored or hashed:
   `\n`, `\r\n` and a lone `\r`, in plain replies and in every string of a structured reply.
   Marker checks run after the conversion. A lone `\r` is converted, not refused.
5. **Typed inputs and extracted documents are converted the same way on arrival.**
6. **It is its own plan,** built straight after the scaffold and before the converter. The
   scaffold has to prove 32 identical to 31, so the switch cannot be inside it; the converter
   produces text, so it is written once with `\r\n`.

**Consequences read in the code** (about twenty files of the format library handle line endings):

- Intake normalises to `\r\n` instead of `\n`. Every source hash changes; the contract
  repository's conformance files (11,709 in `v31`) and every golden are regenerated.
- The three hash definitions change. The scaffold plan's decision D5 says they stay as 31's, so
  D5 holds for the scaffold only and the switch's plan changes them.
- A part's lines are joined with `\n` today, and a rule can write `\n` in a literal. Both need a
  rule in the switch's plan.
- The Editor reads `\n` from a browser text area and must convert.

**Measured on 2026-12-17** (throwaway scripts in `/home/factory/Projects/M40/scratch-crlf/`,
outside the repository; the eight fictional notes of `docs/research/Detected-Producer-Test-Notes.md`;
56 calls and 8 probe calls to `judgement` version 1 and `test-json` version 48, both on
`gpt-5.6-sol`; each prompt sent with `\n` and with `\r\n`):

| What | `\n` | `\r\n` |
|---|---|---|
| Extra input tokens, prompts of 27 to 37 lines | none | 2 or 3 a prompt (under 0.5%) |
| Classifier answers, 8 notes, 2 runs each | 16 | the same 16 |
| Marker placed once, alone on its line (12 replies each) | 12 | 12 |
| Mean reply length, text agent | 157 tokens | 147 tokens |
| Replies containing `\r\n` | 0 of 28 | 0 of 28 |

- The reply-length difference is inside the run-to-run spread (125 to 204 tokens).
- **Replies always arrive with `\n`,** whatever the prompt used.
- **Limit:** one model. The open-weight models intended for agents are not chosen and were not
  measured, which is one reason the engine sends `\n`.
- **Not measured:** the line endings of extracted documents.

### #1485: pairing two lists, proved at publish

31 refuses every pairing by position, because a loop's `.value` drops skipped items: two loops
over one list that each skip a different item give two lists of the same size, misaligned by one.

- **32 allows pairing where publish can prove every item has its match,** in two situations:
  - both lists come from one source list with every item kept: the list itself, a `map` of it,
    the `.items` of loops over it;
  - both lists' keys are known at publish: snippet folders, joined on a named member.
- **An unmatched item refuses publish.** Every item must be matched.
- **There is no run-time check** (the owner). Only the publish check.
- **Refused:** a model's reply list, an input list, a loop's `.value`, a `filter` result. Nothing
  can be proved about them at publish.
- **Conditions:** a loop's `.items` is allowed whatever `if`, `until` or `max` it has, because
  `.items` keeps every item with its state. The rule reading a pair handles an item that did not
  complete.
- **A `null` list** (its loop did not run) gives `null`, as round 6's list operations do. It is
  not an unmatched item.
- **Still refused:** two list members of one model reply, and `list[n]` anywhere.
- **Slice:** 3. Its plan settles the operation's name and typing, and whether pairing by position
  and joining by key are one operation or two; the owner is asked before that plan is written.

**What it adds:** pairing a list with its own `map`s adds nothing a single `map` cannot write.
The new abilities are joining the outputs of two separate loops item by item, and joining two
snippet folders by a member.

**Joining a model's reply by key is not in 32.** It is #1612 in Milestone 42: a format keyword
that guarantees one element per key, checked when the reply arrives, where `onInvalid` can retry.
It overlaps with #1416's combined classifier, and the measurements in #1598 to #1600 decide both.

### #1457 and #1476: a grilling round of their own

The owner approves building both, and they are designed together in one short round, placed
before slice 5 because they change the record.

- **#1457, the same macro placed twice.** 31 refuses it (S05-048). Allowing it needs: each
  placement numbered in template order, counting parts' text and placed snippets; a numbered
  marker (`macro.<id>.2.content`; a number cannot be an id); each offered placement's marker
  exactly once in the reply; one record row for each placement, which changes the record's row
  keys, the provenance contract and History. No migration step.
- **#1476, narrowing the snippet guard.** The guard is not the real rule: 31 also refuses a part
  placed in a part's text and a macro placed in a macro's instruction, written directly. So the
  feature is "parts and macros may nest". It needs a cycle check at publish with a sentence
  naming the path; a nested part or macro offered only when every `if` above it holds, its row
  linking each; and the counting through nesting that #1457 also changes.

## Batch 2

Not started: #1522, #1527, #1533, #1534, #1542, #1550, #1593, #1594.
