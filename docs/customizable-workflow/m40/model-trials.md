# Two model trials: the marker sentence, and a classifier that quotes

**Date: 2026-12-25.** Both trials were ordered by the owner. They are the first measurement
behind N1, N2 and K35 of `design-32/10-open-and-unmeasured.md`. Nothing here is a ruling; the
four rulings that followed are `design-rulings.md`, R252 to R255.

## How they were run

| | |
|---|---|
| Model | `gpt-5.6-sol`, the closed-weight stand-in, called directly with `store: false` and no tools |
| Texts | the eight fictional notes of `docs/research/Detected-Producer-Test-Notes.md`, and three short fictional letters written for the second trial |
| Scripts | throwaway, outside the repository: `/home/factory/Projects/M40/scratch-trials/` (`common.py`, `markers.py`, `classifier.py`, `follow.py`; the replies are in `run1.json`, `run2.json`, `cls1.json`, `follow.json`) |
| Line endings | `\n`. The switch to `\r\n` was measured apart (`design-32/10`, N3) |
| Calls | 416 for the markers, 292 for the classifier. None failed |

**What this does not show.** One model, one task for each trial, eight notes, at most two runs.
No open-weight model was tried (N3, N4, N7 stay as they are). No engine exists at 32, so the
prompts were composed by the script as the design says the engine composes them, and the
check of a reply is the script's own, written from 31's `MacroReply` and the design.

## Trial 1: the numbered marker and the marker sentences

**The task.** A drafting call: "Write a short letter to the family doctor from the consultation
note below", with one to four fictional macros placed. Each instruction says where its text goes
and shows its marker, numbered as `design-32/06` § 8.2 says: `{{~ macro.follow_up_advice.1.content }}`
alone on a line for a block, `{{ macro.clinic_phone.1.content }}` inside a line. The
instructions hold no words on how to write a marker (`macros-round.md`, M16). The drafting
agent's instructions were today's, without its lines on SNOMED; reasoning effort `none`, as
today's drafting agent.

**The sentences tried, at the end of the prompt** (`macros-round.md`, M11):

| Id | Sentence |
|---|---|
| E | "Each marker above is text in double braces. Write each one exactly as it is shown, braces included, once, at the place its instruction gives. Do not write the text a marker stands for; it is filled in afterwards." With `ordered: true` it is followed by: "Write the markers in the order in which they are shown above." |
| N | no sentence at all |
| A | the author's own, from `design-32/06` § 11.4: "Copy each marker exactly as it is shown, braces included, once, and in the order shown. Do not write the text a marker stands for." |
| T | no sentence; each instruction carries today's repeated wording ("If so, write … verbatim and nothing else at that place; do not write that content yourself — it is filled in afterward."), the marker numbered |
| U | as T with the marker not numbered: what 31 sends today |

E's two sentences are wording I wrote for the trial. The design has none (K35).

**The check.** 31's seven faults, with the number in the marker: none, more than one, not
offered, names no macro, the wrong form, text after a block marker, out of order.

