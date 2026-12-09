# Documentation

Design records and research notes for Consultologist. Grouped by topic;
`research/` holds point-in-time investigations and migration plans.

Everything in this repository is **public by design** — the engine, its
design records, and these notes. What is not here is the operator's material
(the private storage account's recipes, roles, repair), which lives in a
private operations repository and is named, never linked, where a public page
would otherwise have carried it (#397). The operator's guide to model-service
errors, [model-service-errors.md](model-service-errors.md), is public: it says
what to check for each cause an alert names (#1556), and holds no recipe and no
secret.

## Consult generation & jobs

- [CONSULT_GENERATION_WORKFLOW.md](CONSULT_GENERATION_WORKFLOW.md) — end-to-end consult generation workflow
- [CONSULT_GENERATION_EVENTS.md](CONSULT_GENERATION_EVENTS.md) — consult generation event flow
- [model-service-errors.md](model-service-errors.md) — the operator's guide to a 31 job the model service failed: one section per kind the `job-failed` alert names, what the clinician was told and what to check (#1556)
- [DURABLE_JOBS.md](DURABLE_JOBS.md) — durable jobs, server-sent events, and .NET version notes
- [ASYNC_DELIVERY.md](ASYNC_DELIVERY.md) — design record for the async-delivery arc: scheduled runs, email intake, encrypted document delivery (#157–#159; implemented 2026-07-25)
- [DOCUMENT_INPUT.md](DOCUMENT_INPUT.md) — design record for reading documents into declared inputs: one parser, two sources (#234)
- [the engine at specVersion 31](customizable-workflow/engine-v31.md) — loading and starting a 31 job, every setting with its default, the limits and retries, the drain before a deploy and what the release workflow calls, sizing the deployment-wide limits (#1503), and since area 08 delivery, the `delivering` status, the operator's alerts and the engine-fault log (#1505), and since area 11 publishing, `Current` and `Content` at 31, import, and what must hold before 31 leaves preview (#1508), and since area 13 `dag.mmd` at publish and `Current/Diagram` at 31 (#1510), and since area 19 31 turned on and the release steps (#1571)
- [the package format as a library](customizable-workflow/package-format-library.md) — the 31 library (`Consultologist.PackageFormat.V31`): the source, the types, the resolver, the run, the templates, checks, deliverables and delivery (#1505), the migration (#1507), publish with its in-package tests and report (#1508), and the diagram, `V31/Diagram` (#1510)
- [PARALLEL_AGENTS.md](PARALLEL_AGENTS.md) — parallel section calls, backend parallelism, async jobs
- [NEW_AGENTS.md](NEW_AGENTS.md) — new Azure AI Foundry agents
- [SNOMED_TOOL_FAILURES.md](SNOMED_TOOL_FAILURES.md) — diagnosis and fix for `search_concepts` tool failures (250-character Snowstorm term limit; resolved 2026-07-09)

## Server-sent events (SSE)

- [SSE_CLIENT_DESIGN_NOTES.md](SSE_CLIENT_DESIGN_NOTES.md) — SSE client design notes
- [SSE_RESUME.md](SSE_RESUME.md) — SSE resume plan
- [WRAPPER.md](WRAPPER.md) — SSE result wrapper notes

## Auth & accounts

- [ACCOUNTS.md](ACCOUNTS.md) — accounts, Entra API access, and LinkedIn login
- [SATELLITE_CALLERS.md](SATELLITE_CALLERS.md) — how a separate app calls this API as the signed-in clinician, and how external identities bind to accounts (design record, #611)
- [EPIC_SMART_INTAKE.md](EPIC_SMART_INTAKE.md) — the Epic SMART on FHIR read-only intake spike: what the sandbox and the engine establish, the id_token and DocumentReference legs, and the sequencing to production (spike record, #190)

## The stack

- [stack/](stack/README.md) — what Consultologist is built on (point-in-time, 2026-12-09): the libraries at each layer of the engine and what is custom ([libraries-by-layer.md](stack/libraries-by-layer.md)), the frameworks every Consultologist repo uses ([frameworks-by-repo.md](stack/frameworks-by-repo.md)), and the frameworks at each layer with the custom code inside them ([frameworks-by-layer.md](stack/frameworks-by-layer.md))

## Frontend / UI

- [FLUENT_UI_CONVENTIONS.md](FLUENT_UI_CONVENTIONS.md) — how the web client uses Fluent UI: the `FluentButton` appearance taxonomy, the icon pattern, and conversion gotchas (epic #885, #887)

## Storage & infrastructure

- [CONFIGURATION.md](CONFIGURATION.md) — environment variable / app setting reference for the Api and frontend config keys
- [STORAGE.md](STORAGE.md) — Durable Functions storage setup
- [storage separation](customizable-workflow/storage-separation.md) — the classes of
  state (inputs, outputs, record, usage), their stores and accounts, retention,
  residency, and what a purge leaves behind (#545)
- [NETWORK_HARDENING.md](NETWORK_HARDENING.md) — network hardening notes
- [ABUSE_MONITORING.md](ABUSE_MONITORING.md) — Microsoft's abuse monitoring of the Foundry models: our current status, what Foundry tracing records, and what to do before any patient data is used (#1562)

## Customizable workflow (design notes)

- [customizable-workflow/](customizable-workflow/README.md) — versioned workflow
  packages, specialty bundles, and the per-consult provenance record — the design
  records behind package formats v2–v10, all shipped, and v11, designed; the normative specifications
  and the record contract are published registries (#376, #400): [current state](customizable-workflow/current-state.md),
  [workflow packages](customizable-workflow/workflow-packages.md),
  [provenance](customizable-workflow/provenance.md),
  [DAG improvements](customizable-workflow/dag-improvements.md),
  [product stages](customizable-workflow/product-stages.md),
  [completeness](customizable-workflow/completeness.md),
  [content repos](customizable-workflow/content-repos.md),
  [package format v2](customizable-workflow/package-format-v2.md),
  [package format v3](customizable-workflow/package-format-v3.md),
  [package format v4](customizable-workflow/package-format-v4.md),
  [package format v5](https://github.com/Consultologist/consultologist-package-format/blob/main/package-format-v5.md),
  [registry operations](customizable-workflow/registry-operations.md),
  [decoupling roadmap](customizable-workflow/decoupling-roadmap.md),
  [DAG-as-data design](customizable-workflow/dag-as-data-design.md),
  [output-contract catalog](customizable-workflow/output-contract-catalog.md),
  [in-app editing](customizable-workflow/in-app-editing.md),
  [package format v5 design](customizable-workflow/package-format-v5-design.md),
  [package format v6](https://github.com/Consultologist/consultologist-package-format/blob/main/package-format-v6.md),
  [package format v6 design](customizable-workflow/package-format-v6-design.md),
  [package format v7](https://github.com/Consultologist/consultologist-package-format/blob/main/package-format-v7.md),
  [package format v7 design](customizable-workflow/package-format-v7-design.md),
  [package format v8](https://github.com/Consultologist/consultologist-package-format/blob/main/package-format-v8.md),
  [package format v8 design](customizable-workflow/package-format-v8-design.md)
  (typed inputs and conditional deliverables; also carries the candidates
  considered and not taken, and why the trigger was overridden rather than
  met),
  [package format v9 design](customizable-workflow/package-format-v9-design.md),
  [package format v10 design](customizable-workflow/package-format-v10-design.md)
  (the classifying node, the condition evaluator, unbounded nesting),
  [package format v11 design](customizable-workflow/package-format-v11-design.md)
  (macros as templates with namespaced placeholders, the signature flag,
  reproducible stages),
  [macro classifier-gating recipe](customizable-workflow/macro-classifier-gating.md)
  (conditionally append a macro on a model judgment — the classifier node, the
  `node:<id> == <value>` gate, and the gotchas; verified with the letrozole block),
  [Forms intake spike](customizable-workflow/forms-intake-spike.md)
  (#511: what the documentation and the engine establish about a Microsoft
  Forms door, the staged design, and the operator-run experiments),
  [Forms intake recipe](customizable-workflow/forms-intake.md)
  (#542: the clinician's once-per-form wiring — the flow, the connection,
  licensing and the email bridge),
  [storage separation](customizable-workflow/storage-separation.md)
  (#545: four classes of state, two private accounts per region, the
  migration order),
  [node macros design](customizable-workflow/node-macros-design.md)
  (Milestone 28, specVersion 23: one macro type with a second — node —
  attachment site, absorbing preludes; the data model, prelude migration,
  renderer seam, and the v23/v24 phasing),
  [package format v25 design](customizable-workflow/package-format-v25-design.md) — the normative
  text is the registry's [package-format-v25.md](../external/consultologist-package-format/package-format-v25.md)
  (Milestone 29, specVersion 25, revision 2: templates reference the package by
  object with derived edges; formats with a producer class and the catalogue in
  the agents registry replacing contracts, schemas and node kinds; snippets read,
  macros placed; two per-node hashes),
  [package format v26 design](customizable-workflow/package-format-v26-design.md) — the normative
  text follows in the registry once layer A lands (Milestone 30, specVersion 26, revision 1:
  every object is a node, every gate is Scriban — flow nodes `if`/`case`/`for` with a required
  `ret`; gates keyed `if`; the aggregator folded into `deliverables[].sources` with
  `deliverable.<id>.content`; a node names its prompt file; a JSON header on snippet and macro
  files; 26 is the static half — dynamic fan sizes, `while` and nested loops are the next bump's),
  [package format v27 design](customizable-workflow/package-format-v27-design.md) — a flow node
  inside a `for` (Milestone 35, specVersion 27, revision 1): an `if`/`case` in a loop's body decided
  once per item, the loop returning it, every item still a row — *skipped by condition* recorded with
  the condition's text, never a value — record storage 9; the dynamic half is 29,
  [a file name is its id](customizable-workflow/package-format-v28-design.md) — specVersion 28
  (#1268, revision 4; shipped alone, the dynamic half moving to 29): every prompt, macro, snippet and folder
  item is `<id>.md`; a node's `prompt` is retired, `macros`/`snippets` become lists of ids and
  `index.json` an object `{ "label"?, "items" }`, giving each folder a pane; no hash moves and the record keeps storage 9; the migration renames 58 prompts and 2 items
  across the ten public packages,
  [the dynamic half](customizable-workflow/package-format-v29-design.md) — specVersion 29
  (Milestone 32, #1277, revision 4; switched on by #1307 — package-format v2026.11.2, provenance v2026.11.1; content and a 29 smoke by #1308, `example-problem-list`): a `for` may iterate a node's value, so its count settles
  when the node completes — per-loop totals, a `count-resolved` event, *not yet known* never zero;
  a folder item's `if` may read a node, its item kept as a *skipped by condition* row; a
  deliverable's row written at composition, "produced" meaning released; record storage 10; a
  hold switch drains jobs before the release; nesting, `while` and `let` named for 30,
  [nesting, while and let](customizable-workflow/package-format-v30-design.md) — specVersion 30
  (Milestone 38, #1337, revision 3; switched on by #1347 — package-format v2026.11.3, provenance v2026.11.2; content and 30 smokes by #1348, `example-nested-note` and `example-prior-letters`): a loop may nest to any depth, so items are named by a
  path and an inner loop has one count per outer item (it may iterate the outer item's field or a
  node in the outer body); a `while` repeats within a required bound (1–10), a row per pass; a
  `for … until` runs in order and stops early, unrun items kept as rows; a `let` computes a typed
  value with no model call; `labelField` names an item by its field; record storage 11; enum labels
  and #1189 not in 30,
  [the package format, redesigned](customizable-workflow/package-format-v31/index.md) — specVersion 31
  (Milestone 39, design #1388, 2026-11-17): one version, all at once; nodes as files and flows as
  folders, qualified keys, kind and format in a JSON Schema dialect, JSON Logic to decide and compute
  (`===`/`!==` only), the Consultologist Scriban dialect to present, renderers, snippets, parts and
  macros, loops and functions, checks and check loops, deliverables as files, the profile,
  `resolve.json` and `lock.json`, in-package tests, record storage 12, the migration from 30,
  [the package format, redesigned](customizable-workflow/package-format-redesign-notes.md) — working
  notes (Milestone 39, 2026-11-13 to 15; superseded by the v31 design, kept unchanged): files and folders,
  namespaces, `FormatBounds`, kind and format with data and text types, JSON Logic to decide and
  compute with Scriban to present, snippets, parts and macros, loops, functions, checks, renderers,
  deliverables, the profile, `resolve.json` and `lock.json`, the Serverless Workflow export

## Research

- [research/Findings-AI-Endpoint.md](research/Findings-AI-Endpoint.md) — Azure AI Foundry API endpoint investigation
- [research/Migration-Azure-Foundry.md](research/Migration-Azure-Foundry.md) — Azure AI Foundry integration authentication options
- [research/Migration-Azure-Funciton.md](research/Migration-Azure-Funciton.md) — fixing an Azure Static Web Apps deployment failure
- [research/Migration-dotNET-10.md](research/Migration-dotNET-10.md) — .NET 8 → .NET 10 LTS migration plan
- [research/Migration-Plan.md](research/Migration-Plan.md) — Bootstrap 5.1.0 → Microsoft Fluent UI Blazor migration
- [research/Folder-Structure.md](research/Folder-Structure.md) — Blazor folder structure patterns research
