# Milestone 40 planning: a round on macros, not yet held

**State: saved on 2026-12-18 at the owner's request. Nothing here is ruled, read or counted.**
The owner will go through these points in a grilling round, in Milestone 40 or in Milestone 43;
which one is not decided. No issue is opened for it and nothing is posted.

## The owner's points, as written

For Macros:

- I would like to settle how to differentiate between ordered macros or just have the AI place
  it.
- Would like a way to actually set the sentence that is used as the prompt that is placed.
- Have ability to use `macro.x.content` and have it be conditional based on the condition and
  other `if` statements just like the calling of `macro.x.prompt`

**Withdrawn by the owner on 2026-12-20, as not necessary:** a fifth point, which asked whether
a rendered node reading `macro.x.content` makes `ordered` obsolete on agent nodes, or whether
`ordered` could be used in generated nodes. It is not part of the round.

**Also withdrawn by the owner on 2026-12-20:** the third point, "Have a way to set both the one
used for ordered macros and the one where the AI places it." The owner wrote it assuming the
macro file would know whether it is ordered. That is the node's job, so one sentence on the
macro is enough and the node adds its own when it is ordered.

## The owner's later thought on the first point (2026-12-20)

Not ruled. In the owner's words:

- The ordered against the automatic placement would be done by the node, not by the macro
  file.
- The macro's prompt text would be along the lines of
  ``Condition (condition) has been met, place `{{ macro.x.content }}` appropriately.``
- If the node is ordered, the node would append something along the lines of
  `Place all macro content calls in order.`

**Read in part 05 § 8 of the 31 design the same day, for the round:**

- **`ordered` is already the node's.** It is a required boolean on every `agent` node (§ 8.5),
  and at 32 it sits in `prompt: { format, parts, ordered }`. A macro file has no such member.
- **`ordered: true` is only a check on the reply:** the triggered markers must come back in the
  order their placements appear in the prompt. The engine adds no sentence to the prompt, so
  the model is told about order only if the author wrote it. A reply out of order goes to
  `onInvalid`.
- **The macro's prompt text is its `instruction`,** written by the author, holding the macro's
  own marker exactly once. Only a triggered macro's instruction reaches the prompt.
- **§ 8.3 says the instruction "says only where: never 'if …, otherwise nothing'".** A sentence
  that tells the model which condition was met is not written by the engine today, and no
  operation turns a condition into words for a prompt.
- **So where a macro goes is decided by wording today:** an instruction may name a place or
  leave it to the model. Nothing in a header says which.

**What the thought leaves for the round:** whether the appended sentence is the engine's, the
author's, or either (the `sentence` member's `true` or a string, as on `onInvalid`); where in
the prompt it goes; whether a macro gets a default instruction when the author writes none;
whether and how a condition is put into words for the model.

## Asked by the owner on 2026-12-21: a snippet in a macro's `question`

The owner asked whether the plan lets a `question` place a snippet, so that the same question
can have different content. **It does,** by two rulings read the same day:

- Round 8 (#1416, `producers.md`): a question may place package text and any `kept` leaf: a
  snippet, the `item` of a loop over a snippet folder, a closed input, a closed node output.
  Simple placements only. A free input, an open node output, and an unguarded `null` are
  refused.
- The gates round (#1534, `gates.md`, ruling 13): a macro's `question` follows the same rules.

**Found unsettled, for this round or slice 4's plan:** whether a macro's question may place
`item`. A macro belongs to no node and can be placed both inside a loop and outside one;
ruling 13 does not say what happens then. Not re-read: how a snippet placement is spelled
inside a question (part 05).

## Where the round starts from

Earlier rulings that touch these points, to be re-read when the round is held:

- `placements.md` (#1457, #1476): where macros and signatures are placed.
- `formats.md` (#1546): a prompt's format.
- `names.md`: a macro's `question` member; `prompt: { format, parts, ordered }` on an agent
  node (G-rulings); macros were left as they are in the round on grouping outside nodes (H7).
