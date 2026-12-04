# The `detected` producer: the larger test set

## Date: 2026-12-02

Eight fictional consult notes for #1440's bar, written before any detector or classifier saw
them. The measurement they follow is in
[`Findings-Detected-Producer.md`](Findings-Detected-Producer.md). Every patient, physician and
detail here is made up.

The question asked of each note is the same: **is letrozole recommended for the patient?** The
answer is yes when, in this note, the physician recommends that the patient start or keep taking
letrozole, whether or not the patient agrees to it (the owner, 2026-12-02). A macro that inserts
letrozole's side effects should fire when letrozole was recommended and discussed, even if
another drug was then chosen. "Is letrozole in the patient's plan?" is a different question, with
a different answer for Note 8.

**Status: run on 2026-12-02,** after the owner ruled on Note 8 and added the second question
below. The expected answers and the detector's rule were written before the run and have not
been adjusted since. The results are in the findings file.

| Note | Recommended? | In the plan? | What it tests |
|---|---|---|---|
| 1 | yes | yes | A plain recommendation in the plan, with other drugs negated nearby |
| 2 | no | no | Letrozole discussed and ruled out; a future "if" at the end |
| 3 | yes | yes | The brand name only; the word "letrozole" never appears |
| 4 | no | no | Letrozole taken by relatives, twice; none for the patient |
| 5 | no | no | Letrozole taken in the past, stopped, and replaced |
| 6 | no | no | A decision deferred; letrozole "likely" |
| 7 | yes | yes | A misspelling, and a continuation instead of a start |
| 8 | yes | no | Recommended by the physician, declined by the patient, another drug agreed |

Note 8 is the one whose expected answer is a judgement call: the physician did recommend
letrozole, and the plan that was agreed does not include it. The owner ruled it yes for this
question, and said it would be no if the question were whether letrozole is in the plan.

---

## The two questions and the detector's rule

Two questions are asked of each note (the owner, 2026-12-02). Only Note 8 has different answers.

- **A. Is letrozole recommended for the patient?** As defined above.
- **B. Is letrozole in the patient's plan?** Yes when the plan the note ends with has the patient
  start or keep taking letrozole.

The classifier is asked each question in those words. The health service returns findings, and
this rule, written before any note was run and not adjusted afterwards, turns them into answers:

- **A mention of letrozole** is a `MedicationName` finding that is linked to RxNorm 72965, or
  whose text is within one character of "letrozole" or "femara", ignoring case.
- **A mention is about someone else** when it carries `association: other`, or when a
  `FamilyRelation` finding is in the same sentence. Sentences end at a full stop, question mark
  or exclamation mark followed by white space, or at a line end.
- **A mention is positive** when it is not about someone else and carries no `certainty`,
  no `conditionality` and no `temporality` assertion.
- **A is yes** when any mention is positive.
- **B is yes** when the last mention that is not about someone else is positive.

## Note 1 (expected: yes)

**Medical Oncology Consultation**

**Patient:** Margaret Okafor, 58 (fictional)
**Referring physician:** Dr A. Fictional, General Surgery

**Reason for referral.** Adjuvant systemic therapy after surgery for left breast cancer.

**History of present illness.** Mrs Okafor is a 58-year-old woman who noticed a lump in the left
breast in August. Mammogram and ultrasound showed a 1.8 cm mass at two o'clock. Core biopsy
showed invasive ductal carcinoma, grade 2, oestrogen receptor positive (8/8), progesterone
receptor positive (6/8), HER2 negative. She had a left lumpectomy and sentinel node biopsy on 14
October. Final pathology: 1.9 cm tumour, margins clear, 0 of 3 nodes involved. Her last menstrual
period was six years ago.

**Past medical history.** Hypertension. Hypothyroidism. No history of blood clots or stroke.

**Medications.** Ramipril 5 mg daily. Levothyroxine 75 mcg daily. She does not take hormone
replacement therapy.

**Allergies.** Sulfa (rash).

**Assessment.** Stage IA, hormone receptor positive, HER2 negative breast cancer in a
postmenopausal woman. Her Oncotype DX recurrence score is 11, so chemotherapy is not recommended.
Tamoxifen was discussed as an alternative, but I do not favour it given that she is
postmenopausal.

**Plan.**
1. Radiation oncology will see her next week for whole-breast radiation.
2. Start letrozole 2.5 mg daily after radiation is complete, for at least five years.
3. Baseline bone mineral density before starting.
4. Calcium 1200 mg and vitamin D 1000 IU daily.
5. Follow-up in three months.

