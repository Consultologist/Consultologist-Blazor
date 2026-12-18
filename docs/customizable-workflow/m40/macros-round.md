# Milestone 40 planning: a round on macros, not yet held

**State: saved on 2026-12-18 at the owner's request. Nothing here is ruled, read or counted.**
The owner will go through these points in a grilling round, in Milestone 40 or in Milestone 43;
which one is not decided. No issue is opened for it and nothing is posted.

## The owner's points, as written

For Macros:

- I would like to settle how to differentiate between ordered macros or just have the AI place
  it.
- Would like a way to actually set the sentence that is used as the prompt that is placed.
- Have a way to set both the one used for ordered macros and the one where the AI places it.
- Have ability to use `macro.x.content` and have it be conditional based on the condition and
  other `if` statements just like the calling of `macro.x.prompt`
- Maybe a rendered node with `macro.x.content` call makes the `ordered` flag for macros in
  agent nodes obsolete? May be? Or ordered can be used in generated nodes? Thoughts?

## Where the round starts from

Earlier rulings that touch these points, to be re-read when the round is held:

- `placements.md` (#1457, #1476): where macros and signatures are placed.
- `formats.md` (#1546): a prompt's format.
- `names.md`: a macro's `question` member; `prompt: { format, parts, ordered }` on an agent
  node (G-rulings); macros were left as they are in the round on grouping outside nodes (H7).

The agent has given no view on the last point yet; the owner asked for thoughts, and they
belong to the round.
