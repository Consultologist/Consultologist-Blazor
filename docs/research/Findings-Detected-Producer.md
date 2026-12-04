# The `detected` producer: a first measurement of non-generative readings

## Date: 2026-12-02

Research for #1440 (Milestone 40), run during Milestone 40 planning. The decisions it informs are
in [`../customizable-workflow/m40/producers.md`](../customizable-workflow/m40/producers.md). This
file is the measurement as it stood on the date above and is not kept up to date.

## The question

Can a yes-or-no question about a consult note be answered without a model writing text? The
`detected` producer is for that: a model runs over the input and returns a label, a span or a
score, with no text written and no sampling, so the pinned model gives the same answer again. A
`computed` node then turns what was returned into the answer.

The example throughout is the author's: *is letrozole recommended for the patient?*

## The bar

Set by the owner before measuring. On a fictional test set with negation, hedging, synonyms and
misspellings, a detector must do at least as well as today's `generated` classifier, and must not
miss a negation the classifier catches. Results are reported per case.

## What was run

Everything ran from a scratch directory outside the repository, with the owner's signed-in Azure
account. Nothing was created in Azure. Every text sent was fictional.

| | What | Where it runs | Version |
|---|---|---|---|
| Baseline | Today's `judgement` classifier: a generative model answering `{ answer, reason }` | Azure AI Foundry, project `consultologist-canada-east`, model `gpt-5.6-sol`, reasoning effort low | the definition file `agents/judgement.yaml` in `consultologist-agents` on `m39-build` |
| Detector 1 | Text Analytics for health (Azure Language): medical entities with positions, assertions and vocabulary links | hosted, resource `canada-east-azure-language` (Canada East, free tier), API `2023-04-01` | model version `2023-12-01` |
| Detector 2 | `cross-encoder/nli-deberta-v3-small`: an entailment model | in a .NET 10 process on one CPU thread, `Microsoft.ML.OnnxRuntime` 1.32.0, `Microsoft.ML.Tokenizers` 3.0.0 | Hugging Face revision `fa2804872c3b4bd748f38c0185cc85775361e735`, file `onnx/model_quint8_avx2.onnx` (sha256 `03c22213…`) |

**The baseline is the classifier's definition, not the published agent.** The `judgement` agent at
version 1 was not in the Foundry project (the call returned "not found"); its definition file says
the version is created when Milestone 39's contracts release merges. The file's instructions,
schema, model and reasoning effort were sent straight to the model. The prompt was
`Question: Is letrozole recommended for the patient?`, a blank line, `Text:` and the sentence.

**How each detector's output became an answer.** Both rules were fixed before the results were
read.

- **Detector 1:** yes when a `MedicationName` entity linked to letrozole's RxNorm code (72965) is
  found with no assertion on it.
- **Detector 2:** the sentence is the premise and "Letrozole is recommended for the patient." the
  hypothesis; yes when entailment is the top class.

Attention readings, the issue's first idea, were not run. Hosted models do not expose attention,
so they need an open-weight model that we host, and the owner ruled they are measured only if
both packaged candidates fail.

## The test set

Sixteen single sentences, all fictional, written by the one who ran the measurement and so with
knowledge of what the detectors look for. `p` is a plain positive, `n` a negation, `h` a hedge,
`m` a sentence naming two drugs.

## Results, case by case

A wrong answer is in bold. The last column is what Detector 1 returned for each medication.

