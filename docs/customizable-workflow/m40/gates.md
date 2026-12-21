# Milestone 40 planning: the gates round

The round for slice 4 (#1608): #1547 (publish works out each node's gate), #1592 (every node
gets its own `if`), #1534 (a macro's question compiled to a classifier) and #1428 (body `if`s).
Each issue was read in full with its comments. Nothing here is built.

**State: the round is finished (2026-12-17).** Every question is ruled. On the owner's word
the round is posted on #1547, #1592, #1534 and #1428, #1428 is in Milestone 42, and #1614 is
created in Milestone 42. (#1614 is in Milestone 43 since the owner split Milestone 42;
`triage.md` has the list.)

## Read and counted (2026-12-17)

The 25 migrated fixture packages, with throwaway scripts in
`/home/factory/Projects/M40/scratch-gates/`, outside the repository. The live packages were not
read. Reads are found by text search, so the reader counts are approximate.

| What | Count |
|---|---|
| Top-level nodes | 107 |
| Of those, every reader is gated | 27 |
| Of those, with an `if` of their own | 3 |
| Top-level nodes read only by per-item-gated nodes inside a loop | 0 |
| `if` flow nodes | 5, each with one child (a leaf) and `else: null`; none wraps a loop |
| Macros | 42; 8 gated by a hand-wired `judgement` node |
| Body `if`s outside renderers | 13: 7 test whether an object is there, 3 a state, 1 a pass number, 2 a data value that 31 refuses |

- **The 30-to-31 migration wrote its gates as an ordinary `if`.** The source file carries no
  mark; the migration report has a sentence for each (`Migrate.Gates.cs`, A10-087).
- **One rule may hold 1,000 expression nodes** (`bounds.json`, `expressionNodes`).
- **32 already has `some`, `all` and `none`** (round 6, `producers.md`; slice 3). The agent's
  first recommendation on the loop case said `some` belonged to Milestone 42. That was wrong, and
  the question is asked again.

## Ruled by the owner (2026-12-17)

### #1592: every node has its own `if`

