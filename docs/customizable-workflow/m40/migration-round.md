# Milestone 40 planning: the migration round

The round on the 31-to-32 migration and the production switch: round A of `audit.md`, which
found that no round had covered the migration as a whole. Nothing here is built.

**State: held on 2026-12-21 on the owner's word; its frontier is empty** (A1 to A19, of which
A1, A2 and A7 to A19 are in force). Each ruling is posted on the issue it belongs to, on the
owner's word: #1610, #1605, #1595, #1601, #1534, #1416, #1465, #1450, #1547 and #1456.

## Read first (2026-12-21)

Part 10 of the 31 design (§§ 1.1, 1.4 to 1.7, 3), `plan-01-scaffold.md` and `audit.md`.

**How the 30-to-31 migration worked, as built in Milestone 39:**

- **One library rewriter,** `WorkflowPackageMigration30To31`, called by a script, by the
  operator's bulk run over account packages, and by the comparison harness (§ 1.1).
- **Where the rewrite cannot decide, it still writes the package, with one notice for each
  hand edit, and publish refuses until each is made** (§ 1.4). A classifier's question was
  such a hand edit (A10-077).
- **The operator migrates and publishes every account package,** making the hand edits; each
  package's choices are kept beside it. Pins move at publish. A package that cannot publish
  keeps its old version and pin until the old version is retired, and its owner is told
  (§ 1.5).
- **An agent reviews each package before the bulk publish,** reading the old source, the new
  source, the notices and the hand edits, and a dry run on dev with fictional inputs. It
  records "close enough", "needs a hand edit" or "ask the owner" (§ 1.5).