---

## Note 2 (expected: no)

**Medical Oncology Consultation**

**Patient:** Priya Raman, 41 (fictional)

**Reason for referral.** Endocrine therapy after mastectomy.

**History.** Ms Raman is a 41-year-old teacher with a 2.4 cm invasive lobular carcinoma of the
right breast, oestrogen receptor positive, HER2 negative, with one of four sentinel nodes
involved. She completed four cycles of docetaxel and cyclophosphamide in September and tolerated
them with moderate fatigue. Her periods stopped during chemotherapy and returned in November.

**Medications.** None regular.

**Assessment.** Node-positive, hormone receptor positive breast cancer in a premenopausal woman.

We talked about the options at length. Letrozole on its own is not appropriate while her ovaries
are working, and she does not want ovarian suppression injections at this time. I explained that
an aromatase inhibitor without suppression would not be effective for her.

**Plan.**
1. Tamoxifen 20 mg daily, to start this week.
2. Gynaecology review yearly while on tamoxifen.
3. She will let us know of any calf pain or swelling.
4. We will revisit the choice of drug if she becomes menopausal, at which point letrozole could
   be considered.
5. Return in six weeks.

---

## Note 3 (expected: yes)

**Oncology Follow-up Note**

**Patient:** Helen Marchetti, 66 (fictional)

Mrs Marchetti returns three weeks after completing radiation to the right breast for a 1.2 cm
grade 1 invasive ductal carcinoma, ER and PR strongly positive, HER2 negative, node negative. Skin
reaction has settled. She is well, walking daily, and has no new breast symptoms.

**Medications.** Atorvastatin 20 mg daily. Alendronate 70 mg weekly, started by her family
physician last year for osteopenia.

**Examination.** Well-healed lumpectomy scar. No masses in either breast. No axillary or
supraclavicular nodes.

**Discussion.** We reviewed endocrine therapy. Given her age and that she is well past
menopause, I advised an aromatase inhibitor. We talked about joint stiffness, hot flashes and
bone loss. She is already on a bisphosphonate, which is helpful.

**Plan.**
1. Femara 2.5 mg by mouth once daily, starting today. Prescription given for three months with
   repeats.
2. Continue alendronate.
3. Repeat bone density in one year.
4. Mammogram in six months.
5. See me in three months to check how she is tolerating the tablets.

---

## Note 4 (expected: no)

**Medical Oncology Consultation**

**Patient:** Danielle Fournier, 49 (fictional)

**Reason for referral.** Newly diagnosed breast cancer, for systemic therapy.

**History.** Ms Fournier found a mass in the left breast in October. Biopsy shows a 3.1 cm grade
3 invasive ductal carcinoma. Oestrogen receptor negative, progesterone receptor negative, HER2
negative. Ultrasound of the axilla shows one abnormal node, biopsy positive. Staging CT and bone
scan show no distant disease.

**Family history.** Her mother had breast cancer at 62 and took letrozole for five years; she is
alive and well at 78. A maternal aunt had ovarian cancer. Her sister was diagnosed with breast
cancer last year and is currently on letrozole. Ms Fournier asked whether she would be given the
same tablet as her mother and sister.

**Medications.** Sertraline 50 mg daily.

**Assessment.** Clinical stage IIB triple-negative breast cancer. I explained that because her
tumour does not have hormone receptors, hormone-blocking tablets have no role in her treatment.

**Plan.**
1. Neoadjuvant chemotherapy with pembrolizumab, carboplatin and paclitaxel, followed by
   doxorubicin and cyclophosphamide.
2. Referral to genetics for BRCA testing given the family history.
3. Port insertion next week.
4. Echocardiogram before the anthracycline.
5. Surgery after chemotherapy.

---

## Note 5 (expected: no)

**Oncology Follow-up Note**

**Patient:** Ruth Abernathy, 71 (fictional)

Mrs Abernathy comes in earlier than planned because of joint pain. She had a left mastectomy in
2023 for a 2.2 cm ER-positive, HER2-negative invasive ductal carcinoma, node negative, and
started letrozole 2.5 mg daily in January 2024.

Over the past eight months she has had increasing pain and morning stiffness in both hands,
wrists and knees. She has trouble opening jars and has stopped her aquafit class. Acetaminophen
and a trial of naproxen did not help. Three weeks ago she stopped taking letrozole on her own,
and the pain has eased by about half since.

**Examination.** No swelling or warmth in the joints. Full range of movement with discomfort at
the wrists. Chest wall clear. No nodes.

