# Milestone 40 planning

Planning for [Milestone 40: inputs to delivery, typed and verifiable](https://github.com/Consultologist/Consultologist-Blazor/milestone/40),
done **while Milestone 39 is being built**, and reconciled with what M39 actually built once it is in
`main`. This file is the handover for the agent doing the planning: read it, then `AGENTS.md`, before
anything else.

**Status (2026-12-25): every grilling round is held and every decision an audit of these notes
found open is ruled. Nothing is built.** One plan is written, the scaffold
([`plan-01-scaffold.md`](plan-01-scaffold.md)), revised on 2026-12-25 for the rulings since and
for factoryctl 0.3.0; the build's runbook and a short index are written beside it, in
[`../package-format-v32/`](../package-format-v32/index.md), and a proposal for the build's
config is [`factoryctl-m40.toml`](factoryctl-m40.toml). A first draft of the
32 design as one set of documents is in [`design-32/`](design-32/index.md); it is not reviewed,
and its part 10 lists what is still open. The rulings behind it sit in the files listed under
"The notes" below, in the order they were made, and a later ruling overrides an earlier one. The status of 2026-12-01
that stood here ("the inputs group is decided; no plan is written yet") is replaced by this. Branch `m40-planning`, from `main` at
`3b0e707a`, in its own clone (`~/Projects/Consultologist/app/M40`). Where the planning stands at the
end of each session, and what the next one does first: [`SESSION-LOG.md`](SESSION-LOG.md).

## The notes

Read [`SESSION-LOG.md`](SESSION-LOG.md) (newest session first) for where things stand, and
[`triage.md`](triage.md) for the slices and the order of plans. The rulings, oldest first:

| File | Holds |
|---|---|
| [`input-kinds.md`](input-kinds.md), [`layout-model.md`](layout-model.md) | The inputs group: file values, extraction, the converter, transcripts |
| [`producers.md`](producers.md) | Rounds 1 to 11: producers, `detect` and `retrieve`, the rule language, classifiers, `using`, models |
| [`reconciliation.md`](reconciliation.md) | What Milestone 39 built, against these notes |
| [`triage.md`](triage.md), [`quick-rulings.md`](quick-rulings.md) | The six slices; eighteen one-line rulings |
| [`formats.md`](formats.md), [`placements.md`](placements.md), [`gates.md`](gates.md), [`patient-data.md`](patient-data.md), [`review-delivery.md`](review-delivery.md) | One round each |
| [`names.md`](names.md) | Names (1 to 29), grouping on nodes (G1 to G28), grouping outside nodes (H1 to H35) |
| [`macros-round.md`](macros-round.md) | M1 to M20 |
| [`audit.md`](audit.md) | The audit of 2026-12-21: what was found open |
| [`package-questions.md`](package-questions.md) | P1 to P45, answering the audit's questions on the package |
| [`migration-round.md`](migration-round.md) | A1 to A21: the migration and the production switch |
| [`design-rulings.md`](design-rulings.md) | R1 to R1061: the rulings on the design's entries that could not wait, on the two checks that followed, on the 20 open decisions that were the owner's to rule, and on the proposals the agent doubted; it also records the 45 proposals accepted as a batch, and the rulings on the intake mailbox, the SNOMED server and search terms in logs |
| [`open-decisions-proposals.md`](open-decisions-proposals.md) | Proposed answers to 57 of the design's 95 open decisions, with the sorting of all 95. Proposals only, none ruled |
| [`clinician-sentences.md`](clinician-sentences.md) | The agent's drafts of the 63 clinician sentences for 32, and 49 rows of new ones. Drafts only, none ruled |
| [`register-sort.md`](register-sort.md) | The register's 62 plan items and 54 checks, sorted on 2026-12-24 into what is answered, what can be ruled or checked now, and what waits. A sort only; it rules nothing |
| [`model-trials.md`](model-trials.md) | The two model trials of 2026-12-25: the numbered marker with the marker sentences, and 32's `judgement` as a classifier that quotes. What was sent, the counts, and three faults found |
| [`milestone-size.md`](milestone-size.md) | Milestone 39 as built, measured; Milestone 40 as designed, counted; a proposed list of 21 plans; what has no user |
| [`plan-02-renames.md`](plan-02-renames.md) | The plan for area 01, the renames and regroupings in two stages; written and checked, not approved |
| [`detector-recordings/`](detector-recordings/README.md) | Seven fictional texts and the detector's recorded answer for each, names and ids invented, made under R505 and R523 for the detector plan's first task; with the job's measured time and the time limit ruled from it (R887) |
| [`converter-recordings/`](converter-recordings/README.md) | Sixteen fictional files and the service's recorded answer for each, made under R380 for the converter plan's first task, with what the answers showed |
| [`csv-measurement.md`](csv-measurement.md) | Three CSV libraries on invented text: what each does with malformed files, unequal rows, a byte-order mark and a `sep=` line |
| [`exif-measurement.md`](exif-measurement.md) | Four ways to remove an image's EXIF data, on two invented images: what each leaves, whether pixels change, whether the picture is turned upright |
| [`lineending-libraries-measurement.md`](lineending-libraries-measurement.md) | Markdig, Scriban and Mermaid given the same text with `\n` and with `\r\n`: the same result from each |
| [`plan-17-quoted-and-evidence.md`](plan-17-quoted-and-evidence.md) | The plan for area 09: the producer `quoted`, the evidence list and its check, `expect.reads`, a second version of the `judgement` agent; written and checked, not approved |
| [`plan-18-concept-fields.md`](plan-18-concept-fields.md) | The plan for area 10's first pull request: step 25, the concept fields renamed, the #1523 exemption removed, `terms_subset` 2.0.0; written 2026-12-26, checked by an independent reader and revised, not approved |
| [`plan-19-concept-nodes-replaced.md`](plan-19-concept-nodes-replaced.md) | The plan for area 10's second pull request: the 22 concept nodes replaced by hand-written nodes, the lookup by ids, `text_writer`'s new version; written 2026-12-26, checked twice by independent readers and revised each time, not approved |
| [`plan-20-list-operations.md`](plan-20-list-operations.md) | The plan for area 11's first pull request: the list operations (`filter`, `map`, `some`, `all`, `none`, `reduce`, `merge`, `missing_some`, `first`, `last`), `onEmpty` on a `computed` and a `call` node, one time limit for `matches`; written 2026-12-26, checked by an independent reader and revised, not approved. Built before area 10 (R551) |
| [`plan-21-formatter.md`](plan-21-formatter.md) | The plan for area 11's second pull request: the formatter, its script, the stored form, the refusal of an unformatted file; written 2026-12-26, checked and revised, not approved |
| [`plan-22-leaves.md`](plan-22-leaves.md) | The plan for area 12's first pull request: `expect.reproducible` for each leaf on every node kind, `leaves` in `resolve.json` and on a node's row, step 40; written 2026-12-26, checked by an independent reader and revised, not approved |
| [`plan-23-classifiers-and-null.md`](plan-23-classifiers-and-null.md) | The plan for area 12's second pull request: a classifier's `question`, the third version of the `judgement` agent with a `null` answer, the four forms in rules and templates; written 2026-12-26, checked and revised, not approved |
| [`plan-24-flow-node-if.md`](plan-24-flow-node-if.md) | The plan for area 13's first pull request: every flow node's own `if`, and the unwrap of a one-child `if` wrapper (steps 38, 54, 55); written 2026-12-26, checked by an independent reader and revised, not approved |
| [`plan-25-derived-gates.md`](plan-25-derived-gates.md) | The plan for area 13's second pull request: the gate publish derives, its rule table in full with a worked derivation on one fixture, `alwaysRun`, why a node was skipped (steps 38, 56, 58, 58a, 59); written 2026-12-26, checked and revised, not approved |
| [`plan-26-generated-classifier.md`](plan-26-generated-classifier.md) | The plan for area 13's third pull request: a macro's `classifier` struct and the classifier publish generates (steps 50 to 53a); written 2026-12-26, checked and revised, not approved |
| [`plan-27-placement-forms.md`](plan-27-placement-forms.md) | The plan for area 14's first pull request: named placement forms, `prompt.format`, the template dialect's version 2.0.0 (steps 44, 48); written 2026-12-26, checked by an independent reader and revised, not approved |
| [`plan-28-numbered-placements.md`](plan-28-numbered-placements.md) | The plan for area 14's second pull request: a part or macro placed more than once, nesting, the numbered marker and its reply check, one record row and one diagram box for each placement, two one-line Web changes; written 2026-12-26, checked and revised, not approved |
| [`plan-29-marker-sentences.md`](plan-29-marker-sentences.md) | The plan for area 14's third pull request: `prompt.markers`, the engine's two sentences and an author's own, the old wording taken out of each instruction (steps 45, 49); written 2026-12-26, checked and revised, not approved |
| [`plan-30-record-names.md`](plan-30-record-names.md) | The plan for area 15's first pull request: the record's names and values held back until slice 5, and the Web's reader for both sets of names; written 2026-12-26, checked by an independent reader and revised, not approved |
| [`plan-31-kept-values.md`](plan-31-kept-values.md) | The plan for area 15's second pull request: the author's patient-data mark, an input's `leaves`, `equalsDefault` and `whole`, and hashes taken out of 32's telemetry; written 2026-12-26, checked and revised, not approved |
| [`plan-32-rerun-comparison.md`](plan-32-rerun-comparison.md) | The plan for area 15's third pull request: the rerun comparison, an outcome on each row, the verdict stamped at the seal; written 2026-12-26, checked and revised, not approved |
| [`plan-33-events-log-and-copy.md`](plan-33-events-log-and-copy.md) | The plan for area 16's first pull request: the log `events` and its chain, the recorded copy, the record as a zip, the log on account closure, and a job id test on every job route; written 2026-12-26, checked by an independent reader and revised, not approved |
| [`plan-34-release.md`](plan-34-release.md) | The plan for area 16's second pull request: the release of a blocked deliverable, its reason, the send after the seal; written 2026-12-26, checked and revised, not approved |
| [`plan-35-release-and-log-screens.md`](plan-35-release-and-log-screens.md) | The plan for area 16's third pull request: the Web's smallest screens for release, copy, the log and the zip; written 2026-12-26, checked and revised, not approved |
| [`plan-36-publish-rules-and-empty.md`](plan-36-publish-rules-and-empty.md) | The plan for area 17's first pull request: the publish rules on a check built with `object` and on a folder with both `email` and `pdf`, an object-format deliverable that can be empty, a deliverable's `empty` on its row; written 2026-12-27, checked by an independent reader and revised, not approved |
| [`plan-37-delivery-row-and-messages.md`](plan-37-delivery-row-and-messages.md) | The plan for area 17's second pull request: hashes on a delivery, what a message names, a failed job's message, Sent Items off, the PDF footer; written 2026-12-27, checked and revised, not approved |
| [`plan-38-grid-tables.md`](plan-38-grid-tables.md) | The plan for area 17's third pull request: grid tables in a 32 job's documents, with a guard so no line is dropped or repeated; written 2026-12-27, checked and revised, not approved |
| [`plan-39-last-steps-and-proof.md`](plan-39-last-steps-and-proof.md) | The plan for area 18's first pull request: step 62 on the three example packages, and the proof that all 25 fixtures publish at 32; written 2026-12-27, checked and revised, not approved |
| [`plan-40-republish-door.md`](plan-40-republish-door.md) | The plan for area 18's second pull request: the operator's bulk publish door, its listing route, script and record; written 2026-12-27, checked and revised, not approved |
| [`plan-41-sentence-list.md`](plan-41-sentence-list.md) | The plan for area 18's third pull request: one list of every drafted sentence, for the owner's sitting; written 2026-12-27, checked and revised, not approved |
| [`plan-42-picker-check-and-notes.md`](plan-42-picker-check-and-notes.md) | The plan for area 19's first pull request: the previous-run picker for a hand-released deliverable, the browser's record check on the job's own library, the notes that said 31, and `no-store` on a job's answers; written 2026-12-27, checked and revised, not approved |
| [`plan-43-web-corpus-and-proof.md`](plan-43-web-corpus-and-proof.md) | The plan for area 19's second pull request: a corpus of the 25 fixtures at 32 and the proof that Create and History draw each; written 2026-12-27, checked and revised, not approved |
| [`plan-44-public-pins-and-packages.md`](plan-44-public-pins-and-packages.md) | The plan for area 20's first pull request: the operator routes that list and move pins on public packages, their script and record, and the script that makes the public packages' 32 source; written 2026-12-27, checked and revised, not approved |
| [`plan-45-wordings-and-profile-preview.md`](plan-45-wordings-and-profile-preview.md) | The plan for area 20's second pull request: the Profile card's preview at the engine's version, and the ruled wordings applied; written 2026-12-27, checked and revised, not approved |
| [`plan-46-lists-contracts-and-release.md`](plan-46-lists-contracts-and-release.md) | The plan for area 20's third pull request: 32 in the compiled-in lists, the contracts, the release document and **the owner's runbook for the switch** (36 steps since the fourth read); never merged by the build; written 2026-12-27, checked and revised, not approved |
| [`plan-47-refusal-below-32.md`](plan-47-refusal-below-32.md) | The plan for area 20's fourth pull request: the setting that refuses a job below 32 on every door, for R250's last step; written 2026-12-27, checked and revised, not approved |
| [`message-judgement-version-2.md`](message-judgement-version-2.md) | A message for the owner to forward to the other agent: deploying a second version of the `judgement` agent, after area 09's plan is approved. Not sent |
| [`message-judgement-version-3.md`](message-judgement-version-3.md) | A message for the owner to forward to the other agent: the number a third version of the `judgement` agent would get, and whether strict mode accepts an `answer` that may be `null`; not sent |
| [`other-agent-replies-2026-12-28.md`](other-agent-replies-2026-12-28.md) | The other agent's replies to four of the messages below, forwarded by the owner on 2026-12-28: the stored pins and the default, no job in flight, thirteen agents with the tool, no arithmetic in any stored rule, the third package is an account's own, one deployed version of `judgement` |
| [`lookup-replies/reply-members.md`](lookup-replies/reply-members.md) | The member names and types of the two SNOMED replies, and the words of a description, confirmed by the other agent on 2026-12-28, with the request body, the server's behaviours, measured sizes and the engine's rules on the words (R981, R982). Beside it, the hand-written replies with invented ids and terms (R504) that `plan-15-retrieve.md` copies |
| [`message-synonym-words.md`](message-synonym-words.md) | A message for the owner to forward to the other agent: the literal words a description's `type` takes (R980); written 2026-12-28, not sent |
| [`agent-definitions/test-json@49.yaml`](agent-definitions/test-json@49.yaml) | The deployed definition of the `text_writer` agent's version 49, byte for byte, from the other agent on 2026-12-28; SHA-256 `6e0b2448…0fdf73`, checked. `plan-19-concept-nodes-replaced.md` copies it |
| [`message-text-writer-version.md`](message-text-writer-version.md) | A message for the owner to forward to the other agent: deploying a new version of the `text_writer` agent with no tool, and reporting its number, which plan 19 needs before approval (R580); written, forwarded and done 2026-12-28: version 49 |
| [`detector-lists.md`](detector-lists.md) | The detector's lists for `health_findings`: the 36 categories and the four assertions (closed), and the 38 relation kinds and 17 roles known (open, for information), from Microsoft's reference and the recordings (R1018, R1027); written 2027-01-02 |
| [`message-secrets-and-environments.md`](message-secrets-and-environments.md) | A message for the owner to forward to the other agent: the rulings on `doctor m40`'s secrets, environments and interaction limits, with what it is asked to check before the owner changes the workflows and settings (R1004 to R1007), and a follow-up on the rulesets and the Blazor settings (R1008 to R1010); written 2027-01-02 |
| [`message-switch-questions.md`](message-switch-questions.md) | A message for the owner to forward to the other agent: three read-only questions the switch's runbook waits on (what the agents repository's merge publishes for `agents/v32/`, who can write to the public `agent-definitions` registry, whether one version of an agent can be deleted; R1011, R1024, R1039); written 2027-01-02, not yet forwarded |
| [`message-web-deploy.md`](message-web-deploy.md) | A message for the owner to forward to the other agent: four read-only questions on the workflows, what starts the Web's production deploy and whether the release drains by itself, for plan 46's steps 4, 11, 13 and 14 (R984); written, forwarded and answered 2026-12-28 (R987 to R992) |
| [`message-third-package-storage.md`](message-third-package-storage.md) | A message for the owner to forward to the other agent: which registry holds the third package in use, whose name does not start with `acct-` (R774); written 2026-12-27, not sent |
| [`message-switch-facts.md`](message-switch-facts.md) | A message for the owner to forward to the other agent: the stored pins, the default, 31 jobs still scheduled, and the two agents with the tool, as the switch to 32 needs them; written 2026-12-27, not sent |
| [`message-terminology-reply-shape.md`](message-terminology-reply-shape.md) | A message for the owner to forward to the other agent: the terminology server's reply shape, by member names only, and R125's gate. Not sent |
| [`plan-16-detect.md`](plan-16-detect.md) | The plan for area 08's second pull request: the `detect` node, the detector's catalogue entry, offsets, the sentence rule; written and checked, not approved |
| [`plan-15-retrieve.md`](plan-15-retrieve.md) | The plan for area 08's first pull request: everything the two new node kinds share, and `retrieve`; written and checked, not approved |
| [`plan-14-formats-always-named.md`](plan-14-formats-always-named.md) | The plan for area 07's second pull request: steps 35, 35a and 35b, a format is always named; written and checked, not approved |
| [`plan-13-catalogues-and-using.md`](plan-13-catalogues-and-using.md) | The plan for area 07's first pull request: the catalogues, `using`, model pinning, the end of `bindings`, and step 36, the one `markdown` format; written and checked twice, not approved |
| [`plan-12-images.md`](plan-12-images.md) | The plan for image inputs: intake with Magick.NET, the pixel limit, two hashes, OCR text; third of three, written and checked, not approved |
| [`plan-11-spreadsheets.md`](plan-11-spreadsheets.md) | The plan for the spreadsheet door: CSV and XLSX as rows; second of three, written and checked, not approved |
| [`plan-10-transcripts.md`](plan-10-transcripts.md) | The plan for transcripts: subtitle files, audio, `transcript_text`, step 34; first of three, written and checked, not approved |
| [`plan-09-locale.md`](plan-09-locale.md) | The plan for area 06, the locale: a manifest member, a run fact, an account setting, dates formatted from pinned data files; written and checked, not approved |
| [`plan-08-entry-and-doors.md`](plan-08-entry-and-doors.md) | The plan for area 05's second pull request: `entry.default`, Create showing a default, the email door and the forms origin at 32; written and checked, not approved |
| [`plan-07-extraction-rows.md`](plan-07-extraction-rows.md) | The plan for area 05's first pull request: the extraction rows, the start of storage 13, a rerun with a file; written and checked, not approved |
| [`plan-06-converter-service.md`](plan-06-converter-service.md) | The plan for area 04's second pull request: the recordings, the Content Understanding client, the text layer, the service route; written and checked, not approved |
| [`plan-05-converter-word.md`](plan-05-converter-word.md) | The plan for area 04's first pull request: the block model, the Markdown writer and the Word route; written and checked, not approved |
| [`plan-04-file-inputs.md`](plan-04-file-inputs.md) | The plan for area 03: file inputs, `mediaTypes` and the narrowing of a named format; written and checked, not approved. The converter is area 04 |
| [`plan-03-line-endings.md`](plan-03-line-endings.md) | The plan for area 02, the line-ending switch (`\r\n` as the one stored form); written and checked, not approved |
| [`textlayer-measurement.md`](textlayer-measurement.md) | N13 measured: a PDF's text layer matched by position to the service's structure, on eight fictional PDFs |
| [`docx-measurement.md`](docx-measurement.md) | What the document service returns for each element of a fictional Word file, as a comparison for E18 |
| [`fictional-package-32/`](fictional-package-32/README.md) | **One complete fictional package written at 32** (2026-12-25, R146 and R214), by a reader that had only the design, and [`FINDINGS.md`](fictional-package-32/FINDINGS.md): 18 places where the design did not say what to write (3 that block, 9 with two readings, 6 small). A test of the design; nothing in it is ruled |
| [`design-review.md`](design-review.md), [`design-review/`](design-review/) | An independent read of the design by five reviewers, 2026-12-22: 70 distinct findings, sorted, and the five full reports. Findings only; the design is not changed for them |
| [`design-32/`](design-32/index.md) | **The 32 design as one set of documents,** written from all of the above on 2026-12-21: a first draft, not reviewed. Its part 10 lists 243 open entries |

