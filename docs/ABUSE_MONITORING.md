# Abuse monitoring of the Foundry models

Background for deciding whether to apply to Microsoft for **modified abuse
monitoring** ([#1562](https://github.com/Consultologist/Consultologist-Blazor/issues/1562),
Milestone 24). The tasks are in the issue. This page holds what we know. Our
settings and Microsoft's documentation were both checked on **2026-11-30**, and
either can change, so check them again before applying.

This repository is public. Keep legal advice, Microsoft's replies, application
details and anything about patients out of this page and the issue. Record
here only that a step is done.

## What it is

Consults contain patient information. Microsoft monitors the models for abuse.
[Flagged prompts and replies](https://learn.microsoft.com/azure/foundry/openai/concepts/abuse-monitoring)
may be reviewed by automated systems and, in some cases, by authorized
Microsoft employees. Ordinary clinical text could be flagged by mistake, such as
a suicide risk assessment or an assault record.

Microsoft looks at how often harmful content is found, how severe it is and
whether it seems intentional. It normally lets a customer explain or fix a
problem first. Severe or repeated abuse can lead to access being suspended.

**With modified abuse monitoring,**
[the data storage and human review don't happen](https://learn.microsoft.com/azure/foundry/responsible-ai/openai/data-privacy).
It doesn't turn everything off:

- Automated review can still happen.
- Access can still be limited for severe or repeated abuse, and Microsoft may
  ask a customer to turn human review back on.
- The content filter doesn't change. Turning it partly or fully off needs a
  separate approval.

## Our current status

| What | Found |
|---|---|
| Application | None submitted (confirmed by the owner). Microsoft's standard monitoring applies. There is no separate "not approved" status. |
| `ContentLogging` | Not present on the Foundry resource. [Microsoft shows it, as `false`](https://learn.microsoft.com/azure/foundry/responsible-ai/openai/data-privacy#how-can-a-customer-verify-if-data-storage-for-abuse-monitoring-is-off), only when data storage for abuse monitoring is off. |
| Dev and production | They share the Foundry resource ([CONFIGURATION.md](CONFIGURATION.md)), so its monitoring setting covers both. |
| Model | Every agent definition pinned by `main` and `m39-build` uses `gpt-5.6-sol`. Its deployment runs version 2026-07-09. |
| Deployment type | `GlobalStandard`. Prompts and replies [may be processed in any Azure region](https://learn.microsoft.com/azure/foundry/foundry-models/concepts/deployment-types), including outside Canada. Stored data, including [the abuse-monitoring data store](https://learn.microsoft.com/azure/foundry/responsible-ai/openai/data-privacy), stays in the resource's Azure geography. |
| Automatic upgrades | On (`OnceNewDefaultVersionAvailable`). Azure can switch the deployment to a new default version. That could change its monitoring terms, and the model behind an approved agent version ([#1466](https://github.com/Consultologist/Consultologist-Blazor/issues/1466)). |
| Content filter | Microsoft's default (`Microsoft.DefaultV2`). |
| Stored responses | The engine asks Foundry not to store them (`StoredOutputEnabled = false`, on `main` and `m39-build`). This is separate from abuse monitoring and doesn't turn it off. |
| Foundry tracing and other logging | **Not checked.** |

This affects the live service, not only specVersion 31. No Azure setting was
changed while checking.

## Before applying

**We may not be eligible.** Modified abuse monitoring is
[only for customers and partners](https://learn.microsoft.com/azure/foundry/responsible-ai/openai/limited-access#registration-for-modified-guardrails-and-or-abuse-monitoring)
that a Microsoft account team manages, or that are in an eligible program. There
are further requirements.

**It is ending for newer models.**

- For models made available **on or after 1 November 2026**, it will stop being
  available, even for customers who are already approved.
- Microsoft hasn't announced the date. Customers get at least 30 days' notice
  for each model.
- Existing approvals keep working for earlier models.
- Microsoft's page doesn't say whether it still approves new requests for
  earlier models, or whether a new version of one counts as a new model.

## Questions for Microsoft

Ask these in writing:

1. Are we eligible? If not, which account team or program would make us
   eligible?
2. Can we still be newly approved for `gpt-5.6-sol`, and for how long would the
   approval apply?
3. Does a new version of the same model count as a new model? What replaces
   modified abuse monitoring for newer models?
4. How long is flagged text kept? Where is it stored, and where is it reviewed?
5. Does an approval cover the whole subscription or one resource? Does it
   include calls made through Foundry agents?
6. Would a separate Foundry resource for testing protect the live one if access
   were limited?

## Steps

1. **Get qualified privacy advice.** Cover the review of flagged text, how long
   it is kept, where text is processed, our agreements, and what clinicians and
   patients are told. Don't wait for specVersion 31 to start this.
2. **Ask Microsoft** the questions above.
3. **Decide whether to apply,** and keep the reasons private. If we apply, **the
   owner submits** the form linked from
   [Microsoft's eligibility page](https://learn.microsoft.com/azure/foundry/responsible-ai/openai/limited-access#registration-for-modified-guardrails-and-or-abuse-monitoring),
   with no patient information in it.
4. **Decide how model versions are upgraded.** Leave the setting as it is until
   then.
5. **Check Foundry tracing and other logging,** from the settings only. Don't
   open any patient's text.
6. **If approved, check the setting.** Do this for every resource that handles
   patient text, and again after any change of resource, subscription or model:

   ```bash
   az cognitiveservices account show -n <resource> -g <resource-group> \
     --query "properties.capabilities[?name=='ContentLogging']"
   ```

   The value should be `false`. An empty result (`[]`) means the storage is
   **not** turned off.
7. **If we aren't eligible, or are refused,** the owner chooses with the privacy
   advice: accept the standard terms with the right notices and agreements, use
   a model or host with suitable terms, or limit what is sent.

Settle this before specVersion 31 goes live.