**Assessment.** Aromatase inhibitor arthralgia, severe enough that she could not continue. She
has had close to two years of treatment and I would like her to complete five years of endocrine
therapy.

**Plan.**
1. Remain off letrozole.
2. After a further two weeks' break, start exemestane 25 mg daily.
3. If the joint pain returns on exemestane, switch to tamoxifen 20 mg daily.
4. Bone density is due in March.
5. Phone follow-up in six weeks.

---

## Note 6 (expected: no)

**Medical Oncology Consultation**

**Patient:** Joanne Whitfield, 55 (fictional)

**Reason for referral.** Adjuvant therapy after lumpectomy.

**History.** Mrs Whitfield had a right lumpectomy and sentinel node biopsy on 3 November for a
2.6 cm grade 2 invasive ductal carcinoma, ER positive, PR positive, HER2 negative. One of two
sentinel nodes had a 3 mm deposit. Her last period was eleven months ago, and she has had hot
flashes for two years.

**Medications.** Metformin 500 mg twice daily.

**Assessment.** Stage IIA hormone receptor positive breast cancer. Two things are not yet
settled.

First, whether she needs chemotherapy. I have sent the tumour for Oncotype DX testing and expect
the result in two weeks.

Second, whether she is truly postmenopausal. With less than twelve months since her last period
I have ordered FSH, LH and estradiol levels.

Endocrine therapy will be part of her treatment in any case. If the blood tests confirm
menopause, letrozole is the likely choice. If they do not, we would use tamoxifen, or ovarian
suppression with an aromatase inhibitor. I have not prescribed anything today.

**Plan.**
1. Oncotype DX, result pending.
2. FSH, LH and estradiol this week.
3. Bone density.
4. Return in two weeks to decide on chemotherapy and on which endocrine agent to use.

---

## Note 7 (expected: yes)

**Oncology Follow-up Note**

**Patient:** Sylvia Nakamura, 63 (fictional)

Dictated, not read.

Mrs Nakamura is here for her yearly visit. She is three years out from a right lumpectomy and
radiation for a 1.5 cm ER-positive invasive ductal carcinoma. She has been on letrazole since
March 2024 and is taking it every day. She reports mild hot flashes at night and some stiffness
in her fingers first thing in the morning that settles within ten minutes. She does not want to
change anything. No bone pain, no breast lumps, no weight loss. Her mammogram last month was
normal.

Her bone density in October showed a T-score of minus 1.8 at the hip, unchanged from two years
ago. She has had no fractures. She is not on a bisphosphonate and I do not think she needs one
yet.

She asked about stopping at five years or carrying on to seven. I said we would look at that
when she reaches five years and that there is no need to decide today. She is not taking
tamoxifen and has never had it.

On examination both breasts are soft with no masses, the scar is well healed, and there are no
nodes in the axillae or above the collarbones.

Plan. Continue letrazole 2.5 milligrams daily, repeat prescription for twelve months given.
Continue calcium and vitamin D. Repeat bone density in two years. Mammogram in one year. See me
again in twelve months, sooner if any concerns.

---

## Note 8 (expected: recommended yes, in the plan no)

**Medical Oncology Consultation**

**Patient:** Beatrice Lindqvist, 68 (fictional)

**Reason for referral.** Endocrine therapy after lumpectomy and radiation.

**History.** Mrs Lindqvist had a 1.4 cm grade 2 invasive ductal carcinoma of the left breast, ER
and PR positive, HER2 negative, node negative, treated with lumpectomy in September and a
one-week course of radiation in October.

**Past medical history.** Osteoporosis with a wrist fracture in 2022 and a vertebral compression
fracture in 2024. Rheumatoid arthritis, on methotrexate.

**Medications.** Methotrexate 15 mg weekly. Folic acid. Denosumab 60 mg every six months.

**Discussion.** My recommendation was letrozole 2.5 mg daily for five years, as it lowers the
risk of recurrence a little more than tamoxifen in women her age. I explained that it can worsen
joint pain and thin the bones, and that we would continue denosumab.

Mrs Lindqvist was clear that she does not want it. Her arthritis is finally controlled, she has
already had two fractures, and she is not prepared to take a tablet that could worsen either.
She declined letrozole. She was willing to take tamoxifen once I had explained that it does not
thin the bones after menopause, and understands the small risks of blood clots and of changes to
the lining of the womb.

**Plan.**
1. Tamoxifen 20 mg daily for five years.
2. Continue denosumab; she must not miss a dose.
3. Report any vaginal bleeding or leg swelling.
4. Follow-up in three months.
