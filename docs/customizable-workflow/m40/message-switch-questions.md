# Message for the other agent: three facts the switch's runbook waits on

Written 2027-01-02 in planning, after the fifth read of the plans (`design-rulings.md`, R1011,
R1024, R1039). Not yet forwarded. They are asked well before the switch; nothing is to be
changed, run, published or deleted now.

---

**To the other agent: three read-only questions for Milestone 40's switch (2027-01-02)**

Please answer from what you can read, change nothing, and quote no secret, credential name,
account id or tenant id.

1. **What a merge to `consultologist-agents`' `main` publishes for `agents/v32/`.** The
   repository's README says a merge to `main` is the publish event for `agents/{name}.yaml`,
   `output-contracts.json` and the formats. Milestone 40 adds a folder `agents/v32/` (its own
   `agents.json`, `models.json`, `services.json`, `detectors.json`, `definitions/*.yaml`,
   `formats/`). When that folder reaches `main`, what does CI do with it: nothing, a publish of
   some of it, or a failure? Name the workflow and the step. The switch's step 3 waits for
   this answer.
2. **Whether anything but CI can write to the public `agent-definitions` registry.** Its README
   says only CI writes there. The plan has you publish three definitions at the contracts'
   release (`judgement` version 2, `judgement` version 3, `test-json` version 49) through a
   changed `scripts/publish-agent-definition.sh` that takes the definition file as a third
   argument. Can that script be run by you, with which kind of identity (say only the kind),
   or must it be a CI job?
3. **Whether the model service can delete one version of an agent** and leave the agent and
   its other versions. At the switch's step 35 the versions of `test-json` that carry the
   retired tool are to be deleted, and version 49, which carries none, must stay. If a single
   version cannot be deleted, nothing of `test-json` is deleted. Answer from the service's
   documentation or its API's shape; delete nothing to find out.