**Milestone numbers:** where these notes say "Milestone 42", read GitHub for the current
milestone. The owner later split it into 42, 43 and 44 (`triage.md` has the list of
2026-12-21).

## Scope

**The lists below are those of 2026-11-30 and are kept as history.** `triage.md` is the current
sorting: many issues named here were moved to Milestones 41 to 44 or closed (#1444, #1445,
#1402 to #1405, #1391, #1399, #1417, #1420, #1422, #1454, #1450, #1477 with #1458 and #1459).

The milestone's description on GitHub is the source of truth; re-read it and its open issues at the
start of **every** session, since issues are added to it while M39 is built. On 2026-11-30 it held 76
open issues and 3 closed, in these groups (from the description, with the issues added since):

- **The chain from inputs to delivery:** inputs (#1442 and its sub-issues #1430–#1432 and
  #1434–#1437; #1452, #1456, #1538), extraction (#1438), production (#1439 and its sub-issues #1438, #1440, #1441; #1415, #1416),
  tool calls (#1445),
  formats (#1402–#1405, #1545, #1546), review (#1446), delivery (#1443), confidence (#1444), patient data (#1448).
- **Revisits of M39 decisions:** #1426, #1428, #1453, and the many "Revisit …" / "Review …"
  issues filed during M39's design and build (#1455–#1487, #1493, #1522–#1527, #1533, #1534, #1536, #1540, #1542, #1550, #1552, #1553, #1554).
- **Publish works out each node's gate:** #1547 (decided by the owner on 2026-11-30; a new spec
  version).
- **Standard components:** #1477, with #1458 and #1459 as a measuring spike.
- **Retiring old spec versions:** #1450 (placeholder).
- **Other follow-ups:** #1391, #1399, #1417, #1420, #1422, #1454, #1537.
- **Closed as decided:** #1429 (no HTML text format), #1451 (one Markdown), #1427 (`channel` keeps
  its name). **Moved out:** #1433 (FHIR, HL7 v2, CDA), to Milestone 42.

The milestone's own sentence: it **starts after the Milestone 39 format has been tested.** Planning
now is fine; building is not.

## Rules for this branch

1. **New files only, in this folder** (`docs/customizable-workflow/m40/`). Later exceptions by
   the owner: this folder's own files may be edited; the agent may write `BUILD-RUNBOOK.md` and
   a short `index.md` in `docs/customizable-workflow/package-format-v32/` on this branch
   (`SESSION-LOG.md`, session 15). Leave the v31 design
   (`docs/customizable-workflow/package-format-v31/`) and every other existing file as it is: the M39
   build sessions read the v31 design, and a change on `main` reaches them.
2. **Never touch M39's protected paths:** `scripts/m39-build/`, the runbook
   (`package-format-v31/BUILD-RUNBOOK.md`), `.github/`. A change to them on `main` makes the build
   driver's tamper check stop the build.
3. **No code.** Planning only, until the owner says M40's building starts.
4. **The other agent.** Another Claude Code session (in `~/Projects/Consultologist/app/Consultologist-Blazor`)
   watches the M39 build and posts the owner's rulings on M39's area issues. When a ruling moves
   something to M40 it files an M40 issue saying "found during the M39 build". **This agent owns M40's
   planning; it does not post on M39's issues (#1496–#1510) or their PRs.**
5. **The branch's life (decided by the owner, 2026-11-21):** `m40-planning` lives on GitHub and
   collects the planning until M39 is done. No planning PR merges into `main` before then. After
   `m39-build` merges into `main`, a **reconciliation pass** runs on this branch (below). Then the
   branch merges into `main`: by a merge, or after a rebase or fast-forward, as the owner chooses
   then. The two branches change different files, so bringing `main` in should not conflict; if a
   conflict does appear, it means a rule above was broken, so stop and tell the owner.

## Reading what M39 is building

M39 builds into the integration branch **`m39-build`**, one area at a time; it is merged into `main`
only at the end. Read it without checking it out:

```bash
git fetch origin m39-build
git show origin/m39-build:<path>                    # one file as built
git diff --stat main origin/m39-build               # everything built so far
git log --oneline main..origin/m39-build            # the merges, one per area
```

| What | Where |
|---|---|
| the v31 design (what M39 implements) | `docs/customizable-workflow/package-format-v31/` (start with its `README.md`) |
| the build's parent issue, and the area issues 00–13 | #1496; #1497 (area 00) … #1510 (area 13) |
| the end-of-build fix areas 14–17 | #1543, #1549, #1556, #1560 |
| each area's plan | `package-format-v31/plans/` on `m39-build` (or the area branch `m39-area-NN`) |
| what each area decided on its own | the area PR's **"Decisions made during build"** section |
| the owner's rulings | comments on the area issues (#1502–#1510 so far) |

Areas 00–06 were built by 2026-11-21 (PRs #1511, #1512, #1513, #1520, #1521, #1525, #1526); area 07 was
in progress. **Since then:** Milestone 39 closed on 2026-12-07 and is in `main`
(`reconciliation.md`); the two sections below describe planning while it was being built.

## Planning against a moving M39

M39's design is final (revision 10), but the build makes decisions the design left open, and the owner's
rulings change some of what the design says. So:

- **Name the M39 assumptions.** Every M40 plan lists the M39 facts it relies on (a member's name, a
  sentence, a record field, a decision number), each with its source: the design section, or the area
  PR and decision that settled it.
- **Prefer what was built over what was designed** when they differ, and say which you used.
- **End with reconciliation.** Before any M40 plan is final, after M39 merges into `main`: bring `main`
  into this branch (rebase or merge, the owner's choice); go through every M39 area PR's "Decisions made during build" and the rulings on the
  area issues; check each named assumption; record what changed in each plan.

## How the owner works

- **Grill, then plan.** Settle decisions with the owner in rounds (the `mattpocock-skills:grilling`
  skill), each question with a recommended answer. Facts are found, never asked. Plan mode before
  writing a plan; plans with `superpowers:writing-plans`.
- **Read the source before the question** (adopted 2026-12-22). Before any ruling that rests on what
  31 or an outside service does, the agent reads the code or the service's own documentation or
  source, and says in the question what it read and what it did not check. Eleven rulings were
  reversed or changed for want of this (among them R45, R77, R83, R101); the round of R121 to R127 in
  `design-rulings.md` is what it looks like.
- **Small commits grouped by concern,** several per pull request.
- **Signed with the owner's key for the machine you are on.** The owner plans on more than one machine,
  and each has its own key:
  - **The laptop** (`~/Projects/Consultologist/app/M40`): `timeout 90 git commit --gpg-sign=333983ABC7132E90`
    (a bare `gpg` defaults to an older key). The key expires 2027-01-01: remind the owner to extend it.
  - **The VPS:** its own key. Find it with `gpg --list-secret-keys --keyid-format long` and
    `git config user.signingkey`, and if it is unclear which key to use, ask the owner before committing.
    Then use `timeout 90 git commit --gpg-sign=<that key>`.

  If the key is locked, ask the owner to run `! echo unlock | gpg --clearsign -u <the key> >/dev/null`
  and wait. Never commit unsigned.
- **No AI attribution** anywhere: commits, PRs, issues, comments, files. Everything goes out under the
  owner's account and key. This holds for planning. For Milestone 40's build sessions the owner
  ruled otherwise on 2026-12-16 (`SESSION-LOG.md`, session 15).
- **Commit and push only when asked. Merge, close, tag, release only on the owner's word.**
- **Pull request and issue edits through REST** (`gh api -X PATCH repos/…/pulls/N -F body=@body.md`,
  `… /issues/N -f state=closed`); `gh pr edit` and `gh issue close` fail on this repository.
- **Tell the owner early** about anything deferred or held; give a held state a name. **Explicit over
  default:** a new value starts empty and is refused until chosen.
- **Fictional inputs only** in any example or test; never patient data.
- For search or lookup subagents, a faster model is fine; keep deep reasoning on the main model.
- Parallel shell calls share one shell: use absolute paths and `git -C <path>`, never a bare `cd` that
  others rely on.
