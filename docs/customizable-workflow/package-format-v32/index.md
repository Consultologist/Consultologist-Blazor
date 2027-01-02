# specVersion 32

specVersion 32 is specVersion 31 with the work of Milestone 40: files and the converter,
producers and the nodes that name what answers them, the rule language and classifiers,
gates that publish derives, placements, review and delivery, the record, and the names. It is
built in six slices (#1605 to #1610), one approved plan at a time, by the build this folder's
[`BUILD-RUNBOOK.md`](BUILD-RUNBOOK.md) describes.

**While it is built, 32 is a preview.** It is admitted only where
`WorkflowPackages__PreviewSpecVersions` lists it. No 32 version is published to a public
registry until the production switch.

## Where the design is

| What | Where |
|---|---|
| The 32 design, in ten parts | [`../m40/design-32/`](../m40/design-32/index.md) |
| The owner's rulings behind it, in the order they were made | [`../m40/design-rulings.md`](../m40/design-rulings.md) and the notes it names |
| The six slices and the order of plans | [`../m40/triage.md`](../m40/triage.md) |
| One complete fictional package written at 32 | [`../m40/fictional-package-32/`](../m40/fictional-package-32/README.md) |
| The design 32 starts from | [`../package-format-v31/`](../package-format-v31/index.md) |

A plan is the scope of its area. Where a plan and the design differ, the plan is what its
area builds, and the difference is recorded in the area's pull request.

## The order of plans

1. **The scaffold:** 32 exists, and a 31 package raised to 32 behaves exactly as at 31.
2. **The renames and regroupings,** in two stages, each with its own proof.
3. **The line-ending switch.**
4. **File inputs** (area 03), then the converter (areas 04 and 04b), then the locale, then the rest of the six slices.

The order is the owner's (`../m40/migration-round.md`, A16 and A17). An area is added to the
build when its plan is approved.

## The freeze

31's code is copied to V32 and then frozen. After the scaffold's freeze commit, no file under
`src/Consultologist.PackageFormat/V31/` or `src/Consultologist.Api/V31/` is ever edited,
fixes included; `tests/V31FrozenTests.cs` holds it. All later work happens in V32 and in the
shared code outside those two folders.

- **The freeze commit:** recorded here by the scaffold's last task.
- **Left out of the copy:** the 30-to-31 migration, its three operator doors and the weekly
  summary (the scaffold plan, D1). The full list is recorded here by the scaffold's last task.

## What the scaffold changes from 31, and what it does not

After the scaffold and before any other plan:

| Changes | Unchanged |
|---|---|
| `specVersion` is 32 in the manifest, `resolve.json` and the stamp | the record's storage version, 12 |
| `requires.spec` is 32 | the three hash definitions: 7, 7 and 4 |
| `resolveHash` and `lockHash` differ, since both cover the version | the dialect's id and the built-in formats' ids |
| a record's `packageSpecVersion` is 32 | the evaluator and the Markdown bundle |
| the contract schemas' ids are `spec:32:schema:*` | every sentence but the seven that name the package's own version |

The second column holds for the scaffold only. Later plans change it: the record's storage
version becomes 13 at the first change to the record, and each hash list gains one number with
the line-ending switch (`../m40/design-rulings.md`, R27 and R203).
