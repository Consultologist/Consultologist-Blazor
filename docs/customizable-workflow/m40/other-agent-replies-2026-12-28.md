# The other agent's replies of 2026-12-28

The planning agent's messages below were forwarded by the owner on 2026-12-28, four in the morning and the rest as they were written. The other
agent answered them reading only and changed nothing. No reply holds an account id or any
terminology content. This file records the facts; the rulings they lead to are in
`design-rulings.md`.

## To `message-switch-facts.md`

1. **Pins.** Four accounts. Three have a stored pin (the account setting
   `consult.workflowPackage`): `general@latest` twice, and
   `acct-<root>/test/general/general@v2026.12.1` once, an exact version. One account has
   none: a personal, unverified account, which resolves to the default.
2. **The default.** `WorkflowPackages__Default` is `test/general@v2026.12.1`. The operator
   list names two accounts, and each has its own pin, `general@latest`, which resolves to
   `v2026.12.1`.
3. **Jobs.** None is in flight, scheduled or parked, at any specVersion. All 205 indexed
   jobs are finished: 187 completed, 11 failed, 7 cancelled. No orchestration is
   unfinished; the 115 entities the store shows as running are job-state entities, which
   always read so. Eleven jobs were ever scheduled for later; the latest time was
   2026-11-08. No drain state and no parked-job blob exists. The index does not record a
   job's specVersion.
4. **The SNOMED tool.** **Thirteen** agents' latest versions carry it, not two. The
   engine's catalogue uses two of them: `test-json` version 48 (format `prose`) and
   `concept-extraction` version 1 (format `concept_list`). The other eleven are test and
   spike agents the catalogue does not name. `judgement`, `classification` and
   `custom-json` do not carry it. **Callers, the last thirty days:** the MCP app's request
   log shows 2,473 tool calls and 29 reads of the public terminology route. It records no
   caller address, so calls were matched to job run times within two minutes: all 2,473
   fall inside a job, 578 inside production jobs and 1,895 inside dev-app jobs. The dev
   app shares the model endpoint and the agents, so it is a second caller through the same
   two agents. No call fell outside every job.
5. **`Terminology__InfoUrl`.** One thing in the deployed engine reads it:
   `TerminologyAttestationClient`. The job starter uses it to stamp the edition and the
   server's build on every record, cached for sixty minutes. Its value is the MCP app's
   public terminology route.
6. See the next section.
7. **Arithmetic.** All 182 stored versions were read, at specVersions 1 to 31. **No rule
   uses arithmetic.** At 31 every rule uses only `var`, `===`, `!==`, `!`, `in`, `>`,
   `>=`, `and`, `or`, `if` and `terms_subset`. The 46 `min` and `max` keys found are
   loops' limit members, not operations.

## To `message-third-package-storage.md`

1. **Where it is stored:** an account's registry. **Its full name starts with `acct-`:**
   `acct-<root>/test/general/general`. The note of 2026-12-24 left the account prefix off.
   So today's `acct-` rule does class it as an account's own.
2. **Its ownership row** exists, recorded 2026-12-06. Its owner is the account that pins
   it. Only the engine's two publishers write that table. The package carries
   `migration-report.json`, so the engine's 31 migration publish wrote it, not the content
   repository's CI.
3. **The pin as stored:** `acct-<root>/test/general/general@v2026.12.1`.
4. **Other packages in use:** none outside that rule. The others in use are
   `general@latest` and the default `test/general@v2026.12.1`, both in the content
   repository.

## To `message-terminology-reply-shape.md`

The member names and types, the request's body, the server's three behaviours and the
sizes are in [`lookup-replies/reply-members.md`](lookup-replies/reply-members.md).

## To `message-synonym-words.md`

Read only, two requests with the key, on the dated path. The words and counts are in
[`lookup-replies/reply-members.md`](lookup-replies/reply-members.md), "The words of a
description". In short: `type` takes `FSN`, `SYNONYM` and `TEXT_DEFINITION`; the preferred
term's own description is a `SYNONYM`; descriptions that are not active are in the list;
and **the edition holds two languages, `en` and `fr`**, so `FSN` alone does not pick one
full name and the synonyms include French ones.

## To `message-text-writer-version.md`

**The two checks, read only.** Production runs release v2026.12.4 and the dev app another
commit; both bundle the same agents catalogue, and neither has a setting that names an
agent version.

- **specVersion 31** calls `test-json` at version 48, stated, once, and never retries
  without it.
