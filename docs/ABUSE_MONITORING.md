# Abuse monitoring of the Foundry models

Background for deciding whether to apply to Microsoft for **modified abuse
monitoring** ([#1562](https://github.com/Consultologist/Consultologist-Blazor/issues/1562),
Milestone 24). This page holds what we
know and the to-do list. The issue tracks the same tasks. Our
settings and Microsoft's documentation were checked on **2026-11-30**, and again
on **2026-12-01** with tracing added. Either can change, so check them again
before applying.

**The product is still in development.** The owner confirmed on 2026-12-01 that
the live app holds no patient data, and that none will be used until the product
is released. Finish the [to-do list](#to-do-before-any-patient-data-is-used)
before then. It doesn't hold up development, or specVersion 31 while only
made-up data is used.

This repository is public. Keep legal advice, Microsoft's replies, application
details and anything about patients out of this page and the issue. Record
here only that a step is done.

## What it is

Once the product is released, consults will contain patient information.
Microsoft monitors the models for abuse.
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
| Foundry tracing | **On, and it records prompts and replies.** See [Tracing](#tracing). |
| Other Foundry logging | No Azure diagnostic settings on the Foundry resource or its project. |

These settings apply to the live app as well as to specVersion 31. No Azure
setting was changed while checking.

## Tracing

The Foundry project is connected to Application Insights, which
[turns on tracing for every agent in it](https://learn.microsoft.com/azure/foundry/observability/concepts/trace-data).
Dev and production share the project, so this covers both. The engine asking
Foundry not to store responses (`StoredOutputEnabled = false`) **doesn't stop
it**.

On 2026-12-01 we checked row counts, dates, field names and text lengths. No
text was read.

| What | Found |
|---|---|
| Dates | 2026-09-03 to 2026-11-30. The tables keep 90 days, so this can't show whether there was anything earlier. |
| Trace records | 8,633 in `AppGenAIContent` |
| With prompt text | 4,529, up to 49,507 characters |
| With reply text | 4,527, up to 53,775 characters |
| With tool-call arguments or results | 4,104 with arguments, 4,085 with results |
| Older table | `AppDependencies` also returned full-length prompts and replies, including for records after 2026-09-30. Microsoft says [only a short pointer stays there](https://learn.microsoft.com/azure/foundry/observability/how-to/traces-sensitive-content) from that date. We haven't found out why, so check **both** tables. |

These are trace records, not model calls: one call can make several.

**Decided (2026-12-01):** keep tracing connected during development, and
disconnect it before release. Disconnecting stops new traces, but
[doesn't delete old ones](https://learn.microsoft.com/azure/foundry/observability/concepts/trace-data#disable-tracing).

## Planned changes

**Decided (2026-12-01):**

- **Regional deployment:** move to regional `ProvisionedManaged` once the
  product and its software are final. The output contracts between the formats
  and the models are designed to be replaceable, so the model can change. On
  2026-12-01, Azure didn't list `ProvisionedManaged` for `gpt-5.6-sol` in Canada
  East or Canada Central, so this needs another model unless that changes. It
  wouldn't turn off abuse monitoring.
- **Model upgrades:** turn automatic upgrades off, but not yet.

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

## To do before any patient data is used

1. **Choose the final architecture**, including the model, region and
   `ProvisionedManaged` deployment. Check its availability, cost, quality,
   retirement date and monitoring terms. Test and approve its agents.
2. **Contact Microsoft** (not done yet) with the questions above, once
   everything works and the architecture is final. Update the questions to match
   it. The program is ending for newer models, so check the current rules when
   choosing the model.
3. **Get qualified privacy advice.** Cover the review of flagged text, how long
   it is kept, where text is processed, tracing, our agreements, and what
   clinicians and patients are told.
4. **Decide whether to apply** for modified abuse monitoring, and keep the
   reasons private. If we apply, **the owner submits** the form linked from
   [Microsoft's eligibility page](https://learn.microsoft.com/azure/foundry/responsible-ai/openai/limited-access#registration-for-modified-guardrails-and-or-abuse-monitoring),
   with no patient information in it.
5. **If approved, check the setting.** Do this for every resource that handles
   patient text, and again after any change of resource, subscription or model:

   ```bash
   az cognitiveservices account show -n <resource> -g <resource-group> \
     --query "properties.capabilities[?name=='ContentLogging']"
   ```

   The value should be `false`. An empty result (`[]`) means the storage is
   **not** turned off.
6. **If we aren't eligible, or are refused,** the owner chooses with the privacy
   advice: accept the standard terms with the right notices and agreements, use
   a model or host with suitable terms, or limit what is sent.
7. **Turn automatic model upgrades off** on every deployment that handles
   patient text. First check what happens when the pinned version retires. Set a
   reminder well before that date, and plan how to test and approve its
   replacement.
8. **Disconnect Foundry tracing** from every project that handles patient text.
   Check the connections on both the project and its Foundry resource. Then run
   a made-up consult, allow time for traces to arrive, and check that neither
   table has new records. Decide whether to keep or delete the old traces;
   deleting them can't be undone. Keep tracing off unless the privacy advice
   allows it.
9. **Check the final setup again** before release, including any other logging.