| Scenario | E | N | A | T | U |
|---|---|---|---|---|---|
| a. one block marker, placed once | 24 of 24 | 24 of 24 | 8 of 8 | 8 of 8 | 8 of 8 |
| b. one inline marker | 24 of 24 | 24 of 24 | | 8 of 8 | 8 of 8 |
| c. two block markers, `ordered`, the prompt's order the same as the places asked | 24 of 24 | 24 of 24 | 8 of 8 | 8 of 8 | 8 of 8 |
| e. one macro placed twice, numbers 1 and 2 (`design-32/06` § 9's example) | 24 of 24 | 24 of 24 | 8 of 8 | 8 of 8 | |
| f. a gap: only number 2 is offered | 24 of 24 | 24 of 24 | | | |
| g. one marker with `ordered`, so the order sentence is sent for one marker | 8 of 8 | 8 of 8 | | | |
| h. four markers, three blocks and one inline, `ordered` | 16 of 16 | 16 of 16 | 16 of 16 | 16 of 16 | |
| **d. two block markers, `ordered`, the prompt's order against the places asked** | **0 of 8** | **0 of 8** | | | |

Each cell is valid replies of replies. 400 of 400 replies were valid outside scenario d.

**What it shows, on this model:**

1. **The numbered marker was copied exactly every time,** the number included. Where only
   number 2 was offered, the model wrote number 2 (48 of 48); it never changed it to 1.
2. **A macro placed twice came back as two markers, 1 before 2, each ending its own letter**
   (64 of 64).
3. **The sentence made no measurable difference.** With no sentence at all the replies were as
   valid as with the engine's, the author's or today's wording. So this trial cannot choose
   between wordings; it shows only that E's wording does no harm.
4. **The order sentence sent for a single marker did no harm** (8 of 8, against 24 of 24
   without it). This is the second half of K35.
5. **Where the prompt's order and the places asked disagree, the place wins, every time**
   (scenario d: 16 of 16 replies put the markers where their instructions said, which is out
   of the prompt's order, and so invalid). The order sentence did not change it. An author who
   sets `ordered: true` and places the macros in another order than their places in the text
   gets a node that fails on every run. Publish cannot see it.
6. **Not shown:** whether the model wrote, in its own words, text a marker stands for. The
   notes themselves hold such text (side effects, follow-up), so a count of words proves
   nothing. In the replies I read, it did not.

## Trial 2: a `judgement` at 32 as a classifier

**The task.** One yes-or-no question about one note. The reply is 32's `judgement`:
`answer` is `true`, `false` or `null`, with `reason` and `evidence`
(`design-32/04` § 7.2). The prompt is the note, one blank line, then the question, with no
label on either (`design-32/06` § 13.3). The agent's instructions were today's `judgement`
agent's with one change: "null when the text does not settle the question" in place of
"answer false". Reasoning effort `low`, as today's.

**Four questions.** A and B are the two the notes were written for (letrozole recommended; in
the plan). C and D were added because the notes mostly do not settle them: a family history
of breast cancer (one note states it), an allergy to a medicine (one note states it).

**What was compared:**

| Compared | Result |
|---|---|
| `x-evidence: "quoted"` against `"none"`, same prompt | the same answer in 64 of 64 |
| Run 1 against run 2 | the same answer in 107 of 108 |
| The question after the note against before it | the same answer in 61 of 64 |
| Cost of quoting, for one call | about 100 more tokens in (the schema) and 30 more out |

**`answer: null`.**

- **Where a note did not state the fact, the answer was `null` in 84 of 84 replies** (questions
  C and D, the seven notes each is silent in, three forms, two runs). Where it did, the answer
  was `true` in 12 of 12.
- **Note 6 is the one hard case.** Its plan is conditional: letrozole "is the likely choice" if
  blood tests confirm menopause. To "is letrozole recommended" every reply said `null` (6 of
  6); the expected answer, written when the format had no `null`, was "no". To "is letrozole in
  the patient's plan" the answer was `true` with the question after the note (4 of 4) and
  `null` with it before (2 of 2). Those are two of the three differences in the comparison
  above; the third is one reply on note 8. One note cannot say which place is better.

**The quotes.**

| | Quotes | Found in the source named |
|---|---|---|
| One text read, question after or before | 124 | 120 |
| Follow-up, same description of `quote` | 28 | 26 |
| Follow-up, the description changed (below) | 29 | 29 |

- **Every quote that was not found had dropped Markdown bold.** The note says
  `**Allergies.** Sulfa (rash).` and the quote was "Allergies. Sulfa (rash)." All six misses
  are of this kind; with the asterisks ignored, all six are found. The cause is in the format:
  `quote` is `plaintext`, whose description the model is sent first, "Plain text, with no
  markup", ahead of "copied from the source exactly".
- **With the description changed, no quote missed** (29 of 29, 11 of them holding asterisks).
  The words tried: "A passage copied from the source exactly, character for character, with
  any markup characters it holds, such as asterisks: no changed spelling, no added or dropped
  words, no ellipsis." without the line "Plain text, with no markup."
- **The earlier measurement did not meet this** (70 of 70, `design-32/04` § 2.3): its questions
  drew no quote from a heading. At 32 every converted document is block Markdown, so it will be
  met.
- **Whitespace must be normalised.** 31 of the 120 quotes found differ from the note byte for
  byte, because the notes are wrapped and the model writes a space where the note has a line
  break. The design already normalises (`design-32/04` § 2.3).
- **No quote was found twice** in its source. The shortest was 23 characters, the longest 199.
- **A "no" always came with a quote** (29 of 29), and a `null` mostly without (53 of 62).

**Two texts read by one node.** Three notes, each with a fictional earlier letter that holds
the fact asked for. `source` is an `enum` of the node's two reads
(`input.consult_draft.content`, `input.prior_letter.content`).

| How the two texts stand in the prompt | Quotes naming the right source |
|---|---|
| one after the other, nothing between but a blank line (what a body of two bare placements sends) | 6 of 12 |
| the author's words before each: "The draft:", "The earlier letter:" | 12 of 12 |
| each read's own key before it: `input.consult_draft.content:` | 12 of 12 |

- **With nothing to tell the texts apart, every quote from the second text named the first.**
  The quote was right and was in the other read; only the source was wrong. The answers were
  right in all 36 replies.
- **The design says the model is "sent the reads as a closed list to choose from"**
  (`design-32/04` § 2.3) and says nothing of how the model knows which text is which read.

## What follows for the design

| Point | Open question it leaves |
|---|---|
| K35 | The engine's two sentences have a wording that was tried and did no harm. Sending the order sentence for one marker did no harm |
| N1 | Measured once, on the stand-in. The open-weight run is still owed (N3) |
| N2 | `answer: null`, the quoted judgement as a classifier and the question after the body are tried once. The generated classifier of a macro is the same call and was not run apart |
| New | A quote from a Markdown source loses its markup under `plaintext`'s description |
| New | A quoted node that reads two texts cannot name the source unless something in the prompt tells them apart |
| New | `ordered: true` with the prompt's order against the places asked fails on every run, and publish cannot see it |

## A larger trial of the question's place (2026-12-25, later the same day)

Ordered by the owner, since the first trial had too few notes to say. Run through a
subagent on the stand-in (`gpt-5.6-sol`, effort `low`, `store: false`, no tools), with the
first trial's instructions and reply shape. The quote's description was the old one, not
R252's. Scripts and replies: `/home/factory/Projects/M40/scratch-trials/` (`order_notes.py`,
`order.py`, `order.json`).

- **Setup.** 40 new fictional notes of 120 to 151 words, 20 in Markdown and 20 plain; 24
  plain cases and 16 hard ones (a relative, a negation, a conditional plan, a contradiction,
  a past event now over, a near miss). Two questions: "Is the patient allergic to any
  medication?" and "Does the patient currently smoke?". The expected answers were written
  before any call. 320 calls (40 notes, 2 questions, 2 places, 2 runs); none failed.

| Measure | Question after | Question before |
|---|---|---|
| Right against expected | 154 of 160 | 156 of 160 |
| Right on the 24 plain notes | 96 of 96 | 96 of 96 |
| Right on the 16 hard notes | 58 of 64 | 60 of 64 |
| Reruns that agree | 80 of 80 | 80 of 80 |
| Tokens in and out, mean | 497 and 58 | 497 and 58 |
| Quotes given, and found in the note | 125, 121 | 125, 117 |

- **No difference between the two places is shown.** 79 of 80 note-and-question pairs agree.
  The one that differs: the note says the wife smokes and says nothing of the patient; with
  the question after the body the model answered `false` twice, and before it `null` twice
  (`null` was expected). One pair is too few to say anything (sign test, p = 1.0).
- **A contradiction inside a note is answered, not left `null`,** in both places: "no known
  drug allergies" and later a daughter's report of anaphylaxis gave `true` four times of
  four, and the same for smoking. The model takes the later, more specific statement and its
  reason names the contradiction. The expected `null` was the agent's judgement; a reader
  could call the model right. Without those two notes the counts are 154 of 156 and 156 of
  156.
- **Every quote not found has R252's cause:** bold marks dropped from a Markdown line (12
  quotes: 4 after, 8 before). Every quote found was exact, with no white space to normalise.
