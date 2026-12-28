# The two SNOMED replies: member names and types

Written 2026-12-28 in planning, from the other agent's reply to
`../message-terminology-reply-shape.md` (R504). It holds member names and types only: no
id, no term and no other value of a reply. The other agent checked on 2026-12-28 at 19:05
UTC, read requests only, against Snowstorm 10.9.1, code system SNOMEDCT, on the dated
path `MAIN/2025-11-30`. With the key both routes answered 200; without it both answered
401 (R125's gate, R506).

This file is the confirmed list `plan-15-retrieve.md` waits for. It is copied byte for
byte by that plan's first task.

## Request 1: `POST /MAIN/{edition}/concepts/search`

The reply is an object.

| Member | Type |
|---|---|
| `items` | list of concept items |
| `total` | number |
| `limit` | number |
| `offset` | number |
| `searchAfter` | string |
| `searchAfterArray` | list of numbers |

One item of `items`:

| Member | Type |
|---|---|
| `conceptId` | string; **the concept's id** |
| `id` | string, the same id |
| `active` | boolean |
| `definitionStatus` | string |
| `effectiveTime` | string |
| `moduleId` | string |
| `idAndFsnTerm` | string |
| `pt` | object of strings: `term`, `lang` |
| `fsn` | object of strings: `term`, `lang` |

## Request 2: `POST /browser/MAIN/{edition}/concepts/bulk-load`

**The request's body is `{ "conceptIds": [ … ] }`.** The ids of request 1 go under
`conceptIds`.

**The reply is a list** of concept objects, with no object around it.

One concept:

| Member | Type |
|---|---|
| `conceptId` | string; the concept's id |
| `active` | boolean; the concept's active flag |
| `pt` | object: `term` is the preferred term |
| `fsn` | object: `term` is the full name |
| `definitionStatus`, `effectiveTime`, `moduleId` | strings |
| `released` | boolean |
| `releasedEffectiveTime` | number |
| `descriptions` | list of descriptions |
| `relationships`, `classAxioms`, `gciAxioms`, `alternateIdentifiers`, `annotations`, `validationResults` | lists; not read by the engine |

One description of `descriptions`:

| Member | Type |
|---|---|
| `term` | string |
| `type` | string; says whether the description is a synonym or the full name |
| `typeId` | string |
| `active` | boolean |
| `lang` | string |
| `descriptionId`, `conceptId`, `caseSignificance`, `moduleId`, `effectiveTime`, `inactivationIndicator` | strings |
| `released` | boolean |
| `releasedEffectiveTime` | number |
| `acceptabilityMap` | object keyed by a language reference set's id, with string values |

## What the server does

- **The order asked for is not kept.** Fifty ids sent in a shuffled order came back as the
  same fifty in another order.
- **An id the server does not hold is left out,** with status 200 and the other entries
  returned.
- **A malformed id gives status 200 and an empty list.**

## Size and time of request 2

| Ids | Bytes | Time |
|---|---|---|
| 50 | 1,140,058 | 0.43 s, then 0.37 s warm |
| 100 | 1.18 million | 5.3 s, cold |
| 1,000 | 14.4 million | 27.5 s |
| 5,000 | 87.5 million | 90 s |
| 10,000 | 172 million | 94.5 s |

About 23,000 bytes for each concept, since this form of the route carries relationships
and axioms. Every request answered 200 with every id returned; the server showed no cap of
its own. (The 100-id figure is as the other agent gave it; it is not twice the 50-id one,
and what the two sets held was not said.)

## Not given

The literal words `type` takes for a synonym and for a full name, and the words in
`acceptabilityMap`. The plan's map needs the first; it is asked of the other agent again.
