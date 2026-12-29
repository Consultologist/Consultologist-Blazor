# Message for the other agent: a new version of the `text_writer` agent

Written 2026-12-28 in planning. **Forwarded and done the same day:** the two checks first,
then the deployment on the owner's word, as version 49 (`other-agent-replies-2026-12-28.md`).
The text as sent follows.

**Why it is asked.** Milestone 40 takes the SNOMED tool away from the agent that writes
prose (`design-rulings.md`, R56, R560, R565). The plan that does it needs the number the
model service gives the new version before the plan is approved (R580;
`plan-19-concept-nodes-replaced.md`, "`text_writer`'s new version"). Until then the plan
holds a placeholder that stops the builder.

**Which agent.** The catalogue's `text_writer` is the deployed agent `test-json`, at
version 48 today (your read of 2026-12-28).

**Before deploying, please confirm, reading only:**

1. That the production engine and the dev app call `test-json` at a stated version, 48,
   and not at "latest". If either calls the latest version, do not deploy: say so, and
   stop. A new version would then change every 31 job's prose at once.
2. The number the service will give the next version of `test-json`.

**What the new version is.** `agents/test-json.yaml` of the `consultologist-agents`
repository, as deployed at version 48, with three changes and nothing else:

1. `tools` and `tool_choice` are removed. The new version carries no tool.
2. `version` is the number the service gives.
3. The instructions are exactly these three paragraphs:

```text
You are an AI assistant that helps physicians write consult notes.

STRICT: When writing prose, do not use any formatting except for separating paragraphs, where appropriate. No bold, nor italics.

STRICT: When writing standard or draft consults, include placeholders where appropriate.
```

The sentence about being connected to an MCP server, the rule on writing SNOMED concepts
and the rule on `search_concepts` are gone. The model, the format and every other member
stay as version 48 has them.

**Please do, on the owner's word, and report back:**

1. Deploy it as a new version of `test-json`. Leave version 48 deployed and unchanged:
   every specVersion 31 package keeps using it.
2. Report the version number the service gave it.
3. Report the SHA-256 of the exact bytes of the definition you deployed, so that it can be
   compared with the file the plan's first task writes.
4. Confirm that version 48 still answers, with one fictional prompt.

**What not to do.** Delete no version. Change no setting of the engine or the dev app.
Send no patient text; one fictional sentence is enough for point 4.