- **Not checked:** any other model; more than two runs; R252's description; a generated
  classifier; other questions; longer notes; whether a clinician shares the expected answers.

## Does `evidence` stay `null` when no quote is asked for? (2026-12-26)

Run for R548 (`design-rulings.md`), on the owner's word. The stand-in `gpt-5.6-sol`, called
directly with version 2 of the `judgement` definition's schema as a strict schema, where
`evidence` is a list or `null`. Eight fictional notes, four questions, three runs each: 288
calls, none failed. The script is `/home/factory/Projects/M40/scratch-trials/evidence_null.py`.

| Arm | Calls | `evidence` |
|---|---|---|
| An ordinary judgement, with the sentence "Write `evidence` as null unless the prompt ends with a schema that asks for quotes." | 96 | `null` in 96 |
| An ordinary judgement, without that sentence | 96 | never `null`: quotes in 56, an empty list in 40 |
| A quoting judgement, whose prompt ends with its narrowed schema | 96 | a list in 96: quotes in 58, empty in 38 |

- **The sentence is needed, and it works on this model.** Without it the model always fills
  the member the schema allows.
- **Quotes when asked for:** 92 quotes, 88 found in the source after white space and the
  composed form were normalised, all 92 naming the right source. The four not found are all
  on one question, "Is the patient allergic to any medication?": three on note 1 and one on
  note 5.
- **The answer was the same with and without quoting in 94 of 96.**

Not shown: the deployed agent, which is called without a request schema; any other model;
a real note; more than one day.

## Does a `judgement` answer `null` when the text does not settle the question? (2026-12-26)