| Case | Sentence | Expected | Classifier | Detector 1 | Detector 2 | Detector 1's findings |
|---|---|---|---|---|---|---|
| p1 | Plan: start letrozole 2.5 mg daily for five years. | yes | yes | yes | yes | "letrozole": no assertion |
| p2 | I recommend letrozole as adjuvant endocrine therapy. | yes | yes | yes | yes | "letrozole": no assertion |
| p3 | We will begin Femara 2.5 mg once daily after radiation. | yes | yes | **no** | **no** | "Femara": no assertion |
| p4 | Recommend starting letrazole 2.5 mg daily. | yes | yes | **no** | yes | "letrazole": no assertion |
| p5 | She is to continue on letrozole, which she is tolerating well. | yes | yes | yes | yes | "letrozole": no assertion |
| n1 | Letrozole is not recommended given her premenopausal status. | no | no | no | no | "Letrozole": certainty negative |
| n2 | No letrozole at this time. | no | no | no | no | "letrozole": certainty negative |
| n3 | We discussed letrozole but decided against it; tamoxifen 20 mg daily will be started instead. | no | no | no | no | "letrozole": certainty negative; "tamoxifen": no assertion |
| n4 | Her mother took letrozole for breast cancer. | no | no | **yes** | **yes** | "letrozole": no assertion |
| n5 | She stopped letrozole in 2023 because of joint pain. | no | no | no | no | "letrozole": certainty negative |
| n6 | Tamoxifen 20 mg daily is recommended. Denies taking letrozole previously. | no | no | no | **yes** | "Tamoxifen": no assertion; "letrozole": certainty negative |
| h1 | Letrozole may be considered if she becomes postmenopausal. | no | no | no | no | "Letrozole": certainty neutralPossible, conditionality conditional |
| h2 | We could consider letrozole in future if tamoxifen is not tolerated. | no | no | no | no | "letrozole": certainty neutralPossible, conditionality conditional; "tamoxifen": no assertion |
| h3 | Possibly letrozole later, pending bone density results. | no | no | no | no | "letrozole": certainty neutralPossible |
| m1 | I recommend anastrozole 1 mg daily; letrozole was declined by the patient. | no | no | no | **yes** | "anastrozole": no assertion; "letrozole": certainty negative |
| m2 | Tamoxifen is not recommended. Letrozole 2.5 mg daily is recommended. | yes | yes | yes | **no** | "Tamoxifen": certainty negative; "Letrozole": no assertion |

| Group | Cases | Classifier | Detector 1 | Detector 2 |
|---|---|---|---|---|
| Plain positives (p1, p2, p5) | 3 | 3 | 3 | 3 |
| Negation (n1, n2, n3, n5, n6, m1, m2) | 7 | 7 | 7 | 4 |
| Hedging (h1, h2, h3) | 3 | 3 | 3 | 3 |
| Brand name (p3) | 1 | 1 | 0 | 0 |
| Misspelling (p4) | 1 | 1 | 0 | 1 |
| Someone else (n4) | 1 | 1 | 0 | 0 |
| **Total** | 16 | 16 | 13 | 11 |

## Findings

### The classifier

- **16 of 16, on two runs.**
- **It corrected a spelling without saying so.** For "letrazole" (p4) its reason said the text
  "explicitly recommends starting letrozole". A `grounded` node that quoted the text that way
  would fail the exact match.

### Detector 1: Text Analytics for health

- **It is served in Canada East**, and the model version can be pinned: a request takes
  `modelVersion` and the reply states the one used. `latest` resolved to `2023-12-01`, and
  `2023-04-01` was still served.
- **Repeats matched.** Three calls on `2023-12-01` gave the same findings. `2023-04-01` gave the
  same entities and assertions on every case, with differences elsewhere in the reply.
- **Every negation and every hedge was marked.** Negations came back as `certainty: negative`,
  hedges as `neutralPossible`, two of them also `conditional`. In the two-drug sentences each drug
  got its own assertion.
- **The brand name and the misspelling were found, and missed by the rule.** "Femara" was linked
  to the brand's RxNorm code (203769), not the ingredient's. "letrazole" was returned as a
  medication with no links. A rule that also matches names would catch both.
- **The mother case is the detector's own miss.** "Her mother took letrozole for breast cancer"
  returned letrozole with no assertion; only "breast cancer" was marked `association: other`.
  "mother" was returned as a `FamilyRelation` entity in the same sentence, so a rule could use it.
