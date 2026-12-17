# Milestone 40 planning: the placements round

The grilling round of 2026-12-17 on #1457 (the same macro placed more than once) and #1476
(parts and macros may nest), as the owner ruled it. The owner approved building both in the first
batch of quick rulings (`quick-rulings.md`); this round is their design. Nothing here is built.

**On GitHub:** posted on #1457 and #1476 on the owner's word (2026-12-17). Both stay open until
the plan covers them.

## Facts found first

Read in the 31 design (parts 05 and 08), the code and `bounds.json`.

- **What nests at 31.** A prompt places parts, macros and snippets. A part's text may place a
  macro and snippets. A macro's instruction may place snippets. A macro's body places neither
  macros nor parts. A snippet placed in a part's text or a macro's instruction may place no
  `part.*` or `macro.*` (the guard).
- **A cycle check exists:** publish refuses a snippet or macro that reaches itself, with S05-023,
  which names the chain.
- **A depth bound exists:** `FormatBounds.depth`, 15, which caps calls today.
- **The macro row is keyed by macro,** `<row key>/macro:<macro id>`, one row for each macro and
  node instance.
- **Renderer uses are already numbered** across everything the node's text could place, "placed
  or not, so the ids of one row may have gaps".
- **A macro's `if` is evaluated once for each node instance,** in the scope where it is placed.
- **A part is placed exactly once at 31** because its text has one entry in the record: the `if`
  is decided once, but the text can render differently at each place (inside a template loop it
  can read the item), and there is nowhere to put a second rendering.

## What may nest (#1476)

| Placed in | May place at 32 | Still refused |
|---|---|---|
| a part's text | another part of the same node (new), a macro, a snippet | itself, directly or through a chain |
| a macro's instruction | another macro (new), a snippet | a part, since a macro belongs to no node |
| a macro's body | a snippet | a macro or a part: the model never sees a body, so it cannot place a marker in one |
| a snippet | whatever its host may place (the guard goes) | what its host may not |

- **A cycle is refused at publish** with the existing sentence that names the chain.
- **Nesting is capped at `FormatBounds.depth`,** 15.
- **A nested part or macro is offered only when every `if` above it holds.** Its row's
  `decisions` lists the whole chain.

## Placed more than once (#1457)

- **A macro may be placed any number of times in one template, and so may a part** (the owner,
  after the agent explained 31's reason for "exactly once"; numbered placements remove it).
- **A declared part that is never placed is still refused.**
- **Its `if` is decided once for the node instance** and shared by all its placements, for a
  macro and for a part.
- **Each placement is rendered on its own** and has its own entry in the record.

### Numbers

- **Each placement has a fixed number in template order,** counted across everything the node's
  text could place, whether or not it is placed in a given run.
- **A placement that is not placed still has a row saying so** (the owner). The rows have no
  gaps; only the prompt does.
- **Every marker is numbered, a macro placed once included** (the owner, for consistency):
  `macro.<id>.<n>.content`. A number cannot be an id, so it never clashes with a folder name.
- **The source files hold no placement numbers.** An instruction keeps
  `{{~ macro.<id>.content }}` and a prompt `{{~ macro.<id> }}`; the engine numbers each placement
  when it renders. A written number cannot be correct for a placement reached through a shared
  snippet (one file, placed by several nodes) or a repeated part (one line of source, two
  placements). The owner first asked for numbers in the files with a formatter to renumber them,
  and accepted this after that problem was set out.
- **The numbers are visible where they are always true:** `resolve.json` lists every placement of
  every node with its number and its source chain, and the Editor (Milestone 41) shows each
  placement's number read-only.

### The record

- **One row for each placement of a macro,** with the id `<row key>/macro:<macro id>:<n>` on
  every macro row (the owner chose the longer id over a `placement` member).
- **Existing records need not stay valid:** they are development records and will be deleted
  (the owner).

**Consequence:** every migrated package's prompts change, since each instruction now shows the
model a numbered marker. At 32 the line-ending switch (#1465) changes those hashes anyway.
**Measured:** the plain marker was placed correctly 12 times of 12 (`quick-rulings.md`). A
numbered marker has not been measured.

## A condition for one placement

- **It is written by placing the macro inside a part,** with no new syntax (the owner asked
  about a condition on each placement). The macro's own `if` says whether the macro applies at
  all; the part's `if` says whether this placement applies. Both are recorded as named decisions.
- 31 already offers a macro placed in a part only when both hold. Nesting and repeated parts
  remove the limits on it. The cost is a part whose whole text is one placement.

## Where it is built

One plan of its own, the first in slice 5 (#1609). Its only reach outside templates is the
record, which slice 5 changes anyway, so the record's storage version is decided once.

## For the gates round

#1534 generates a classifier from a macro's `condition`. A macro placed twice still has one
condition and one classifier, since its `if` is decided once for the node instance.

## Left to the plan

- How a part's placements appear in the record (`units` entries with their numbers).
- The reply check's sentences for a missing or repeated numbered marker, and `ordered` over
  numbered placements.
- The shape of `resolve.json`'s placement list.
- A measurement of the numbered marker on fictional text.
