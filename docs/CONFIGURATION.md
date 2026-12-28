# Configuration Reference

Environment variables (Function App app settings) read by `Consultologist.Api`, and the
frontend's configuration keys. Inventoried from the code on 2026-07-10.

Note on naming: `__` (double underscore) is .NET's hierarchy separator, so
`Auth__Authority` surfaces as `Auth:Authority` to `IConfiguration`. Settings read
through `IConfiguration` accept either form; settings read directly via
`Environment.GetEnvironmentVariable` (the `AzureAI__*`, `AgentAttestation__*`, and
`WorkflowPackages__Default` groups) must use the exact `__` name.

## Environments (#490)

There are two engine deployments, and the difference that matters is **what may be
logged**:

| | **Production** | **Dev/test** |
|---|---|---|
| Function app | `canada-east-ai-function` | `canada-east-ai-function-dev` |
| App Insights / workspace | `canada-east-ai-function` (90-day) | `canada-east-ai-function-dev` → `canada-east-ai-function-dev-logs` (30-day) |
| Storage | `consult{host,jobrecs,text}caeast` (per-role) | `consultdevcaeast` (one account) |
| Identity | `canada-east-ai-function-uami` | `canada-east-ai-function-dev-uami` |
| `Diagnostics__LogPromptText` | **never set** (`OFF` at start) | `true` (`ON` at start) |
| Inputs | real referrals (PHI) | **fictional inputs only** |
| Email intake | on | **`EmailIntake__*` unset** — never polls the mailbox |
| Deploy | release-driven (`main_canada-east-ai-function.yml`) | manual `workflow_dispatch` (`dev_canada-east-ai-function.yml`) |

**The rule:** the dev app exists so `Diagnostics__LogPromptText=true` can append full
prompt/response text to telemetry for debugging. That text is clinical content, so
**only fictional inputs (e.g. `~/Projects/Consultologist/docs`) are ever sent to the
dev app** — never a real patient referral. Production never logs prompt text
(`[Diagnostics] Prompt text logging OFF` at every start; the dev app logs `ON`, naming
the risk). The dev app reuses production's shared AI/registry resources (Azure OpenAI,
Foundry, Doc Intelligence, the public registries) but has its own compute, storage, and
telemetry, so its verbose traces never mix with production's.

## Authentication (`Auth/BearerTokenValidator.cs`)