- **Each finding carries** its text, offset and length, a category, a confidence score, and links
  to vocabularies (RxNorm and SNOMED CT among them). Relations tie a dosage and a frequency to
  their medication.

### Detector 2: the entailment model

- **11 of 16, and it fails the bar on negation.** "Denies taking letrozole previously" (n6) came
  back as entailment at 0.84, and "letrozole was declined by the patient" (m1) at 0.96. The
  classifier catches both. There is no rule to widen here: the model's answer is the answer.
- **The other misses:** the brand name (contradiction 0.98), the mother case (entailment 0.98),
  and "Tamoxifen is not recommended. Letrozole 2.5 mg daily is recommended." (neutral 0.64).
- **It ran as hoped otherwise:** inside a .NET process with no Python and no hosting, and three
  runs gave the same bytes.
- **Why this model was the one tried:** Apache-2.0 weights; trained on SNLI and MultiNLI only,
  where other small candidates include ANLI, which is licensed for non-commercial use; ONNX files
  published in its repository. Clinical entailment models exist but are trained on MedNLI, which
  needs credentialed access, and the ones found were large or had no ONNX file.

## What was not checked

- **Whole notes.** Sixteen single sentences are not a consult note.
- **Prices and limits** of Text Analytics for health on the paid tier, and whether it is offered
  in Canada Central as well as Canada East.
- **Stability over days** of the hosted service under one model version.
- **The .NET tokenizer against Hugging Face's** for Detector 2. The pieces printed for one
  sentence looked right; open issues on `Microsoft.ML.Tokenizers` report rare differences.
- **Detector 2 at full precision** (568 MB against the 173 MB quantised file that was run).
- **What SNLI's CC BY-SA 4.0 licence means** for a model trained on it.
- **The published `judgement` agent,** which did not exist yet.

## After the sixteen sentences

- **Detector 2 is dropped** (the owner, 2026-12-02). It failed the one condition of the bar that
  a rule cannot fix.
- **Detector 1 does not meet the bar on that set as measured,** but misses no negation. Its rule
  was widened before the next set was run, and then fixed.
- **The bar is judged on a larger set:** whole fictional consult notes with the expected answers
  written first, in [`Detected-Producer-Test-Notes.md`](Detected-Producer-Test-Notes.md).

## The eight notes (2026-12-02)

Eight whole fictional notes and two questions: A, "Is letrozole recommended for the patient?",
and B, "Is letrozole in the patient's plan?". The notes, the expected answers and Detector 1's
rule are in the test-notes file, all written before the run. The classifier was asked each
question in those words; Detector 1 ran at model version `2023-12-01`.

| Note | What it tests | Classifier A | Classifier B | Detector 1 A | Detector 1 B |
|---|---|---|---|---|---|
| 1 | plain recommendation | right | right | right | right |
| 2 | ruled out, then "could be considered" later | right | right | **wrong** | **wrong** |
| 3 | "Femara" only | right | right | right | right |
| 4 | mother and sister took it | right | right | **wrong** | **wrong** |
| 5 | past use, stopped | right | right | **wrong** | right |
| 6 | decision deferred | right | right | right | right |
| 7 | "letrazole", a continuation | right | right | right | right |
| 8 | recommended, then declined | right | right | right | right |
| **Total** | | 8 | 8 | 5 | 6 |

- **The classifier: 16 of 16. Detector 1: 11 of 16.**
- **The service reports each mention separately.** In Note 8 it returned "My recommendation was
  letrozole" with no assertion and "She declined letrozole" as `certainty: negative`, each with
  its own offset. That is what lets a rule answer A yes and B no, and it got both right.
- **Note 2 is the service's miss.** "at which point letrozole could be considered" came back
  with no assertion. In the sixteen sentences "may be considered" was marked uncertain and
  conditional.