Run for R611 and R612 (`design-rulings.md`), on the owner's word. The stand-in
`gpt-5.6-sol`, called directly with a strict schema. Eight fictional notes, six questions
written for each before running (two the note answers yes, two no, two it does not
settle), two arms, three runs: 288 calls and one probe call, none failed. The script is
`/home/factory/Projects/M40/scratch-trials/null_answer.py`.

| Arm | Kind of question | `true` | `false` | `null` |
|---|---|---|---|---|
| Version 2's words ("answer false and say so in the reason"), `answer` a boolean | yes | 48 | 0 | not allowed |
| | no | 0 | 48 | not allowed |
| | not settled | 0 | 48 | not allowed |
| R611's words, `answer` a boolean or `null` | yes | 48 | 0 | 0 |
| | no | 0 | 48 | 0 |
| | not settled | 0 | 0 | 48 |

- **R611's words work on this model.** Every question the note does not settle gave
  `null`, and no settled question did. No settled answer moved between the arms; all 96
  matched the label written before the run.
- **Today "no" and "could not tell" are not told apart:** under version 2's words the 48
  unsettled calls all answered `false`.
- **Strict mode accepted `"type": ["boolean", "null"]`** on the stand-in called directly.
- **The reason** said the text does not mention or settle it, on each of the 16 unsettled
  questions (one reason read for each, not all 48). `evidence` was `null` in all 288, so
  R548's sentence holds beside the new words.
- **The questions were easy.** Twelve of the 16 unsettled ones ask about something the note
  never mentions; four are raised and left open. Two lean on hints a clinician might read
  as a probable answer (osteoporosis; a bone density test in the past year); the model
  gave `null` on both. No question was written to tempt a wrong `null` on a point stated
  only indirectly, beyond a brand name and a misspelt drug, both answered `true`.

Not shown: the deployed agent, whose schema is built in (whether its strict mode takes the
nullable type is the other agent's to confirm); any open-weight model; a real note, a long
note or one in French; an answer that is only implied, or a note that contradicts itself;
a quoting judgement; more than three runs.

## Do the instructions step 49 leaves still get their marker? (2026-12-26)

Run for R653 and R658 (`design-rulings.md`), on the owner's word. The stand-in
`gpt-5.6-sol`, called as Trial 1 called it. Eight fictional notes, one macro offered on
every call with the engine's sentence at the end of the prompt, three shapes of the one
instruction, three runs: 72 calls, none failed. The script is
`/home/factory/Projects/M40/scratch-trials/migrated_instructions.py`.

| Shape of the instruction | Valid replies | Faults |
|---|---|---|
| 1: a place that begins "If the draft books a follow-up visit…", then the marker alone | 24 of 24 | none |
| 2: the marker alone, with no words | 24 of 24 | none |
| 3: "If the plan prescribes letrozole, …; otherwise nothing.", then the marker | 11 of 24 | 13 replies with no marker |

| Shape | The instruction's "If" is true for the note | It is false |
|---|---|---|
| 1 | 21 of 21 | 3 of 3 (one note) |
| 3 | 9 of 9 | 2 of 15 |

- **An instruction that says "If …; otherwise nothing" loses its marker when its condition
  is false.** The engine offered the macro; the author's words told the model to write
  nothing; the model followed the author, and the reply check counts the marker as
  missing. This is not caused by step 49: the old wording had the same conditional sense.
- **An instruction that is the marker alone works:** the marker is placed on the first line
  of the reply, since no place is named.
- **Shape 1 is the real wording of the two `follow_up` files** as the fixtures hold them
  with 31's hand edits laid over: "If the draft books a follow-up visit, the follow-up line
  goes after the first paragraph." Its test of a false condition is thin: only one of the
  eight notes books no follow-up. In a real job that case does not arise for these three
  macros, since each is offered only when its classifier answers yes.
- **Corrected 2026-12-26.** This note first said the two real `follow_up` files hold
  "; otherwise nothing". They do not; an independent reviewer found it, and the files were
  read again. The clause survives only in `house_style`, `notes.red_flags` and
  `notes.safety_net` of the two packages that stay refused (six files), which step 62
  handles, and it may stand in a production package whose hand edit was not made.
- **No reply** had a marker without its number, an unknown number, a repeat or a malformed
  marker.
- **Text written twice** (24 replies read by hand, one for each note and shape): with shape
  1 one letter of eight also wrote the follow-up in its own words; with shape 3 one of four
  valid letters also wrote the side effects itself.

Built badly, in hindsight: the notes are 7 to 1 on follow-up, not half and half; shape 3 says "in the treatment advice" where the fixture
says "in the assessment and plan". Not shown: the deployed drafting agent; any open-weight
model; a real note; more than one macro; an ordered node; whether a retry makes the model
place the marker after all.