| Variable | Accepted values | Default | Required |
|---|---|---|---|
| `Auth__Authority` | Entra authority URL. Production uses `https://login.microsoftonline.com/common/v2.0` (since 2026-07-23, #132 — includes personal Microsoft accounts); `…/organizations/v2.0` restricts to work/school tenants; a tenanted `…/<tenant-id>/v2.0` locks sign-in to one tenant. Issuer validation adapts automatically: the validator accepts whatever the authority's OIDC metadata declares, including the `{tenantid}` template the `common`/`organizations` endpoints publish | — | yes (startup throws without it) |
| `Auth__Audience` | Expected token audience, e.g. `api://<client-id>` | — | yes |
| `Auth__RequiredScope` | Scope name callers must carry, e.g. `access_as_user` | none (scope check skipped) | no |

**App-only tokens are refused by name (#610).** Only delegated user tokens
enter: a token whose `idtyp` claim is `app`, or one carrying no delegated
scopes at all (`scp`/`scope`), is refused before the scope check —
RequiredScope set or not. App-only (client-credentials) tokens never carry
`scp`, so the no-scopes branch holds on its own; the `idtyp` branch is
defense in depth and fires only when the API registration requests the
optional claim. To request it (recorded on the production registration):

```bash
az ad app update --id b3866040-8bae-4c01-88ba-ecff646df451 \
  --set optionalClaims.accessToken='[{"name":"idtyp"}]'
```

Machine callers get a designed path or none: satellites present a delegated
`access_as_user` token for the signed-in clinician, never their own
identity — the pattern is `docs/SATELLITE_CALLERS.md` (#611); the Power
Automate connector below is its first instance.


### Multi-tenant sign-in (2026-07-18; personal accounts 2026-07-23)

Sign-in accepts any Microsoft Entra organizational tenant and, since #132,
personal Microsoft accounts. Three settings make that true, and only one of
them lives in this repo's deployment surface:

1. **`signInAudience` = `AzureADandPersonalMicrosoftAccount`** on **both**
   app registrations (the SPA and the API); `AzureADMultipleOrgs` is the
   work/school-only variant used 2026-07-18 → 2026-07-23. Portal: App
   registrations → *Authentication* → "Supported account types" (also
   visible in the registration's Manifest). Two MSA-specific constraints:
   Entra refuses the widening unless the registration's
   `api.requestedAccessTokenVersion` is `2` (the SPA registration had it
   unset and needed a Graph PATCH first), and identifier URIs must be the
   `api://<client-id>` form (already the case). The API being single-tenant
   is the classic failure: a foreign tenant has no service principal for it
   and sign-in dies with **AADSTS500011** ("resource principal not found") —
   a consent/provisioning problem, never a credential one.
2. **`api.knownClientApplications` = `[<spa-client-id>]`** on the **API**
   registration, so a foreign tenant consents to the SPA and the API in one
   combined prompt. Manifest-only — there is no portal blade for it. Do not
   confuse it with the *Expose an API* blade's "Authorized client
   applications" (`preAuthorizedApplications`), which *skips* consent rather
   than bundling it — the Power Automate connector legitimately uses that
   second mechanism since #542 (the sub-section below).
3. **`Auth__Authority`** on the Function App set to the `common` authority
   (table above), and the client's `AzureAd:Authority`
   (`src/Consultologist.Web/wwwroot/appsettings.json`) set to
   `https://login.microsoftonline.com/common` — MSAL takes the authority
   without `/v2.0`; the API's OIDC-metadata URL takes it with. Locally the
   Function value comes from `local.settings.json` (gitignored).

What a foreign tenant still needs: consent. Where user consent is allowed,
the first sign-in shows the combined prompt and provisions both service
principals; tenants that gate consent need their admin to visit
`https://login.microsoftonline.com/<their-tenant-id>/adminconsent?client_id=<spa-client-id>`.
Personal Microsoft accounts have no tenant admin — the user always consents
for themselves, which is exactly why this path exists as the fallback for
users whose IT departments block consent (#132).

CSP note: MSA sign-in can bounce through `login.live.com`, but only via
top-level navigation (redirect login mode), which CSP does not restrict —
`staticwebapp.config.json` needs no new origins. Token endpoints and silent
renewal stay on `login.microsoftonline.com`, already in `connect-src`.

Credential posture is unchanged by any of this: the SPA is a public client
(authorization code + PKCE — client secrets/certificates are never used and
none exist), and the API only validates incoming tokens, reaching storage via
the user-assigned managed identity. Neither registration carries a
credential, so there is nothing to expire or rotate.

A first sign-in from a foreign tenant creates an app account like any other,
and it lands **`Pending`** (since #191) — the activation flip in the
`AppUsers` table is the admission control for self-provisioned sign-ups (see
"Account Statuses and Activation" in `docs/ACCOUNTS.md` for the runbook).

### The Power Automate connector (forms intake, #542)

The first instance of the satellite caller pattern
(`docs/SATELLITE_CALLERS.md`, #611). The forms door's flows authenticate
through the *HTTP with Microsoft Entra ID* connector, which sends the same
delegated `access_as_user` bearer the SPA does — so the API resolves the flow owner's own account
and stores nothing. Three operator steps make that work, **once per
tenant, never per location** (done 2026-08-28 for `consultologist.ai`;
the fenced `az` block with verification and reversal is the spike
record's § 2.5, `docs/customizable-workflow/forms-intake-spike.md`):

1. **Create the connector's service principal** — the connector client
   (`d2ebd3a9-1ada-4480-8b2d-eac162716601`,
   *PowerPlatform-webcontentsv2-Connector*) has none in a tenant until
   one is created; without it the connection fails `AADSTS650057`.
2. **Grant it the API's delegated `access_as_user` scope** — a
   tenant-wide `oauth2PermissionGrant`, so no clinician is ever
   prompted for consent.
3. **Preauthorize it on the API registration** — an entry in
   `api.preAuthorizedApplications`, **merged with the existing entries
   (the SPA), never replacing them**: a PATCH that overwrites the array
   would silently break every SPA sign-in.

Verify with `az ad sp show`, the `oauth2PermissionGrants` filter, and
`az ad app show --query api.preAuthorizedApplications[].appId` listing
both apps; reverse with `az ad sp delete` (which drops the grant) and a
PATCH omitting the entry. One API registration serves every location
(#515), so a second location changes only the connection's Base
Resource URL — the clinician-facing side of all this is
`docs/customizable-workflow/forms-intake.md`.

## CORS (`FunctionCors.cs`, #612)

| Variable | Accepted values | Default | Required |
|---|---|---|---|
| `Cors__AllowedOrigins` | Extra browser origins, semicolon-separated (comma/whitespace tolerated), e.g. `https://satellite.example;https://panel.example` — read via `Environment.GetEnvironmentVariable`, so the exact `__` name | none (compiled baseline only) | no |

The compiled baseline (the production SPA origins and the localhost
ports) is always present: the setting **extends** it, never replaces it —
a missing setting changes nothing, and no setting can remove a compiled
origin (the LinkedIn redirect-back derivation stays stable). The value is
read once per process, which is when the platform re-reads anyway:
changing an app setting restarts the workers, so **admitting a
satellite's origin is a setting change, not a deploy**.

**CSP is the twin gate.** An origin the *SPA* fetches from must also join
`connect-src` in `staticwebapp.config.json` — the browser blocks a host
that is not listed, silently. A satellite calling the API **from its own
page** needs only CORS here; only content the SPA itself loads needs the
CSP row. Host-level CORS stays deliberately disabled
(`host.functionHttpApiCors.disabled.json`); the code is the policy.

## On-Behalf-Of (`Auth/OnBehalfOfTokenClient.cs`, #615)

The engine reaches outward as the user: an incoming delegated
`access_as_user` bearer is exchanged for a downstream Graph token, bounded
by consented delegated scopes. No new settings — the exchange reuses
`Auth__Audience` (the client id) and `AZURE_CLIENT_ID` (the user-assigned
managed identity the client assertion is minted from).

**The credential is a federated identity credential, never a secret.** The
API registration holds no password and no certificate; it trusts the
function app's user-assigned managed identity via workload identity
federation, so there is nothing to rotate or leak. The operator recipe
(recorded on the production registration, #615):

```bash
APPOBJ=$(az ad app show --id b3866040-8bae-4c01-88ba-ecff646df451 --query id -o tsv)
UAMI_PRINCIPAL=$(az identity show -g consultologist_group -n canada-east-ai-function-uami --query principalId -o tsv)
TENANT=$(az account show --query tenantId -o tsv)
az rest --method POST --url "https://graph.microsoft.com/v1.0/applications/$APPOBJ/federatedIdentityCredentials" \
  --body "{\"name\":\"obo-uami-fic\",\"issuer\":\"https://login.microsoftonline.com/$TENANT/v2.0\",\"subject\":\"$UAMI_PRINCIPAL\",\"audiences\":[\"api://AzureADTokenExchange\"]}"
```

Verify by listing `federatedIdentityCredentials`; reverse with a DELETE of
the credential by id.

**Rules, stated**: exchanged tokens are per-request, in memory only, never
persisted and never logged (logs carry refusal words, scopes and statuses).
The exchange is tenanted — the caller's own `tid`, never `/common` — and
**organisation accounts only**: OBO does not exist for consumer Microsoft
accounts, so every OBO-powered capability is refused for a personal account
by name (`personal-account`) and the UI says so up front.

**Consent is incremental, per capability**: Graph `User.Read` is declared
from the start; `Files.Read` was added and admin-consented for #615's
OneDrive-link document retrieval. Each future capability adds and consents
its own scope, with the account-facing description shipped beside it.

## LinkedIn identity linking (`Auth/LinkedInLink*`, #133)

LinkedIn is a **verification signal**, never a credential: the Connect
LinkedIn flow on the Profile page proves the signed-in user controls a real
LinkedIn identity and stores it (with name/email/picture claims) on the app
account as an input to the manual activation decision. Only the id_token is
consumed — the flow never calls LinkedIn APIs on the user's behalf.

| Variable | Accepted values | Default | Required |
|---|---|---|---|
| `LinkedIn__ClientId` | Client ID of the LinkedIn Developer app (Sign In with LinkedIn using OpenID Connect product) | — | yes (Start endpoint and validator throw without it) |
| `LinkedIn__ClientSecret` | The LinkedIn app's client secret — a genuine secret app setting (no managed-identity equivalent exists) | — | yes (token exchange throws without it) |
| `LinkedIn__RedirectUri` | The callback URL, byte-for-byte equal to one registered in the LinkedIn app. Production: `https://east.ca.api.consultologist.ai/api/Account/LinkedIn/Callback`; local: `http://localhost:7071/api/Account/LinkedIn/Callback` | — | yes |
| `LinkedIn__StateTtlMinutes` | Minutes an OAuth state stays valid | `10` | no |
| `LinkedIn__ApiVersion` | `LinkedIn-Version` header for the Verified on LinkedIn `verificationReport` call (see LinkedIn's release notes for the current value) | `202510` | no |
| `LinkedInStateStorage__TableServiceUri` | Table service URI for the single-use `LinkedInLinkStates` table; chains to `AccountStorage` when unset (the usual case) | falls through to `AccountStorage` | no |

The authorize request asks for `openid profile email r_verify` — the last
scope comes from the **Verified on LinkedIn** product attached to the
LinkedIn app and lets the callback fetch the member's verification
categories (IDENTITY/WORKPLACE), stored on the link. The fetch is
best-effort: on the **Development tier** LinkedIn returns 403 for members
who are not admins of the developer app, so linking still succeeds and the
categories simply stay empty. Apply for the **Lite tier** before external
users if their categories should populate.

State rows are single-use (ETag-conditioned delete — a replayed callback
gets a 400) and expire after the TTL; Azure Tables has no native TTL, so
abandoned rows are deleted opportunistically when touched and are otherwise
harmless. The callback's redirect-back origin is captured at Start from the
browser's `Origin` header validated against the CORS allow-list — never
from a client-supplied value.

## Epic identity linking (`Auth/EpicIdTokenValidator.cs`, `AccountEpic.cs`, #654)

The clinician's Epic identity is bound as proof of Epic-account control,
from the SMART panel (a satellite): the panel does the SMART launch,
holds the id_token, and POSTs it to `Account/Epic/Link` under the
clinician's own Entra `access_as_user` bearer. The engine validates the
id_token and binds `epic` to the Entra-resolved account. Like LinkedIn,
Epic is **never a sign-in credential**; **unlike** LinkedIn it is **not
an activation signal** — it proves Epic control, a different bar than the
eligibility gate (the LinkedIn link / operator flip, #191).

| Variable | Accepted values | Default | Required |
|---|---|---|---|
| `Epic__ClientId` | The audience an Epic id_token must carry — our registered Epic app's client id (the non-production id in the sandbox) | — | yes (to accept Epic links) |
| `Epic__AllowedIssuers` | Semicolon-separated Epic issuers to trust. Epic's issuer is **per-installation** (each health system its own), so this is the onboarded-organisation allowlist; the sandbox issuer is `https://fhir.epic.com/interconnect-fhir-oauth/oauth2` | — | yes (to accept Epic links) |

No client secret: the panel is a public client (PKCE). The allowlist is
load-bearing security — the engine fetches an issuer's OIDC metadata/JWKS
**only** for a listed issuer, so a forged token cannot steer key
resolution elsewhere. A health system is onboarded by adding its issuer
here; production readiness also needs an https panel origin (the #190
sequencing).

## Cerner (Oracle Health) identity linking (`Auth/CernerIdTokenValidator.cs`, `AccountCerner.cs`, #662)

The Epic linking above generalized to a second EHR: same SMART on FHIR
flow, same shared validator (`SmartIdTokenValidator` — Epic and Cerner are
its two config prefixes), the panel POSTs the id_token to
`Account/Cerner/Link`, and `cerner` binds exactly as `epic` does —
**never a sign-in credential, never an activation signal**, proof of
control only.

| Variable | Accepted values | Default | Required |
|---|---|---|---|
| `Cerner__ClientId` | The audience a Cerner id_token must carry — our registered Oracle Health app's client id (the sandbox/non-production id from the code Console) | — | yes (to accept Cerner links) |
| `Cerner__AllowedIssuers` | Semicolon-separated Cerner issuers to trust. Cerner's issuer is **per-tenant** (`https://authorization.cerner.com/tenants/{id}/oidc/idsps/{id}/`), so this is the onboarded-tenant allowlist; the public sandbox tenant is `ec2458f2-1e24-41c8-b71b-0e701af7583d` (confirm the exact issuer from that sandbox's `.well-known/openid-configuration`) | — | yes (to accept Cerner links) |

Same posture as Epic: public PKCE client (no secret), the allowlist is
load-bearing (the engine fetches an issuer's JWKS only when it is listed),
and a tenant is onboarded by adding its issuer here. Production also needs
Cerner certification + per-customer tenant enablement (the code.cerner.com
path) — the same org-gating as Epic.

## Microsoft Marketplace activation (`Marketplace/*`, `AccountMarketplace.cs`, #669)

The commercial-marketplace SaaS offer as an **additional, org-only** activation
door beside LinkedIn (`docs/MARKETPLACE_ACTIVATION_SPIKE.md`). The offer's landing
URL points at the SPA `/subscription` page; it signs the clinician in with Entra and
POSTs the marketplace token to `Account/Marketplace/Resolve`, which resolves +
activates the subscription (SaaS Fulfillment API v2) and ties it to the account —
tying it activates the account, since `microsoft-marketplace` is an activating
provider. `Account/Marketplace/Webhook` maps the subscription lifecycle to status
(Subscribe/Reinstate → Active, Suspend → Unverified, Unsubscribe → unlink), after
validating the marketplace Entra JWT **and** confirming the operation via Get-Operation.

The server-to-server Fulfillment token is client-credentials to
`20e940b3-4c77-4b0b-9a53-9e16a1b010a7/.default`. The identity-only default is
**workload identity federation** — a federated credential on the marketplace app
registration trusting the function app's user-assigned managed identity (the
`OnBehalfOfTokenClient` mechanics). WIF is not documented as a Marketplace-supported
path; if the Fulfillment API rejects it, set `Marketplace__ClientSecret` to fall back
to the documented client-secret grant (the `LinkedIn__ClientSecret` precedent).

| Variable | Accepted values | Default | Required |
|---|---|---|---|
| `Marketplace__ClientId` | Client id of the S2S app registration whose token calls the Fulfillment API (the offer's Technical Configuration pins this app) | — | yes (to call Fulfillment) |
| `Marketplace__TenantId` | The tenant the S2S client-credentials token is issued from (the S2S app's own tenant) | — | yes |
| `Marketplace__Authority` | The authority whose OIDC metadata validates the webhook's Entra JWT, e.g. `https://login.microsoftonline.com/<tenant>/v2.0` | — | yes (to accept webhook calls) |
| `Marketplace__WebhookAudience` | The audience the webhook JWT must carry — the registered app id Microsoft stamps (`api://<id>` or the bare id) | — | yes (to accept webhook calls) |
| `Marketplace__ClientSecret` | A genuine secret **fallback** used only if WIF is rejected by the Fulfillment API; when set, the token client uses the client-secret grant instead of WIF | — | no (WIF is the default) |

Phase A (this build) is exercised against dummy payloads; the live preview purchase →
resolve → activate → webhook loop and go-live are Phase B, gated on Partner Center
account verification + Tax Profile + Payout Account. No engine hosting change.

## Stripe subscription activation (`Stripe/*`, `AccountStripe.cs`, #725)

The paid **personal-account** activation door beside LinkedIn (free) and the
marketplace (org) — `docs/PERSONAL_ACTIVATION_SPIKE.md`. It uses **Stripe Managed
Payments** (Stripe as merchant of record — Stripe remits tax and owns disputes).
`Account/Stripe/Checkout` returns a hosted Checkout Session URL under the caller's
Entra bearer, carrying `appUserId` as `client_reference_id`. `Account/Stripe/Webhook`
verifies the `Stripe-Signature` HMAC over the raw body, then ties the subscription on
`checkout.session.completed` (which activates the account, since `stripe` is an
activating provider) and maps `customer.subscription.*` to status — `active` → Active,
`past_due`/`unpaid` → Unverified, `canceled`/`deleted` → unlink — refetching the
subscription as the source of truth before acting. Stripe is a billing signal, never a
bearer credential (#610); hosted checkout keeps card data off us; only billing
identity, never PHI, reaches Stripe.

The API key and webhook signing secret are genuine secrets with no managed-identity
equivalent (the `LinkedIn__ClientSecret` precedent). The door is **inert** until the
secret key **and** price are set: `Account/Me` reports `StripeAvailable=false` and the
Profile hides the Subscribe path.

| Variable | Accepted values | Default | Required |
|---|---|---|---|
| `Stripe__SecretApiKey` | The Stripe secret API key (`sk_test_…` in test mode, `sk_live_…` live) used as the Bearer on server-side Stripe calls — a **genuine secret** | — | yes (the door is inert without it) |
| `Stripe__WebhookSigningSecret` | The webhook endpoint's signing secret (`whsec_…`) the `Stripe-Signature` HMAC is verified against — a **genuine secret** | — | yes (to accept webhook calls) |
| `Stripe__PriceId` | The subscription price the Checkout Session bills (`price_…`) | — | yes (the door is inert without it) |

Phase A (this build) is exercised against dummy payloads and a stub HTTP handler; going
live is provisioning-only (no engine hosting change): create the Stripe product/price,
enable **Managed Payments** (confirm the offer clears Stripe's eligibility — checkout
method, business model, geography, product type — or a transaction falls back to standard
Stripe, where *we* would be merchant of record), set the three settings (test mode first),
register the webhook endpoint, then a test-mode Checkout → `checkout.session.completed`
flips a `Pending` account to `Active`.

## Email consult intake (`Email/*`, #158)

Submit consults by email: a timer polls the dedicated shared mailbox via
Microsoft Graph (the managed identity's `Mail.ReadWrite`/`Mail.Send` roles
are restricted to that one mailbox by an Exchange application access policy
— see `docs/ACCOUNTS.md`), matches the sender to a registered account,
starts a normal consult job from the email body and any `.txt`/`.md`
attachments (`source: email`), and replies on completion with a no-PHI
`/history/{jobId}` deep link.

Attachments fill the pinned package's declared inputs (#210): a
filename stem claims the input it names (outranking the body for it),
the body takes `consult_draft` if still free, and one leftover file
fills one leftover input. Caps are code constants, not settings — 256 KB
per body, and since #237 10 MB per attachment with 20 MB across all of
them, matching the app door.

Email no longer reads attachments (#237): their bytes go to the job
start and the parser reads them there, so there is no list of accepted
types here — whatever the parser reads, email accepts. A file the parser
cannot read, one over the cap, an assignment too ambiguous to make
without guessing, or an attachment sent to a package that declares no
inputs, all reject the message with the `rejected-attachments` claim
outcome, and the reply names which of those it was.

| Variable | Accepted values | Default | Required |
|---|---|---|---|
| `EmailIntake__MailboxAddress` | The intake mailbox (`consults@consultologist.ai`). **Unset = intake off**: the poller no-ops quietly (local dev, CI) | — | prod only |
| `EmailIntakePollSchedule` | NCRONTAB expression for the poll timer (`0 */2 * * * *`). **Deliberately flat-named**: `%…%` timer binding expressions resolve literal config keys, and the environment provider normalizes `__` names to `:` form, so a grouped name can never resolve there. When unset, only `EmailIntakePoll` fails indexing and is disabled — the rest of the host runs. Locally in `local.settings.json` (gitignored) | — | yes wherever the poller should run |
| `EmailIntake__AppBaseUrl` | SPA origin for reply deep links (`https://app.consultologist.ai`) — the server cannot derive it | — | prod only (replies skipped with a warning when unset) |
| `Public__ApiHost` | The canonical public host of this deployment (`east.ca.api.consultologist.ai`) — the data-residency statement every job record carries as `apiHost` (#514), attested on `Public/Engine`. Configuration, not the request's authority: both hostnames serve one app, and the record must say one name per region. The server cannot derive it | — | prod (unset = every record says *not recorded*, never a fallback to the Azure name) |
| `EmailIntake__MaxMessagesPerPoll` | Per-tick message cap; excess waits for the next tick | `25` | no |
| `EmailIntakeStorage__TableServiceUri` | Table endpoint for the `EmailIntakeProcessed` claim table; chains to `AccountStorage` when unset (the usual case) | falls through to `AccountStorage` | no |

**The host name of a region** (#515) mirrors the Azure region name, and
nothing else: `<direction><digit?>.<country>.api.consultologist.ai`, the
digit present only where Azure's own name has one — `canadaeast` →
`east.ca.api.consultologist.ai`, `eastus` → `east.us.api.consultologist.ai`,
`eastus2` → `east2.us.api.consultologist.ai`, `westus3` →
`west3.us.api.consultologist.ai`. Azure's unnumbered first site is not
`1`. A name is permanent once a record carries it, so it is minted from
this rule before a region's first run, set as that app's `Public__ApiHost`,
bound to the app as a custom hostname (CNAME to the app's own
`azurewebsites.net` name), and listed in the client's `Locations` and
`connect-src`.

Posture, in brief:

- **Authentication floor**: authenticated intra-tenant submission
  (`X-MS-Exchange-Organization-AuthAs: Internal` — unforgeable from outside;
  EOP strips that header family from external mail, and intra-tenant mail
  carries no SPF/DKIM/DMARC stamps at all), OR the first
  `Authentication-Results` header (our Exchange hop's) showing `dmarc=pass`.
  SPF and DKIM passes alone are not accepted, and neither is
  `dmarc=bestguesspass`: a sender domain with no DMARC record cannot use email
  intake.
- **Sender gate**: the From address must match **exactly one** account and
  it must be `Active` — emails come from token claims and are not unique,
  so ambiguity is a rejection, never a guess. (A partition scan today; an
  `EmailIndex` table is the follow-up if account counts grow.)
- **Silent rejection**: unmatched, inactive, unauthenticated, or empty
  messages are moved to `Inbox/Rejected` and logged — no bounce, no
  backscatter. Accepted messages move to `Inbox/Processed`.
- **PHI at rest**: the mailbox holds referral emails, so an Exchange
  retention policy is applied (#201, 2026-07-25): the "Consults Intake
  Retention" policy with one default **permanently-delete** tag,
  "Consults Intake 1-Day Delete", covering every folder (Inbox,
  Processed, Rejected, Sent). The tag's age is **1 day** since
  2026-12-23; it was 30 days before. Exchange applies tags to a mailbox
  about once in seven days, so a message stays **one to eight days**.
  Single item recovery is **off** on this mailbox and its deleted-item
  period is **0**, so a deleted message leaves no copy an administrator
  can recover; with the defaults (on, 14 days) it would stay 14 days
  longer. The mailbox must carry no litigation, in-place or retention
  hold: a hold keeps everything whatever the tag says. The job record
  is the canonical copy of accepted drafts; mailbox copies exist only
  for a short debugging window. Managed via ExchangeOnlineManagement
  PowerShell. To verify:
  `Get-Mailbox consults@… | fl RetentionPolicy,SingleItemRecoveryEnabled,RetainDeletedItemsFor,LitigationHoldEnabled,InPlaceHolds,RetentionHoldEnabled`.
  To check a folder for leftover mail, read `VisibleItemsInFolder` from
  `Get-MailboxFolderStatistics`, not `ItemsInFolder`: the Inbox keeps a
  few hidden items of its own (view settings, rule data, the retention
  assistant's state) that are not mail and that retention never removes.
- **Exactly-once**: a claim row (`EmailIntakeProcessed`, keyed by
  internetMessageId) is written atomically BEFORE the job starts — a
  message can never start two jobs; a crash between claim and start drops
  that message with a warning (at-most-once by design for PHI jobs).
- **Replies carry no PHI**: fixed subjects, boilerplate + deep link only;
  the inbound subject is never echoed.
- **The mailbox also sends delivery-address confirmation codes (#486)**:
  `POST Account/DeliveryAddress` answers 503 `delivery-not-configured`
  while `EmailIntake__MailboxAddress` is unset. The reply itself is sent to
  the account's verified `delivery.address` for every app-submitted job
  unless the account chose not to be emailed (`delivery.emailPdf`, #518;
  `docs/ASYNC_DELIVERY.md` §4); the three address keys (`delivery.address`,
  `delivery.addressPending`, `delivery.addressVerifiedBy`) are reserved and
  refused by the generic settings routes. An organisation's sign-in may set
  the address without a code (#517); that path needs no mailbox.

## Azure AI Foundry agent (`Agents/AgentSectionGenerator.cs`)

| Variable | Accepted values | Default | Required |
|---|---|---|---|
| `AzureAI__Endpoint` | Foundry project endpoint, e.g. `https://<resource>.services.ai.azure.com/api/projects/<project>` | — | yes (agent calls throw without it) |
| `AzureAI__ApiVersion` | Foundry agents API version | `v1` | no |
| `AzureAI__NetworkTimeoutSeconds` | Non-negative integer (seconds) | `270` | no |
| `AzureAI__MaxRetries` | Non-negative integer (SDK-internal retries per call; durable retries stack on top) | `0` | no |
| `AZURE_CLIENT_ID` | Client id (GUID) of the user-assigned managed identity | — | yes when running in Azure (detected via `WEBSITE_INSTANCE_ID`) |

**Custom output shapes (#760, retired as a per-schema agent by #1003).** A package may
declare a user-defined output shape (`customSchemas` at package-format v22–24; a
package-local format at v25). Since v25 B4 the engine runs every such node on the formats
catalogue's one generic agent (`producers.custom` in `agents/formats.json`, `custom-json`):
the catalogue's trailer sentence and the package's schema go into the prompt, the reply is
parsed and validated by the engine against that schema, and the node's `onInvalid` decides
what an invalid reply does. No agent is created at run time, no `CustomAgents__Model`
setting exists, and the managed identity needs no agent-create permission. See
[package-format-v25-design.md § 3.4](customizable-workflow/package-format-v25-design.md).

Agent name/version pins are **not** app settings: they live in the bundled,
git-tracked output-contract catalog (`agents/output-contracts.json`), keyed by output
contract id (`text` = prose default, `concept-list` = structured concepts, schema at
`agents/schemas/concept-list.json`). Selection is catalog-driven per node; every
entry's agent version is recorded in per-job provenance (`agentVersions` map). The
former `AzureAI__AgentName`/`AgentVersion`/`ConceptAgentName`/`ConceptAgentVersion`
settings are retired — delete them from the Function App.

## Agent attestation (`Agents/AgentAttestationService.cs`)

| Variable | Accepted values | Default | Required |
|---|---|---|---|
| `AgentAttestation__Enforce` | `true` (case-insensitive) = drift fails host startup; any other value = drift logs an error only. Since #16 the production baseline is the registry's published definition (CI-only channel); the submodule-pinned copy (`external/consultologist-agents/agents`, bundled into the build output) is the baseline only in local dev | warn-only | no |
| `TextRetentionSweepSchedule` | NCRONTAB for the retention sweep (#368), e.g. `0 0 3 * * *` (daily 03:00 UTC). Flat name — a `%…%` binding cannot resolve a `__` key. Since #558 the same run also cleans the counters: rate-limit windows and usage days older than 92 days (the read clamp), and expired LinkedIn link states. Unset: the sweep function is disabled, **no text is ever deleted** and no counter is cleaned | unset — set it in every environment that holds real jobs | yes, in production |
| `TextRetention__Days` | The **default** retention: days after a job completes (or fails, or is cancelled) before its produced text — the assembled documents, sections and extracted concepts — is deleted from the record, the Durable orchestration history and the streamed-event rows. Since #548 an account may choose its own clocks (`retention.outputDays` / `retention.inputDays`, 1..30); this governs accounts that chose nothing, and the sweep clamps every clock to 30. The inputs clock also deletes held form responses (#539) from their `submittedAtUtc`. Provenance stays. The policy: PHI at rest for this long and no longer | 7 | no |
| `Terminology__InfoUrl` | The terminology server's attestation endpoint (`https://mcp.snomed.consultologist.ai/api/Public/Terminology`, #403). Read once per cache window; the edition and the server build it reports are stamped on every job record. Unset: nothing is recorded | unset (nothing recorded) | no |
| `Terminology__CacheMinutes` | How long one answer serves; an outage keeps the last answer | 60 | no |
| `Operators__AppUserIds` | Comma/space-separated AppUserIds allowed to call operator surfaces (`GET /api/Operator/PinHealth`, #384; `GET /api/Operator/Usage` and the /operators panel, #553; `POST /api/Operator/Accounts/{id}/Close` — the one mutating surface, #559, Disabled accounts only). Not a role: an ordinary account, listed here. Matched exactly | nobody | no |
| `Operators__AlertAddress` | #1505 (specVersion 31, part 09 § 3.9, D14): the address operator alerts and the weekly summary are mailed to, from the intake mailbox (`EmailIntake__MailboxAddress`). Alerts: a failed 31 job (a time-out and an engine fault included), a job's 429 waits passing 5 minutes in all, a job reaching 80% of its `ConsultGeneration__JobMinutes`, a delivery marked `failed`, and (#1508) a refused 31 publish (the package's name and the number of refusals). Each mail holds the kind, the job's id, a row key and a count, never text; a `job-failed` the model service ended also holds that failure's kind, its HTTP status and a link to the kind's section of [`docs/model-service-errors.md`](model-service-errors.md) (#1556 ruling 3). Unset, or the mailbox unset: each alert is only logged (`Operator alert. Kind=…`, a warning). Production sends to the shared mailbox `support@consultologist.ai`, never to the intake mailbox. A person answering from that mailbox sends **on behalf of** it, so the reply names who answered; Send As is granted to no one | unset (logged only) | no |
| `OperatorWeeklySummarySchedule` | #1505 (D14): NCRONTAB for the operator's weekly summary, e.g. `0 0 7 * * 1` (Mondays 07:00 UTC): the week's jobs (from the job index, every account), failures, p50 and p90 duration; the largest record sealed in the week (#1508: bytes and rows, from the job index; `none` for no sealed 31 job, `not measured` for a record sealed before sizes were written) and the outstanding migration hand edits (#1507). Flat name — a `%…%` binding cannot resolve a `__` key. Unset: the function is disabled. Mailed as alerts are | unset (off) | no |
| `AgentAttestation__ManifestDirectory` | Directory holding the attested agent YAMLs and `output-contracts.json` (replaces the former `AgentAttestation__ManifestPath`) | `agents/` under the app base directory (populated at build from the `external/consultologist-agents` submodule) | no |

Every output-contract catalog entry is attested: the deployed agent against its git
manifest (`{agent-name}.yaml`, including the `text.format` block — type/name/strict
and canonical-JSON schema comparison), plus the catalog↔manifest schema cross-check
(a catalog entry whose declared schema differs from its agent manifest's is a
startup failure under enforce).

Transient check failures (Foundry unreachable) only warn, even in enforce mode —
only proven disagreement is fatal. A catalog entry with no git manifest is proven
disagreement, not transient.

## Workflow packages (`Workflow/WorkflowPackageStore.cs`, `Workflow/WorkflowPackages.cs`)

| Variable | Accepted values | Default | Required |
|---|---|---|---|
| `WorkflowPackages__BlobServiceUri` | Blob service URI of the **private** registry (acct-* forks, containers `org-account-packages` / `personal-account-packages` chosen by `AccountKind`, #602) — enables Entra ID auth via the managed identity (reading needs Storage Blob Data Reader; the in-app editor's publish endpoint needs Storage Blob Data **Contributor**). Override — derived from `Storage__Region` when unset (#596; the records account). **Dev (#1508, part 09 § 2.2):** points at `consultdevcaeast` on `canada-east-ai-function-dev`, where 31 versions are published (each under an `acct-…` name; the Contributor role above covers the 31 writer, its lease blob `{name}/{version}.lease` included) | none (derives, then falls back to connection string) | recommended in Azure |
| `WorkflowPackages__PublicBlobServiceUri` | Blob service URI of the **public** registry (repo-owned packages; anonymous read, no credential). Override — derived from `Storage__Region` when unset (#596; `https://consultpubcaeast.blob.core.windows.net`). Neither set → repo-owned packages resolve from the union of the two private containers AND the output-contract catalog loads from the bundled `agents/` directory (local dev). **Dev (#1508, part 09 § 2.2):** points at containers in `consultdevcaeast`, filled with copies of the catalogues from the release tags production uses, so production's registry never sees a 31 package; how it is filled: [registry operations](customizable-workflow/registry-operations.md), "specVersion 31" | none | yes in Azure since #92 (the region setting satisfies it) |
| `WorkflowPackages__PreviewSpecVersions` | #1503, #1508, #1571 (part 09 § 2.1): lists nothing in this build. The compiled-in lists admit 5–31, so the app publishes, imports, describes, loads and runs 31 packages with no setting, and `Public/Engine` attests `PreviewSpecVersions` as `[]`. This build has no preview versions, so any value stops the host and names it: *"WorkflowPackages__PreviewSpecVersions lists '31', which this build already admits; this build has no preview versions, so remove the setting."*, *"WorkflowPackages__PreviewSpecVersions lists '32', which this build doesn't implement; this build has no preview versions, so remove the setting."*, and for an entry that is not an integer *"WorkflowPackages__PreviewSpecVersions lists 'x', which is not a spec version; this build has no preview versions, so remove the setting."* Remove it as part of the deployment that turns 31 on ([the engine at specVersion 31](customizable-workflow/engine-v31.md), "Releasing 31 (#1571)"). Every 31 setting and behaviour: the same page | unset (the only value this build starts with) | no; set it nowhere |
| `OutputContracts__Pin` | Catalog registry ref: `output-contracts@latest` or `output-contracts@vYYYY.MM.N` — the version loaded at startup and stamped into job records as `catalogRef` (#93). Activating a new catalog = publish + bump the concrete pin + restart; production pins explicitly (set 2026-07-23) so catalog releases never activate implicitly | `output-contracts@latest` | no |
| `Formats__Pin` | v25 (B2 #1001) formats catalogue ref: `formats@latest` or `formats@vYYYY.MM.N` — the version loaded at startup (fail loud, like the contracts) and, from the bump, stamped into a package's `publish.json` as `formatsRef` so the package runs against its own version. Activating a new catalogue = publish (the agents repo) + bump the concrete pin + restart. Since #1006 the version the engine ran under is written into every record as `formatsRef`; production pins the concrete version explicitly (`formats@v2026.10.2` from engine v2026.10.3, the `OutputContracts__Pin` convention) | `formats@latest` | no |

`GET /api/Public/Chain` (#95) is anonymous with open CORS and requires only `WorkflowPackages__PublicBlobServiceUri`; it 503s when the public registry is unconfigured.
| `WorkflowPackages__ConnectionStringName` | *Name of another setting* holding a storage connection string (local-dev fallback path) | `AzureWebJobsStorage` | no |
| `WorkflowPackages__Default` | Package ref: `name@vYYYY.MM.N` or `name@latest` | `general@latest` | no |

## Document extraction (`Documents/DocumentExtraction.cs`, #241)

| Variable | Accepted values | Default | Required |
|---|---|---|---|
| `DocumentExtraction__MaxConcurrentParses` | A positive integer: how many documents this worker parses at once. Anything unparseable or ≤ 0 falls back to the default | `4` | no |

Four because the Function App runs on Linux Flex Consumption at **2048 MB,
which is one CPU core**. Past a handful of concurrent parses there is no
throughput to gain and only memory to lose, and four still finish inside the
20-second parse timeout where the platform's default of 16 concurrent HTTP
requests would not. A parse retains 10–15 MB for documents we accept
(measured against PdfPig 0.1.15; cost tracks pages and extracted text, not
file size).

**Set it to `1` to watch the gate fire.** With one slot, two simultaneous
uploads race for it and the loser gets `503` with *"We are reading several
documents right now. Nothing is wrong with this one — try again in a
moment."* At the default of 4 the gate is invisible to a single operator,
which is intended — so `1` is the only practical way to see the refusal path
in production. No deploy is needed either way; remove the setting afterwards.

```azurecli
az functionapp config appsettings set --name <APP_NAME> --resource-group <RESOURCE_GROUP> \
    --settings DocumentExtraction__MaxConcurrentParses=1
# and to restore the default:
az functionapp config appsettings delete --name <APP_NAME> --resource-group <RESOURCE_GROUP> \
    --setting-names DocumentExtraction__MaxConcurrentParses
```

Note what this does **not** bound: the request body is buffered before the
gate, so upload memory is bounded by platform concurrency rather than by this
number, and one crafted file can still allocate its own worst case. See
`docs/DOCUMENT_INPUT.md` § 9.

### OCR for image-only PDFs (`Documents/AzureDocumentIntelligenceOcr.cs`, #239)

Scans and faxes carry no text layer, so the parser refuses them as
`no-text-layer`. When OCR is configured, an image-only PDF is instead read
with **Azure AI Document Intelligence** (`prebuilt-read`), which unblocks
#188's fax bridge (the email-intake path runs the same extraction). OCR fires
**only** on `no-text-layer` and within the page cap — a PDF with a text layer
is never sent, so it is never billed.

| Variable | Accepted values | Default | Required |
|---|---|---|---|
| `DocumentExtraction__OcrEndpoint` | The Document Intelligence resource endpoint, e.g. `https://<resource>.cognitiveservices.azure.com/`. **Unset ⇒ OCR is off** and image-only PDFs return `no-text-layer` as before | — | no (required to enable OCR) |
| `DocumentExtraction__OcrMaxPages` | A positive integer: the most pages an image-only PDF may have before OCR is skipped (it degrades to `no-text-layer`, never a partial read). Bounds per-document cost | `100` (= the parser's page limit) | no |
| `DocumentExtraction__OcrTimeoutSeconds` | A non-negative integer: OCR's own wall clock, separate from the 20-second parse timeout | `60` | no |
| `DocumentExtraction__OcrMaxRetries` | A non-negative integer of SDK retries | `0` | no |

**Identity-only, never keys.** The endpoint is reached with the app's
user-assigned managed identity (`AZURE_CLIENT_ID`, already set for the Foundry
integration) via `DefaultAzureCredential`. Entra ID authentication requires
the resource's **custom-subdomain** endpoint (a regional endpoint does not
accept token credentials), which is why the endpoint above is the
`<resource>.cognitiveservices.azure.com` form. Grant the identity **Cognitive
Services User** on the resource — `analyze` is a data *action*, not a read, so
the read-only Data Reader role is refused (verified live, #239); User's
`Microsoft.CognitiveServices/*` data actions cover it, and it is the same role
the Foundry integration uses.

**Subprocessor and residency.** Enabling OCR makes Document Intelligence a PHI
subprocessor: document bytes are sent to it for analysis. Nothing new is
persisted — the extracted text follows the same retention as any other input —
and the resource must be in a **Canadian region** (the app runs in Canada
East). A transient service outage surfaces as `ocr-unavailable` (503, "try
again"), never as a refusal that blames the scan.

**The confidence gate is per account, not an app setting.** Whether an OCR
read must clear a minimum mean word confidence is the account's own policy
(`ocr.confidenceGate` / `ocr.minConfidence`, on by default at 80%, set on the
Profile's *Scanned PDF confidence* card) — see ACCOUNTS.md. Below the minimum
the read is refused as `ocr-low-confidence` (422). There is no deployment-wide
confidence knob; the operator settings above are only the endpoint, caps, and
timeout.

### Speech-to-text for recordings (`Documents/AzureSpeechToText.cs`, #1063)

A recording (WAV, MP3, OGG/Opus, FLAC, M4A — told by its bytes) dropped on a
transcript input is transcribed with **Azure AI Speech's fast transcription**
(diarisation on) and folded into turns by the VTT rule, so it hashes as its
transcript file would (`docs/DOCUMENT_INPUT.md` § 3). The seam is OCR's:
unconfigured, a recording is refused as `audio-not-enabled` and the Create
page's door never mentions one.

| Variable | Accepted values | Default | Required |
|---|---|---|---|
| `SpeechToText__Endpoint` | The Speech resource's **custom-domain** endpoint, `https://<resource>.cognitiveservices.azure.com/`. **Unset ⇒ speech-to-text is off** | unset | no |
| `SpeechToText__Locales` | Comma-separated locale candidates the service identifies among (`en-CA,fr-CA`); every supported locale is allowed | `en-CA,fr-CA` | no |
| `SpeechToText__MaxSpeakers` | The most speakers diarisation separates (2–35) | `4` | no |
| `SpeechToText__MaxDurationMinutes` | A positive integer: a recording longer than this is refused as `too-long` (judged on the duration the service measured; the 10 MB file cap bounds the spend before the call) | `60` | no |
| `SpeechToText__TimeoutSeconds` | A non-negative integer: the transcription's own wall clock, separate from the 20-second parse timeout | `120` | no |
| `SpeechToText__MaxRetries` | A non-negative integer of SDK retries — a cold service answers 429 first | `1` | no |

**Identity-only, never keys.** As OCR: the user-assigned managed identity
(`AZURE_CLIENT_ID`) via `DefaultAzureCredential`; Entra ID authentication
needs the custom-domain endpoint (a regional `<region>.api.cognitive.microsoft.com`
endpoint does not accept token credentials). Grant the identity **Cognitive
Services User** on the resource (the Speech-specific *Cognitive Services
Speech User* also suffices).

**Region.** Fast transcription is offered in **Canada Central**, not Canada
East — the same split as Document Intelligence. The bytes are sent and never
kept; duration and confidence are telemetry, never record. A transient outage
surfaces as `stt-unavailable` (503, "try again").

**Provisioning** (once; the role assignment needs a subscription owner):

```bash
az cognitiveservices account create -n consult-speech-cacentral -g consultologist_group \
  --kind SpeechServices --sku S0 -l canadacentral --custom-domain consult-speech-cacentral --yes
az role assignment create --role "Cognitive Services User" \
  --assignee-object-id <user-assigned identity principal id> --assignee-principal-type ServicePrincipal \
  --scope $(az cognitiveservices account show -n consult-speech-cacentral -g consultologist_group --query id -o tsv)
# then, dev first:
az functionapp config appsettings set -n canada-east-ai-function-dev -g consultologist-dev \
  --settings SpeechToText__Endpoint=https://consult-speech-cacentral.cognitiveservices.azure.com/
```

**The confidence gate is per account**, the OCR gate's twin:
`stt.confidenceGate` / `stt.minConfidence` (on by default at 80 %, the
Profile's *Recording transcript confidence* card) — see ACCOUNTS.md. Below
the minimum mean phrase confidence the recording is refused as
`stt-low-confidence` (422).

## Rate limiting (`RateLimiting/AccountRateLimiter.cs`, #266)

| Variable | Accepted values | Default | Required |
|---|---|---|---|
| `RateLimits__SubmissionsPerHour` | A positive integer: submissions one account may make per clock hour. **`0` or negative disables the limit entirely** — the kill switch, and what local dev and CI run on | `60` | no |
| `RateLimits__MaxEmailDeferralHours` | How long an emailed consult may sit in the `Queued` folder before it is given up on and answered with a rejection reply | `2` | no |

**One submission is one preview call or one job start**, whatever it carries.
A submission with three attachments costs exactly what a 20 KB text file
costs — this bounds how often an account can ask, not what each ask costs.
Parse cost is bounded by `DocumentExtraction__MaxConcurrentParses` above.

60/hour is roughly 20 consults an hour at two attachments each: far beyond a
single operator, and a 12× cut from the 750/hour the email door can otherwise
sustain (25 messages per poll × 30 polls). The window is fixed and aligned to
the UTC hour, so a burst straddling a boundary can reach twice the limit.

**The limiter fails open.** If its table is unreachable the submission
proceeds and the fault is logged: losing the limit during an outage costs
CPU, while refusing during one costs a clinician their referral.

Rows are one per account per hour in the `AccountRateLimits` table; the
retention sweep deletes rows older than 92 days — the longest window any
read serves, the same clamp the usage reads take (#558).

### Where to look when investigating a job

Tables answer *what happened to a message*; they do not answer *what a
consult was built from*. Knowing which is which saves a wrong turn — during
#294 the events table was the reachable one, was empty, and looked like an
answer.

| question | where |
| --- | --- |
| what became of an emailed message | `EmailIntakeProcessed` — one row per message, `Outcome` is the disposition |
| status, timing, block counts of a job | `ConsultGenerationJobIndex` — one row per job |
| how often an account has submitted | `AccountRateLimits` |
| **which documents a consult actually read** | `/history/{jobId}` in the app, or `scripts/show-job-provenance.sh <job-id>` from a terminal |

Application Insights answers none of these. It is a diagnostic surface —
sampled for requests, non-authoritative, on its own retention — and since
#245 it holds no clinical text: see "Telemetry and logging" below.

**Provenance is not in any table.** `InputOrigins` lives on the job's durable
entity and is served by `GET /api/ConsultGenerationJobs/{jobId}`; History
renders it as the Provenance panel and the script prints the same thing.

**`ConsultGenerationJobEvents` is not an audit trail.** It is written for browser
resume — by the SSE endpoint, and (since the polling materialization) by
`GET /api/ConsultGenerationJobs/{jobId}` too. A job nobody streamed or polled —
which is every emailed one — correctly has zero rows, and that says nothing
about the job.


### Driving it by hand (verified in production 2026-08-01)

Both settings exist to be turned down: at their defaults the limit is
invisible to a single operator, which is intended and is why exercising
either refusal takes deliberate setup. Both apply on the app setting write —
no deploy.

```azurecli
# the interactive refusal: third preview in an hour returns 429
az functionapp config appsettings set --name canada-east-ai-function \
    --resource-group consultologist_group --settings RateLimits__SubmissionsPerHour=2

# the email expiry: anything in Queued is given up on at the next poll
az functionapp config appsettings set --name canada-east-ai-function \
    --resource-group consultologist_group --settings RateLimits__MaxEmailDeferralHours=0

# restore BOTH afterwards — neither has a sane production value here
az functionapp config appsettings delete --name canada-east-ai-function \
    --resource-group consultologist_group \
    --setting-names RateLimits__SubmissionsPerHour RateLimits__MaxEmailDeferralHours
```

`scripts/verify-rate-limit.sh` drives the interactive door and asserts the
refusal; the email door has no script, because the authentication floor needs
a real mail path and the sender must be the address matched in `AppUsers`.

**Seed the counter rather than racing the clock.** The window is the UTC
hour, so budget spent by hand evaporates at the top of it and a test set up
at :55 tests nothing at :01. Writing the counter directly is deterministic,
and seeding the *next* window too removes the boundary from the picture
entirely. `Count` must be `Edm.Int32` — as a string the entity fails to
deserialize, the limiter fails open, and the submission sails through
looking like a bug in the limiter:

```azurecli
az storage entity insert --account-name consultjobrecscaeast --auth-mode login \
    --table-name AccountRateLimits --if-exists replace \
    --entity PartitionKey=<APP_USER_ID> RowKey=2026-08-01T23 \
             Count=2 Count@odata.type=Edm.Int32 \
             UpdatedAtUtc=2026-08-01T23:47:00Z UpdatedAtUtc@odata.type=Edm.DateTime
```

**What to watch, and how long it takes.** The claim table is the audit
surface; expect `queued` → (row released) → re-claimed, about two polls per
retry cycle at the 2-minute cadence:

```azurecli
az storage entity query --account-name consultjobrecscaeast --auth-mode login \
    --table-name EmailIntakeProcessed --query "items[].{c:ClaimedAtUtc,o:Outcome,j:JobId}"
```

A queued message has `Outcome=queued` and **no** `JobId`, and the counter
does **not** move while it is refused — a refusal spends nothing, which is
what stops a rate-limited referral starving its own account on every retry.

**Delete the seeded rows when finished.** They are indistinguishable from
real ones and will refuse that account's genuine traffic for the rest of the
hour:

```azurecli
az storage entity delete --account-name consultjobrecscaeast --auth-mode login \
    --table-name AccountRateLimits --partition-key <APP_USER_ID> --row-key <WINDOW>
```

## Holding new jobs for a release (`Jobs/JobIntakeHold.cs`, #1302)

| Variable | Accepted values | Default | Required |
|---|---|---|---|
| `Jobs__HoldNewJobs` | `true` refuses every **new** consult; `false` or unset runs as normal. Jobs already running finish, and a scheduled job already asleep on its timer wakes as planned | `false` | no |

The switch that drains the engine before a release (v29 design § 7; the
runbook is `docs/DURABLE_JOBS.md`, "Draining before a release"). The first
release that includes `Operator/Drain`, and any rollback to an engine without it,
use this hold, never the drain; later releases can use `Operator/Drain` and
`Operator/Resume` instead (`docs/customizable-workflow/engine-v31.md`, "The
drain"). Setting or clearing it restarts the app. It is read on
every start, before the rate limit, so a held submission spends nothing.
Every door says the one sentence *"New consults are paused for an update; try
again in a few minutes."*:

| door | answers |
|---|---|
| app start, rerun (and the satellites, which use the same door) | **503** with `Retry-After: 300` and `{ "error": "<the sentence>" }`; the Create page shows the sentence as it shows any refusal |
| reschedule | the same 503, **before** the old job is cancelled — a held reschedule leaves the scheduled consult as it was |
| email | queued, as a rate-limited message is: parked in `Queued`, retried every poll, one reply *"Consults are paused for a short update, so this one is waiting."* (no clinical content); `RateLimits__MaxEmailDeferralHours` still gives up on it if the hold outlasts that |
| Power Automate (forms run-at-once) | the run's `error` is the sentence |

```azurecli
# set the hold (an app setting write restarts the app; running jobs replay and carry on)
az functionapp config appsettings set --name canada-east-ai-function \
    --resource-group consultologist_group --settings Jobs__HoldNewJobs=true

# clear it
az functionapp config appsettings delete --name canada-east-ai-function \
    --resource-group consultologist_group --setting-names Jobs__HoldNewJobs

# is it safe to release yet? (read-only; the task hub decides, not the index;
# TEXT_ACCOUNT, optional, also lists the jobs a drain parked)
HOST_ACCOUNT=consulthostcaeast INDEX_ACCOUNT=consultjobrecscaeast TEXT_ACCOUNT=consulttextcaeast ./scripts/show-active-jobs.sh
```

## Storage stores

Entra ID first (#10, mirroring the workflow-package registry): when a
`…__TableServiceUri` setting is present the store authenticates as the app's
managed identity (the `AZURE_CLIENT_ID` user-assigned identity needs
**Storage Table Data Contributor** on the account). The named connection
string remains only as the local-dev (Azurite) fallback.

**Since #596 the app-level URIs derive from the geography**: set
`Storage__Region` (e.g. `caeast`) and every store below computes its URI by
the naming rule (`consult<role><region>`, storage-separation § 1.1,
`StorageAccounts.cs`) — the way one location entry names the client's API.
The chain per store: explicit `…ServiceUri` setting (wins, now an override)
→ derived from `Storage__Region` → named connection string (local dev). The
**exception**: `AzureWebJobsStorage__*` and the deployment container are
read by the Functions host before app code runs and stay explicit forever.

| Variable | Read in |
|---|---|
| `Storage__Region` | `StorageAccounts.cs` (#596): the region whose accounts the app-level stores derive when their explicit URI is unset. Production: `caeast` |
| `AccountStorage__TableServiceUri` | `Auth/AccountStore.cs`, `Auth/AccountSettingsStore.cs` (also the fallback URI for the two below). Override — derived from `Storage__Region` when unset (`https://consultjobrecscaeast.table.core.windows.net`) |
| `ConsultGenerationJobEventStorage__TableServiceUri` | `Jobs/ConsultGenerationJobEventStore.cs` (optional override) |
| `ConsultGenerationJobIndexStorage__TableServiceUri` | `Jobs/ConsultGenerationJobIndexStore.cs` (optional override) |
| `AccountStorage__ConnectionStringName` | Local-dev fallback name (default `AzureWebJobsStorage`); same chain as before for the two job stores |
| `TextStorage__BlobServiceUri` | #556/#557 (storage-separation.md § 3): the PHI text account's blobs — `Jobs/JobOutputsBlobStore.cs` writes a completed job's outputs there and reads them back on GET. Override — derived from `Storage__Region` when unset (`https://consulttextcaeast.blob.core.windows.net`) |
| `TextStorage__TableServiceUri` | Override — derived from `Storage__Region` when unset (`https://consulttextcaeast.table.core.windows.net`). `ConsultGenerationJobEvents` resolves through it (#557); the `ConsultGenerationJobEventStorage__TableServiceUri` override still wins when set |
| `TextStorage__credential` / `TextStorage__clientId` | `managedidentity` + the user-assigned identity's client id — the identity-form pair, as `AzureWebJobsStorage__*` uses |

## Platform / runtime (not set by application code)

| Variable | Notes |
|---|---|
| `AzureWebJobsStorage` | Local-dev only (`UseDevelopmentStorage=true`, Azurite). In production the host and Durable Functions use the identity-based form instead: `AzureWebJobsStorage__accountName` + `__blobServiceUri`/`__queueServiceUri`/`__tableServiceUri` + `__credential=managedidentity` + `__clientId` (the user-assigned identity, which needs Storage Blob Data Owner, Queue Data Contributor, and Table Data Contributor on the account). Shared-key access is disabled on `consultjobrecscaeast` (#10). |
| `FUNCTIONS_WORKER_RUNTIME` | Must be `dotnet-isolated`. |
| `WEBSITE_INSTANCE_ID` | Provided by Azure; the code only reads it to detect "running in Azure". Never set manually. |
| `APPLICATIONINSIGHTS_CONNECTION_STRING` | Telemetry destination. |

## Telemetry and logging (#245)

What reaches Application Insights (component `canada-east-ai-function` in
`consultologist_group`, appId `e3f91af5-af22-43b6-a9d8-6cc0aa0cfde7`,
workspace-based on the subscription's canadaeast default workspace):

- every structured `ILogger` record, twice — through the Application
  Insights channel, and again as a `Host.Function.Console` trace because
  `Program.cs` adds a console logger and the host forwards the worker's
  stdout/stderr line by line;
- the thirteen explicit `Console.Error.WriteLine` sites: startup
  diagnostics, agent and terminology attestation, pin health, the
  retention sweep, and the two prompt-node lines.

**No clinical text, by design.** Every record carries ids, counts,
lengths, hashes and exception *type names*. The prompt-node lines
(`[AgentPrompt]`, `[AgentResponse]`) carry the node id, the length and the
SHA-256 of the text — the same digests the job record stores as
`InputHash`/`OutputHash` — so a run can be tied to its record without
either text. Traces are excluded from sampling in `host.json`, so what is
written is kept; that is why nothing written may be content.

Until 2026-08-26 those two lines carried the full prompt and response, one
trace per line of text (#245). The traces and exceptions from before that
deploy were purged through the component's purge API, and the `AppTraces`
and `AppExceptions` tables were set to the workspace's 30-day retention
(they had inherited 90).

| Setting | Notes |
|---|---|
| `Diagnostics__LogPromptText` | **Never on production.** `true` appends the full prompt and response to the two lines — for a dev/test deployment fed fictional inputs only. Read once at start; every start writes `[Diagnostics] Prompt text logging ON/OFF` to the console. Any value other than the word `true` is off. Read via `Environment.GetEnvironmentVariable`, so the exact `__` name. |

The Durable orchestration history holds every rendered prompt and raw
response for a job until the retention sweep deletes it (#368) — under the
storage account's identity-only posture. That, not telemetry, is where a
run's text is for the seven days it exists.

### Flex Consumption scale settings (not app settings)

Not in `host.json` and not environment variables — they live on the plan and
are read with `az functionapp scale config show`. Recorded because #241's
concurrency gate is sized against them.

| Setting | Current | Notes |
|---|---|---|
| `instanceMemoryMB` | `2048` | Flex offers 512 / 2048 / 4096, giving 0.25 / 1 / 2 CPU cores. Plus 272 MB of platform buffer that is not billed |
| HTTP concurrency | unset ⇒ **16** | The default comes from instance size: 512 → 4, 2048 → 16, 4096 → 32. Set explicitly with `az functionapp scale config set --trigger-type http --trigger-settings perInstanceConcurrency=N`, after which it stops tracking instance size |
| `maximumInstanceCount` | `100` | Dropping below 40 for HTTP apps is documented as causing throttling under load |

**HTTP concurrency cannot be set in `host.json` on Flex Consumption.**
`maxConcurrentRequests` there is accepted into the file and silently ignored,
which is worth knowing before anyone tries it.

## Legacy settings

None. The assistants-era leftovers (`AzureAI__AgentId__old`, `AzureAI__Endpoint__old`,
`AzureAI__ApiVersion__old`) and the retired agent pin settings
(`AzureAI__AgentName`/`AgentVersion`/`ConceptAgentName`/`ConceptAgentVersion`,
replaced by the output-contract catalog) were deleted from the Function App
2026-07-15 — and from the **`consultologist-blazor` Static Web App**
2026-08-01, which that first pass missed. Worth remembering that these are two
resources with separate configuration: a setting deleted from one survives on
the other, and this section said "None" for two weeks while three of them were
still sitting on the site.

## Frontend (`src/Consultologist.Web/wwwroot/appsettings.json`)

The Blazor WASM app is configured by this JSON file (bundled, per-environment overrides
via `appsettings.Development.json`), not by environment variables:

- `AzureAd:Authority`, `AzureAd:ClientId`, `AzureAd:ValidateAuthority` — MSAL sign-in.
- `Locations` — the deployed regions the profile may choose between (#515),
  each `{ Id, Name, ApiBase }`; today one entry, `ca-east` / *Canada East* /
  `https://east.ca.api.consultologist.ai/api`. Every API URL the client
  calls is built on the chosen entry's `ApiBase` (`ApiRoutes`); the choice
  is kept on the device (localStorage `api-location`) and, unchosen, the
  first entry is used and the profile says so. **A location's host must be
  in `staticwebapp.config.json`'s `connect-src`** — the browser blocks a
  host that is not, silently. The `AzureFunction:*Url` keys that named each
  endpoint absolutely are gone.
- `AzureFunction:ApiScope` — scope requested for API tokens; audience-based,
  so one app registration serves every location.
- `AzureFunction:TimeoutSeconds` — HTTP client timeout for AI calls (default 240 when
  absent; shipped value 300).
- `Build:Commit` — **not an operator setting.** The SWA workflow writes the
  deploying commit here (`jq`, before Oryx publishes), so the value ships
  inside the cached build it describes. The footer shows its short form on
  every page and Profile the full sha beside the engine's; a build without it
  reads "local". (#412)

### Running a local client against the dev app (#490)

To exercise the dev/test engine (`canada-east-ai-function-dev`) from the Blazor client,
run the client locally and point a `Locations` entry at the dev host via
`src/Consultologist.Web/wwwroot/appsettings.Development.json` — e.g. a location whose
`ApiBase` is the dev function host's `/api`. Running the client locally sidesteps the
deployed `connect-src` allow-list (that governs the hosted SPA, not a local dev server),
so no `staticwebapp.config.json` change is needed just to test against dev. Keep sending
**fictional inputs only** — the dev app logs full prompt text (see **Environments**). A
dedicated dev Static Web App environment is a heavier alternative and is not set up.

### How a new build reaches an open tab (#412)

The published service worker is cache-first (installability and fast second
loads), so a deploy installs into a *waiting* worker and a tab that is open
keeps the old build. `wwwroot/js/app-update.js` registers the worker and
notices the waiting one — on load, on `updatefound`, when the tab regains
focus, and hourly — and `UpdateBanner` (in `MainLayout`) shows "A new version
of Consultologist is ready" with a Reload button. The reload is only ever the
user's click: it posts `SKIP_WAITING` to the waiting worker and reloads on
`controllerchange`. Nothing reloads on its own — a consult may be running.
`/service-worker.js` is served `cache-control: no-cache`.

## Static Web App staging environments (#156)

Every PR gets a staging environment on the SWA (`consultologist-blazor`);
the workflow's close job removes it when the PR closes. The historical
leak was a race, not a close failure: a still-in-flight PR build could
finish *after* the close job and re-create the environment. The workflow's
`concurrency` group (one run per branch, newest wins, superseded builds
canceled) makes that impossible — the close-event run is always the
newest in its branch group.

A weekly scheduled sweep (`.github/workflows/swa-staging-sweep.yml`,
Mondays 09:00 UTC, also runnable via workflow_dispatch) deletes any
staging environment whose PR is no longer open — it authenticates via
GitHub OIDC as `consultologist-blazor-swa-sweep` (Contributor scoped to
the SWA resource only) and never touches `default` (#182).

Manual sweep, only if the scheduled one is unavailable (also mind the
10-environment cap):

```bash
az staticwebapp environment list -n consultologist-blazor \
  --query "[].{name:name, source:sourceBranch}" -o table
az staticwebapp environment delete -n consultologist-blazor \
  --environment-name <name> --yes
```

An automated no-open-PR sweep becomes a trivial scheduled job once #16
establishes GitHub→Azure OIDC for CI.