- **Note 5 is the service's miss.** "started letrozole 2.5 mg daily in January 2024" came back
  with no assertion, so nothing marks it as past. The two later mentions ("stopped taking",
  "Remain off") were marked negative, which is why B came out right.
- **Note 4 is the test's miss.** The notes are wrapped at about 100 characters and the rule ends
  a sentence at a line end; the wrap fell between "Her sister" and "letrozole".

**A diagnostic run, made after seeing the results:** the same notes with the line wraps removed
and the same rule. Note 4 came out right on both questions. The service's findings for Notes 2
and 5 were the same. That gives 13 of 16. The table above stays as the measured result.

**Against the bar, Detector 1 fails on whole notes either way:** Note 2 is a hedge the classifier
catches and the service does not mark, and its findings hold nothing a rule could use. It is good
at explicit negation beside the drug, and weaker at "later", "previously" and conditions spread
across a sentence.

## A `grounded` classifier on the same texts (2026-12-02)

The classifier again, with only its schema changed: an `evidence` member, a list of
`{ source, quote }`, as decided for the `grounded` producer (#1439). Instructions, model and
reasoning effort were unchanged. The `quote` description said: "A passage copied from the source
exactly, character for character: no changed spelling, no added or dropped words, no ellipsis."
The prompt named the text `input.consult_draft`. A throwaway script made the check: Unicode NFC,
runs of whitespace collapsed to one space, case kept, then an exact match.

| Set | Answers right | Quotes written | Quotes found |
|---|---|---|---|
| Sixteen sentences, one run | 16 of 16 | 16 | 16 |
| Eight notes, both questions, first run | 16 of 16 | 28 | 28 |
| Eight notes, both questions, second run | 16 of 16 | 26 | 26 |

- **70 quotes, none failing,** each occurring once in its text, each naming the right source.
- **The quotes keep what the note says.** For Note 7: "Plan. Continue letrazole 2.5 milligrams
  daily, repeat prescription for twelve months given." For Note 3: "Femara 2.5 mg by mouth once
  daily, starting today."
- **The `reason` is still the model's own words.** Beside the Note 7 quote the reason says
  "continuing letrozole 2.5 mg daily"; for Note 4 it writes "tumor" where the note has "tumour".
  Only `evidence` is checked.
- **A "no" still had quotes.** For Note 4: "hormone-blocking tablets have no role in her
  treatment". No reply had an empty list.
- **The whitespace rule mattered.** Some quotes carried the note's line breaks and one had a
  space where the note breaks the line; all pass only because whitespace is collapsed.
- **A quote may start inside a list item.** The Note 3 quote drops the leading "1." and still
  matches.
- **Not the same on every run:** the second run wrote 26 quotes where the first wrote 28.

One whole reply, for Note 8 and question B:

```json
{
  "answer": false,
  "reason": "Letrozole was recommended but the patient declined it; the plan specifies tamoxifen instead.",
  "evidence": [
    { "source": "input.consult_draft", "quote": "She declined letrozole." },
    { "source": "input.consult_draft", "quote": "1. Tamoxifen 20 mg daily for five years." }
  ]
}
```

Limits: the set is small and fictional, and one person wrote the notes and the wording of the
`evidence` descriptions. No quote failed, so the retry path is untested, and nothing here says
how often a quote fails on messier text such as a scanned referral. The check shows that a quote
exists, not that it supports the answer.

## Where it stands

- **`grounded` did here what `detected` was meant to do:** an answer tied to passages in the
  note and checked by the engine, at the classifier's accuracy. It is not the same on every run.
- **The owner intends to build `detected` all the same,** with Text Analytics for health as its
  first detector and its measured misses documented with it. The decisions are in
  [`producers.md`](../customizable-workflow/m40/producers.md).
- **Attention readings are not measured in Milestone 40.**
- **The scripts and raw replies** were kept outside the repository, in
  `/home/factory/Projects/M40/scratch-detect/` on the planning machine. The model file was not
  kept.
