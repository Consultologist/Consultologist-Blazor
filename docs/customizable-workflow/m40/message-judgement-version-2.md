# Message for the other agent: a second version of the `judgement` agent

**Written 2026-12-26 by the planning agent, for the owner to forward.** Not sent. Nothing in
it is to be done before Milestone 40's plan for area 09 is approved and its contracts task
has pushed the definition file (`docs/customizable-workflow/m40/plan-17-quoted-and-evidence.md`,
Task 1; `design-rulings.md`, R540, R547 to R549). The planning agent creates nothing in the
model service.

---

Milestone 40 lets a `judgement` carry quotes that the engine checks against the text the
model was given. The deployed `judgement` agent has a strict schema built in with exactly
two members, `answer` and `reason`, so it cannot return them. Please deploy a second
version, and leave version 1 deployed and unchanged: specVersion 31 packages keep using it.

**What version 2 is.** The file is `agents/v32/definitions/judgement@2.yaml` in the
`consultologist-agents` repository, on its `m40-build` branch, once area 09's first task
has pushed it. It is a copy of `agents/judgement.yaml` with three changes:

1. `version` is `"2"`.
2. The built-in strict schema gains a third member, `evidence`, listed in `required`. It is
   either `null` or a list of objects, each with two strings, `source` and `quote`. `answer`
   stays `true` or `false`.
3. The instructions gain one sentence: "Write `evidence` as null unless the prompt ends
   with a schema that asks for quotes."

**Please do, and report back:**

1. Deploy the file as a new version of the `judgement` agent in the model service, with no
   tool attached and the same model as version 1.
2. Report the version number the service gave it, and confirm that version 1 still answers.
   (Your read of 2026-12-28: only version 1 is deployed and the service numbers in
   sequence. This deployment comes before the third version's, so that it is 2. If a
   throwaway version made for another check has used a number, say which number this one
   got.)
3. Report the exact bytes' SHA-256 of the definition file you deployed, so it can be
   compared with the hash the catalogue records.

**What was measured in planning, on the stand-in model called directly** (288 calls on
fictional notes): with the sentence, `evidence` was `null` in 96 of 96 ordinary judgements;
without it, in none of 96. A quoting judgement gave a list in 96 of 96. The deployed agent
itself is not measured; the owner runs a live check after you deploy.
