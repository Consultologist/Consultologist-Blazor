# Milestone 40 planning: the macros round

**State: the round was held on 2026-12-21 on the owner's word and its frontier is empty**
(M1 to M20). It is built in Milestone 40, in slice 5's placements plan (M18). No issue is
opened for it. It is posted on #1457, #1476, #1534, #1595 and #1609 on the owner's word.

## Read and counted for the round (2026-12-21)

Part 05 of the 31 design (§§ 2.5, 3.1, 6, 7.2, 8), `placements.md`, `gates.md` and the 25
fixture packages. The live packages were not read.

- **A macro file has `label`, `description`, `if`, `format` and `instruction`,** and its body
  is the content. `instruction` is required, written by the author, and holds the macro's own
  marker exactly once. At 32 it also has a `question` (#1534), from which publish generates a
  classifier in each node that places it.
- **Three things are placed three ways:** a snippet as `{{ snippet.<id>.content }}` (a bare
  `snippet.<id>` is refused); a part as `{{ part.<id> }}`; a macro's instruction as
  `{{ macro.<id> }}`. `macro.<id>.content` is only the marker. Nothing is called
  `macro.<id>.prompt`.
- **Who may read `macro.*`** (§ 3.1): a prompt and a part's text, and at 32 a macro's
  instruction. A `rendered` node and a deliverable may not.
- **Fixed text the engine places under a condition is a snippet with its own header `if`**
  (§ 6.1), decided at each placement and recorded. A body `if` cannot test a data value
  (§ 2.5; kept at 32, `gates.md` ruling 18).
- **`ordered: true` only checks the reply** (§ 8.5, § 8.6); a reply out of order gets V-7 and
  goes to `onInvalid`. Left to slice 5's plan by the placements round: `ordered` over numbered
  placements.
- **Counted** (on the migration's raw output; with hand edits applied the numbers are 39
  macro files, 12 without a marker, 22 with the repeated wording and 120 agent nodes:
  `audit.md`, facts of 2026-12-21)**:** 42 macro files in 6 packages, 24 with an `if`; 27 instructions hold a marker
  and 15 do not (not looked into); 25 repeat the same wording on how to write the marker
  ("write … verbatim … do not write that content yourself — it is filled in afterward"); 20
  distinct instructions. 112 agent nodes, none with `ordered: true`; 14 place a macro in their
  own text, 5 of them more than one. 27 single snippets, none with an `if`.
- **Measured earlier:** a plain marker was placed correctly 12 times of 12
  (`quick-rulings.md`). A numbered marker, an order sentence and a stated condition have not
  been measured.

## Ruled by the owner (2026-12-21)

- **M1. An ordered node tells the model.** When a node is ordered, the engine adds a sentence
  to the prompt saying the markers must come in the order shown. At 31 the model is only
  checked, never told.
- **M2. A macro's instruction is placed as `{{ macro.<id>.instruction }}`,** and a bare
  `{{ macro.<id> }}` is refused, as a bare `snippet.<id>` is. The owner had called it
  `macro.x.prompt`; the member's name is used, since `prompt` is the node's struct.
- **M3. Text the engine places stays a snippet with its own `if`.** `macro.<id>.content`
  remains a marker only, and a `rendered` node and a deliverable still read no `macro.*`. One
  text for both uses is a snippet the macro's body places; one judgement for both is a
  classifier node read by both `if`s. This answers the owner's point on a conditional
  `macro.x.content`.

- **M4. The sentence on how to write a marker is added once per prompt,** not written in each
  macro's `instruction`. 25 of 42 fixture macro files repeat the same wording today.
- **M5. The owner's point on setting the sentence is answered in two layers:** where a macro
  goes is the author's, in the macro's required `instruction`, with no default; how markers
  are written and their order is said once in the node's prompt.
- **M6. The `instruction` is where the author says what the text is and where it goes.** The
  model never sees a macro's body. Nothing states that a condition was met: only macros that
  apply reach the prompt.
- **M7. The sentences on how to write markers and on their order belong to the node** (the
  owner, over the agent's recommendation that they be fixed engine text). Their shape on the
  node is asked.

- **M8. The member stays `instruction`,** placed as `{{ macro.<id>.instruction }}`. The owner
  had thought it was `prompt`; `prompt` is what a node sends, and an instruction is a piece a
  macro adds to it.
- **M9. A part is placed by naming its member,** `{{ part.<id>.text }}`, and a bare
  `{{ part.<id> }}` is refused. Snippets, macros and parts then follow one rule.
- **M10. On the node: `"markers": { "ordered": true | false, "sentence": true | "…" }` inside
  `prompt`,** required on every agent node. `ordered` moves into it from beside `format` and
  `parts`. `sentence` is `true` for the engine's words (how to write a marker, and the order
  sentence when `ordered` is `true`) or a string for the author's, which replaces both. It is
  never `false`. The owner confirmed the reading of M7: the sentences are set on the node,
  where the author sees and can reword them. Stated risk: publish cannot check that an
  author's words match what the engine checks.
- **M11. The engine places the sentence at the end of the node's prompt,** whoever wrote it.
  The author does not place it.

- **M12. The publish report lists every node whose `markers.sentence` is the author's own,**
  so a reviewer can read each one against what the engine checks (the agent's proposal; the
  owner: "Add that to the plan").
- **M13. The sentence is left out of the prompt in a run where no marker is offered.**
- **M14. "In order" means the order in which the offered placements appear in the prompt,** a
  macro placed twice counting as two. It is 31's rule applied to each numbered placement, and
  settles what `placements.md` left to the plan.
- **M15. A macro's question may place `item`,** and publish refuses any placement of that
  macro outside a loop over a snippet folder. It is round 8's rule for a classifier, checked
  at each place the macro is used.
- **M16. The agent doing the migration removes the 30-to-31 migration's wording on how to
  write a marker from each instruction where it finds it,** keeps the rest, and reports each
  file. Wording an author changed is left and reported. 25 fixture files carry it.
- **M17. The migration writes `"markers": { "ordered": <the node's value today>,
  "sentence": true }` on every agent node.** No fixture node is ordered.
- **M18. It is built in Milestone 40, in slice 5's placements plan,** which already changes
  every prompt that places a macro. Not estimated: the size of the added work.

**Left to that plan:** the engine's two sentences, word for word; a measurement on fictional
text of the numbered marker with the new sentences; how `resolve.json` and the record show the
sentence; the refusal sentences for a bare `macro.<id>` and a bare `part.<id>`.

- **M19. An author's `sentence` may hold plain text and placements of snippets that are
  themselves plain text only** (the owner, over the agent's recommendation of plain text
  alone), so that one shared wording for markers can be written once and used by many nodes.
  Nothing else may be placed in it.

- **M20. A snippet placed in the sentence needs all three:** no `{{ … }}` in its body, an
  `if` of `null`, and the format `plaintext`. The whole sentence is then known at publish, and
  the publish report prints it in full, exactly as every run sends it.

**The round's frontier is empty (2026-12-21).** It is posted on #1457, #1476, #1534, #1595 and
#1609 on the owner's word.

**Following from M2 and M9, stated to the owner and not asked as a question:** the migration
rewrites each bare `{{ macro.<id> }}` and `{{ part.<id> }}` to the named form. The fixtures
have 12 part placements.

**Not checked or measured:** any sentence on a model. **Found since** (`audit.md`, facts of
2026-12-21): the fixtures include the thirteen public packages; the macros with no marker
were placed by the engine at 30, and their instruction is a hand edit never made in two
packages.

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

**Found unsettled then, and settled by M15 above:** whether a macro's question may place
`item`. A macro belongs to no node and can be placed both inside a loop and outside one;
ruling 13 does not say what happens then. Not re-read: how a snippet placement is spelled
inside a question (part 05).

## Where the round starts from

Earlier rulings that touch these points, to be re-read when the round is held:

- `placements.md` (#1457, #1476): where macros and signatures are placed.
- `formats.md` (#1546): a prompt's format.
- `names.md`: a macro's `question` member; `prompt: { format, parts, ordered }` on an agent
  node (G-rulings); macros were left as they are in the round on grouping outside nodes (H7).
  (H7 no longer holds for macros: see its note in `names.md`.)