- **specVersion 25 to 30** calls 48 through the formats catalogue (production pins it; dev
  reads the catalogue's latest, which also says 48). **5 to 24** calls 47.
- **The exception:** the 5 to 30 path retries a prompt with no version, which means the
  service's latest, after any 400 from the model service
  (`Agents/AgentSectionGenerator.cs`, `SendPromptAsync`; read by the planning agent too).
  It fired 0 times in 1,033 production prompt runs in 90 days, and 3 times on dev, all on
  2026-10-04 within one minute. The last 5 to 30 prompt in production was on 2026-12-06.
- The service held versions 1 to 48 with no gap.

**The deployment, on the owner's word.** Version **49** of `test-json`: version 48's file
at `consultologist-agents` 0d9e70d2, checked member for member against the deployed 48
first, with `version` 49, `tools` and `tool_choice` removed, and the three paragraphs of
instructions. The model, the reasoning effort, the kind and the text format are version
48's. **SHA-256 of the file's bytes: `6e0b2448ae111ae2591ad99f160eedb5377b834a2b8e9605ef0687d0870fdf73`** (UTF-8, LF line ends, a final line end).
Version 48 is unchanged and answered one fictional sentence after the deploy. Nothing
was deleted, no setting changed, nothing committed, and version 49 is not published to
the public `agent-definitions` registry. **The service's `latest` for `test-json` is now
49.** The other agent then sent the file's text; it is kept as
[`agent-definitions/test-json@49.yaml`](agent-definitions/test-json@49.yaml), 983 bytes,
and its SHA-256 matches.

## To `message-judgement-version-3.md`

1. **Versions.** Only version 1 of `judgement` is deployed (created 2026-12-04, with the
   schema members `answer` and `reason`). Version 2 is not deployed. **The service numbers
   versions itself, in sequence,** so the next version created is 2 whichever file it
   comes from. No deleted version shows.
2. **Whether strict mode takes an `answer` that may be `null`:** yes, in both forms. Run on
   the owner's word on 2026-12-28, on fictional text, with a separate throwaway agent and
   not a version of `judgement`. The throwaway copied version 1's definition (the same
   model, `strict: true`), changing only the instructions and the `answer` member, with
   one schema form in each of its versions.

   | Form of `answer` | Created | The text settles it | The text does not |
   |---|---|---|---|
   | `"type": ["boolean", "null"]` | 200 | 200, `true` | 200, `null` |
   | `"anyOf": [ {"type": "boolean"}, {"type": "null"} ]` | 200 | 200, `true` | 200, `null` |

   Every reply was valid JSON with `answer` and `reason`. The throwaway agent is deleted
   (reading it back gives 404). `judgement` still has only version 1, and the next version
   made is 2.
3. Nothing was deployed.

## To `message-web-deploy.md`

Read only, the workflows under `.github/workflows/` on `main` at `2794220d`, the same files
v2026.12.5 deployed from. Nothing changed or run. No secret, credential name or id quoted.
The planning agent did not open `.github/`; this is the other agent's read.

**Six workflow files:** the clinician Web's Static Web App deploy
(`azure-static-web-apps-gentle-desert-09697700f.yml`), the admin app's
(`azure-static-web-apps-admin.yml`), the engine's production and dev deploys
(`main_canada-east-ai-function.yml`, `dev_canada-east-ai-function.yml`), `tests.yml` and
`swa-staging-sweep.yml`.

1. **The Web's production deploy** (`azure-static-web-apps-gentle-desert-09697700f.yml`).
   - Started by a `push` to `main`, by any `pull_request` against `main` (a preview; a
     `closed` event closes it), and by `workflow_dispatch`. **No `release` and no tag
     trigger.**
   - On `push`, `paths-ignore`: `src/Consultologist.Api/**`, `tests/**`, `docs/**`, `*.md`
     and `.github/workflows/tests.yml`; no path is required. So any push to `main` that
     touches another file deploys the Web, including `src/Consultologist.PackageFormat/**`,
     `src/Consultologist.UI/**`, a submodule pointer under `external/` and other workflow
     files. A pull request filters no path.
   - `Azure/static-web-apps-deploy`, `action: "upload"`, no environment name: a push to
     `main` goes to production, a pull request to a preview.
   - **A release by itself never deploys the Web.** The Web reaches production when the
     merge lands on `main`, before any release, unless that push touched only ignored
     paths.
2. **The engine's release** (`main_canada-east-ai-function.yml`).
   - Started by `release: types: [published]` and `workflow_dispatch`; no `push` trigger
     and no path filter. **Any published release deploys the Function App, whatever its
     commit changes.** The documents' "deploys only on changes to
     `src/Consultologist.Api/**`" is out of date: that filter belongs to no workflow that
     deploys the engine.
   - One job, `build-and-deploy`, bound to the `production` environment: check out with
     submodules; set up .NET; `dotnet build` stamped with the commit and the release tag;
     sign in to Azure; `Azure/functions-action` to the `Production` slot.
   - **No drain.** It calls no `Operator/` route, runs no `scripts/show-active-jobs.sh`, and
     checks no instance replacement; no workflow on `main` mentions the drain. **The drain
     is the owner's by hand.** For v2026.12.5 none was needed: the script said "No job is
     running" and "Safe to release" before the release was cut.
3. **Anything else.**
   - The admin app's deploy runs on a push to `main` or a pull request touching
     `src/Consultologist.Admin/**`, `src/Consultologist.UI/**` or its own file, and uploads
     to a second Static Web App only if that app's deployment token is configured
     (otherwise it builds and skips; its comment calls it inert). Whether the token is
     configured now was not checked. Its `workflow_dispatch` does nothing (its job's `if`
     admits only `push` and `pull_request`). A change under `src/Consultologist.UI/**`
     starts both Web deploys.
   - The dev engine's deploy is `workflow_dispatch` only.
   - `swa-staging-sweep.yml`: Mondays 09:00 UTC and `workflow_dispatch`; deletes stale
     preview environments. It deploys nothing but changes Azure.
   - `tests.yml`: `push` and `pull_request` to `main` and `m39-build`, and
     `workflow_dispatch`; builds and tests only (its `publish` is local, no upload).
   - No workflow here publishes a package or touches the content repositories, which
     publish from their own workflows.
4. **By hand.** The Web: yes, a dispatch of its workflow on `main` uploads to production.
   The engine: yes, a dispatch of `main_canada-east-ai-function.yml`; it carries no
   release tag, so the build stamps only the commit and job records fall back to it. The
   dev engine and the sweep can be dispatched; the admin app's dispatch is inert.