- **The comparison is a way to find problems, never a gate** (§ 3, ruled on #1556). A harness
  renders the old and the migrated package on fixed fictional inputs with model outputs
  stubbed from the formats, and compares every prompt and every deliverable. An agent judges
  each difference. The owner is needed when the new version loses, changes or repeats clinical
  text; releases what a check would have blocked; makes a model call nothing uses or sends a
  model patient text the old one did not; or delivers somewhere else.
- **Rollback is pins back** (§ 1.7): the old load path stays until the old versions are
  retired, and a script moves each pin back to the version it had.
- **Every deploy is preceded by a drain,** and the content repositories release before the
  engine (§ 1.6).

**What the scaffold plan gives 32 so far:** a library function
`WorkflowPackageMigration31To32` that only raises `specVersion`, a `--to 32` form of the
script, and "no new HTTP door" (D11). The V32 copy leaves out 31's operator doors
(`MigratePackage`, `RestorePin`, `OutstandingHandEdits`), the weekly summary and the
comparison harness (D1).

## Ruled by the owner (2026-12-21)

- **A1. The 31-to-32 migration follows 31's model:** one rewriter that does every mechanical
  step, writes a notice for each thing it cannot decide, and leaves publish refusing until an
  agent has made each hand edit. Each ruled "the agent doing the migration decides" is such a
  hand edit.
- **A2. The rewriter moves a hand-wired classifier into the macro's `classifier` struct with
  its body unchanged, and leaves the `question` as a hand edit.** This settles the clash
  between round 8 and gates ruling 14.
- **A3. A migrated package is proved by 31's method:** a comparison of each prompt and
  deliverable, a rule for each expected difference, an agent judging the rest, the same four
  cases needing the owner, and a dry run on dev.
- **A4. The operator migrates and publishes every account package after an agent's review of
  each;** pins move at publish; a package that cannot publish keeps its 31 version until 31 is
  retired (#1450).
- **A5. Rollback is pins back,** with 31 still running until it is retired.
- **A6. Slice 6 builds 32's own operator doors** for migrating a package, listing outstanding
  hand edits, restoring pins and publishing in bulk. This replaces the scaffold plan's "no new
  HTTP door".

**The owner then said (2026-12-21): "I'm not too concerned with the outcome of this migration
as no-one is depending on these specific packages."** A1 to A6 were answered before that was
said. The agent asks which of them to make lighter.

**Ruled after that remark (2026-12-21), each as the agent then recommended:**

- **A7. A3 is replaced by a lighter proof, with no comparison harness:** the migrated package
  publishes at 32; its own in-package tests pass; one run on dev with fictional inputs is read
  by an agent. It does not show that a 32 package writes the same document as its 31 version.
- **A8. A4 is narrowed: only the public packages and the fixtures are migrated.** Any other
  account's package stays at 31 until 31 is retired, and its owner is told. One that someone
  cares about can be migrated on request with the same rewriter.
- **A9. A5's script and A6's doors are dropped, except the bulk publish,** which model swaps
  need (P25). The rewriter is run by its script; going back is setting a pin, since 31 keeps
  running.
- **A10. The agent making a hand edit chooses freely and records it in the notice,** without
  asking the owner about each, except where a ruling already says the owner decides (the 63
  clinician sentences).

**In force:** A1, A2, A7 to A10. **Not checked:** how many packages are in production and who
owns them; the owner's statement is the only source.

### The rewriter's steps (ruled 2026-12-21)

- **A11. For each new required member the rewriter writes the value that keeps what 31 did:**

  | Member at 32 | Value |
  |---|---|
  | An input's `entry.default` | `null` |
  | A macro-choice input's default | `false` where its macro's `if` was `=== true`, `true` where it was `!== false` |
  | `source.extract` on an input that is not text | `null` |
  | `onEmpty` on a `computed` or `call` node | `{ "action": "accept", "sentence": false }` |
  | Per-leaf `expect.reproducible` on an agent node with an object format | the node's 31 value on every leaf |
  | `expect.reads` on a node, check or deliverable | `{}` |
  | `if` on a flow node; `alwaysRun` | `null` |
  | A macro's `classifier` | `null`, unless A2 moves a classifier in |
  | The manifest's locale | `en-CA`, since the 30-to-31 migration wrote English month names |

- **A12. Where a 31 package breaks a rule of 32, the rewriter rewrites it when an exact
  equivalent exists, and otherwise leaves a hand edit with a notice.** `!== false` on a
  judgement's answer becomes `=== true` (at 31 the answer is never `null`). A node with no
  derivable gate, and a gate over the size bound, are hand edits.
- **A13. The rewriter migrates in-package test files too,** including the numbered markers in
  stubbed replies, with a hand edit wherever it cannot. A stubbed reply stands for what a model
  wrote, so it holds the numbered marker. Not counted: the tests in the fixtures.
- **A14. An agent rewrites the four concept nodes by hand, as content work in slice 2,**
  reviewed by reading one run on dev, with no match rate set.
- **A15. Each slice adds its own steps to the rewriter as it changes the format,** and
  packages on dev are published again after each slice. The fixtures are raised to "32 so
  far" at every slice.
- **A16. The renames and regroupings are built straight after the scaffold, not last.** Every
  later slice is then written once with the final names, and a pure rename is proved as the
  scaffold is: 31's and 32's results are identical once the names are mapped. The migration's
  other steps and the production switch stay last. This changes `triage.md`'s "renames go
  last so they happen once".
- **A17. The order of plans is: the scaffold, the renames and regroupings, the line-ending
  switch, then the converter and the rest.** The renames come before the line-ending switch,
  which changes every stored hash and so ends the identity proof.
- **A18. Inside the rewriter: first the steps that change which nodes exist** (unwrapping an
  `if` flow node, moving a hand-wired classifier into its macro), **then the formatter's
  derived members, and last the comparison of each `if` with its derived gate.** The exact
  order of the other steps is left to each slice's plan.
- **A19. 32 is turned on in production in 31's order:** the content repositories release, a
  drain, the engine deploy, then the public packages migrated and published.

**The round's frontier is empty (2026-12-21).**

**In force:** A1, A2, A7 to A19. A3 to A6 were replaced or narrowed by A7 to A9.

**Left to the plans:** the plan for the renames (a new plan, second in the order); the name
map that the identity proof uses; the wording of each notice; which in-package tests the
fixtures hold.

**No ruling needed, to fix with the stale notes:** six statements that a migrated package
behaves as at 31, which later rulings broke (`formats.md:53`, `input-kinds.md:74`, `:167`,
`:278`, `producers.md:1309`, `quick-rulings.md:132`).

**Not checked:** the packages in production and who owns them; the size of the renames plan.

**Found after the round** (`audit.md`, facts of 2026-12-21), and put to the owner: A7's "its
own in-package tests pass" means one snapshot of hashes a package, which must be regenerated
at 32 since every prompt changes; the rewriter's input is the package with its hand edits, not
`migrated/`; three public packages do not publish at 31.

**Ruled on those facts (2026-12-21):**

- **A20. A7 stands as: the package publishes at 32, and an agent reads one run on dev.** The
  one stored test of each package is a snapshot of hashes; it is made again at 32 and then
  guards later slices. No tests are written for the packages. A13 means regenerating that
  snapshot.
- **A21. The three packages that do not publish at 31** (`example-macros`,
  `example-macros-warnings`, `example-nested-note`) **are rewritten for 32 by hand, as content
  work,** without first being made to publish at 31. Their open hand edits are what 32
  changes: a macro's instruction and a classifier's question. The owner is asked for the one
  `max` that `example-nested-note` needs, which was ruled as not guessed.
- **The rewriter starts from each package with its hand edits laid over it,** not from
  `migrated/`. This is a fact about the fixtures, written into the scaffold plan's stale list.
