# Message for the other agent: a second version of the `judgement` agent

**Written 2026-12-26 by the planning agent, for the owner to forward; changed 2027-01-02
after the fifth read (R1022).** Not sent. Nothing in it is to be done before Milestone 40's
area 09 is built and its pull request is merged into `m40-build`
(`docs/customizable-workflow/m40/plan-17-quoted-and-evidence.md`, Owner action 2;
`design-rulings.md`, R252, R540, R547 to R549, R1022). The file may change until that merge,
so it is not deployed from an earlier push. The planning agent creates nothing in the model
service.

---

Milestone 40 lets a `judgement` carry quotes that the engine checks against the text the
model was given. The deployed `judgement` agent has a strict schema built in with exactly
two members, `answer` and `reason`, so it cannot return them. Please deploy a second
version, and leave version 1 deployed and unchanged: specVersion 31 packages keep using it.

**What version 2 is.** The file is `agents/v32/definitions/judgement@2.yaml` in the
`consultologist-agents` repository, at the commit of that repository which area 09's merged
pull request pins (the owner gives the commit). It is a copy of `agents/judgement.yaml` with
three changes:

1. `version` is `"2"`.
2. The built-in strict schema gains a third member, `evidence`, listed in `required`. It is
   either `null` or a list of objects, each with two strings, `source` and `quote`. `answer`
   stays `true` or `false`. The description of `quote` is this sentence alone, without the
   line "Plain text, with no markup." before it: "A passage copied from the source exactly,
   character for character, with any markup characters it holds, such as asterisks: no
   changed spelling, no added or dropped words, no ellipsis."
3. The instructions gain one sentence: "Write `evidence` as null unless the prompt ends
   with a schema that asks for quotes."

**Please do, and report back:**

1. Deploy the file as a new version of the `judgement` agent in the model service, with no
   tool attached and the same model as version 1.
2. Report the version number the service gave it, and confirm that version 1 still answers.
   (Your read of 2026-12-28: only version 1 is deployed and the service numbers in
   sequence. This deployment comes before the third version's, so that it is 2. The
   strict-mode check of 2026-12-28 used a separate throwaway agent, so no number was
   used up.)
3. Report the exact bytes' SHA-256 of the definition file you deployed. The owner compares
   it with the `definitionHash` that `agents/v32/agents.json` records for version 2; if the
   two differ, the live check does not go ahead.
4. If the service gives a number other than 2, say so and change nothing: the catalogue is
   then changed by a build session on the owner's word.

Publishing version 2 to the public `agent-definitions` registry is not part of this request:
it is done at the contracts' release (R1024).

**What was measured in planning, on the stand-in model called directly** (288 calls on
fictional notes): with the sentence, `evidence` was `null` in 96 of 96 ordinary judgements;
without it, in none of 96. A quoting judgement gave a list in 96 of 96. (That trial used
the older words for `quote`; the sentence above found 29 of 29 quotes in its own trial.) The deployed agent
itself is not measured; the owner runs a live check after you deploy.