1. **`for`, `while`, `if` and `case` nodes each take an `if`,** with the leaves' meaning.
2. **The `if` flow kind's decision member is renamed,** so `if` is the gate on every node. The
   new name goes to the names round (#1595).
3. **A flow node skipped by its own `if` reads as one inside an untaken branch reads at 31:**
   state `skipped`, with `.value`, `.items` and `.content` reading `null` (part 04).
4. **The 31-to-32 migration unwraps** an `if` flow node that only gates one child (the owner; the
   agent recommended leaving them). The agent doing the migration makes the change, and the
   author can change it afterwards. The detail is below, after ruling 12.

### #1547: the derived gate

5. **A read by a condition is a use.** A node read by a node's `if`, a flow's decision or a
   deliverable's `if` is needed whenever the thing deciding could still run. The condition it
   feeds cannot gate it; the conditions above it can.
6. **Only a node's own `if` makes it a node that may not run.** The derived part is the `or` of
   what its readers need, so whenever a reader runs, the node it reads has run. Publish checks
   this, and an author is never asked for a null guard because of a gate they did not write.
7. **Gates the 30-to-31 migration wrote:** the 31-to-32 migration removes a node's `if` only when
   it equals, in canonical form, the gate publish derives for that node at 32. It writes a notice
   for each one it removes or leaves. Every other `if` stays as the author's own.
8. **The size limit is the existing bound of 1,000 expression nodes.** Publish refuses a gate over
   it and never shortens one.
9. **Readers inside loops.** Where the per-item condition reads only the item and values outside
   the loop, publish derives the gate with `some` over the loop's own list. Where it reads a node
   inside the loop, publish refuses, and "always run" is the author's way out: the gate would
   wait for the loop while the loop's items wait for the node. A `some` gate is false on an
   empty or `null` list, so the node is skipped then; it waits for the list.
10. **"Always run" stands as decided on 2026-11-30:** a node member with a required reason,
    allowed only where publish cannot derive a gate, refused anywhere else, never written by the
    engine or a migration, and shown in `resolve.json`, the publish report and History. Its name
    goes to the names round.
11. **The record says why a node was skipped:** a required enum with two values, the node's own
    `if` or "not needed", and for "not needed" the readers whose need was false. When both
    halves are false the row says own `if`, which is checked first. Names go to the names round.
12. **A gate tests the loop's list for every reader inside a loop.** A reader inside a loop
    needs a node only when the loop's list has at least one item, and, with a per-item
    condition, at least one item that passes it. The node waits for the list wherever the list
    comes from. A `null` list counts as empty (round 6's rule for `some`). The owner first ruled
    that a gate never tests an empty list, and replaced that after ruling 9 made the two loop
    cases disagree.
    - **The cost, reasoned and not measured:** nothing when the list is an input or a snippet
      folder. When the list is another node's output, the node starts after that node finishes,
      so the job is longer by at most the shorter of the two.
    - The effect on job times is measured in slice 4 (#1547 point 5).

**The unwrap (ruling 4), in detail.** Only an `if` flow node with exactly one child and no
`else` is unwrapped; one with an `else` or several children stays.

- The child moves up one level and keeps its id. Its `if` becomes the wrapper's decision, joined
  by `and` with any `if` it already had.
- Every read of the wrapper or of the child's old path is rewritten to the child's new path.
- Where the child's id clashes with a sibling, the agent doing the migration chooses a new id.
- The wrapper's label and description are dropped, and a notice names each unwrap.

### #1534: a macro's question

13. **The new macro member follows round 8's `question` rules:** plain language, not blank,
    placing only package text and `kept` leaves. Its name goes to the names round.
14. **The 31-to-32 migration replaces a hand-wired macro classifier** with the new member and
    notifies the author (the owner; the agent recommended leaving them), only when the macro's
    `if` is the classifier's only reader:
    - the classifier's question becomes the macro's question, and the classifier node is removed;
    - the read of its answer is removed from the macro's `if`; whatever else the `if` tests stays;
    - a classifier that something else also reads is left, with a notice;
    - the notice says the generated classifier reads what the placing node reads, which can
      differ from what the hand-wired one read, so answers may change.
    **Amended** (`package-questions.md`, P7; `migration-round.md`, A2): the author writes a
    generated classifier's body in the macro's `classifier` struct, and the migration moves the
    hand-wired classifier's body there unchanged, with the `question` as a hand edit. So the
    text it reads does not change.
15. **Publish generates one `judgement` node for each macro with a question, in each node that
    places it.** It appears in `resolve.json`, the record, the diagram and History like any
    node, with a member saying it was generated from the macro. Its gate is the macro's `if` and
    the placing node's gate; inside a loop it runs once for each item. A macro placed twice in
    one node still has one classifier. Its id and row key are settled in slice 4's plan.
16. **A classifier for each placement of the same macro is #1614, in Milestone 42.**
    The owner's option, posted on #1614 the same day: several questions on one macro, keyed by
    id, with each placement naming its question. Keys and not positions, since a reordered list
    would silently change which question a placement asks. 32 can already give one text under
    two questions: two macros whose bodies place one shared snippet. The owner confirmed this
    as the way to do it at 32, with the example of one side-effects text offered for several
    drugs, each under its own question.
    **Withdrawn by the owner on 2026-12-21:** the option of several questions on one macro. A
    macro keeps one question. One text under several questions is written one way only:
    separate macros whose bodies place one shared snippet. Posted on #1614 on the owner's
    word, below the comment of 2026-12-17 that gives the option.
17. **A generated classifier is treated as any other classifier by round 8's rule (#1416),** so
    several macro questions of one placing node go out in one combined call where round 8
    allows it. **Amended** (`package-questions.md`, P3): the combining switch stays out of
    Milestone 40, so this reads "once the switch exists"; until then each question is its own
    call. Not re-checked: round 8's conditions against macros with different `if`s; slice
    4's plan must.

### #1428: body `if`s

18. **32 keeps 31's rule:** a body `if` tests recorded facts only, and whether a nullable object
    is there. The issue moves to Milestone 42 beside the export (#1422). Moving the tests into
    headers needs a per-item header construct; 7 of the 13 body `if`s are presence guards that
    would still need a home.

## Left to slice 4's plan

- The measurement of waiting (#1547 point 5).
- The statement that gates cannot prevent every unused call: a step fails, a loop stops early,
  a check blocks a finished deliverable (#1547 point 4).
- The other parts that change (#1547 point 9): scheduling, the diagram, `requires`, the
  sentences, the in-package tests, the conformance cases.
- The generated classifier's id and row key, and round 8's conditions checked against macros
  with different `if`s.
- The tests #1547 lists, the `case` branch test among them.

## For the names round (#1595)

The `if` flow kind's decision member; the macro's question member; "always run" and its reason;
the skip-reason enum and its reader list; the member marking a generated classifier.
