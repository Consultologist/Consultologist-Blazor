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

## The words of a description (the other agent's second read, 2026-12-28)

Read from one bulk-load reply of 50 concepts and 224 descriptions, on the same dated
path, with the key; two read requests, both answered 200. No id and no term is given here.

| Member | The words it takes |
|---|---|
| `type` | `FSN` (the full name), `SYNONYM` (a synonym), `TEXT_DEFINITION` (a third kind, neither) |
| `acceptabilityMap`'s values | `PREFERRED`, `ACCEPTABLE` |
| `lang` | `en`, `fr` |

- **Each `type` has one `typeId` and each `typeId` one `type`.** The `typeId` values are
  concept ids, so they are not written here; the `type` word alone tells the kinds apart.
- **`acceptabilityMap`'s keys** are ids of language reference sets, four in all, and are
  not written here. An active description has one, two or three keys. An `FSN` and a
  `TEXT_DEFINITION` carry only `PREFERRED`; a `SYNONYM` carries either.
- **A description that is not active is in the list,** with `active` `false` and an empty
  `acceptabilityMap`: 24 of the 224, in 13 of the 50 concepts.
- **The description whose `term` equals `pt.term` is a `SYNONYM`.** In all 50 concepts
  exactly one active description had that term; its `type` was `SYNONYM` and its
  acceptability `PREFERRED`. It has no type of its own.
- **In each concept exactly one active `FSN` description has the term of `fsn.term`.**
- **The edition holds two languages.** Of the active descriptions, 50 `FSN` are `en` and
  45 `fr`; 56 `SYNONYM` are `en` and 46 `fr`. So 45 of the 50 concepts have two active
  `FSN` descriptions, one for each language, and the synonyms include French ones. The
  reply's top-level `fsn.term` matched the English `FSN` in every concept.

## The engine's rules on these words (R981, R982)

- **A synonym** is a description that is active, whose `type` is `SYNONYM` and whose
  `lang` is `en`, other than the one whose `term` equals `pt.term`. A `TEXT_DEFINITION` is
  never a synonym, and a French description is never one.
- **The preferred term** `pt.term` must be the `term` of an active English `SYNONYM`
  description of the same concept. A reply where it is not is an invalid reply.
- **The full name** is the concept's top-level `fsn.term`.

## Asked again

The `lang` of the description that matches `pt.term` in the 50 concepts read
(`message-synonym-words.md`, a sixth item). R982 holds whatever the answer.
