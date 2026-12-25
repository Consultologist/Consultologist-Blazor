---
{
  "kind": "retrieve",
  "producer": "retrieved",
  "title": "Looking up the term",
  "description": null,
  "format": "concept_candidates",
  "using": "snomed_search",
  "if": null,
  "alwaysRun": null,
  "expect": {
    "reproducible": {
      "candidates": true
    },
    "reads": {}
  },
  "dependsOn": {
    "model": true,
    "run": false,
    "profile": false
  },
  "with": {
    "term": "item.value"
  },
  "onEmpty": {
    "action": "accept",
    "sentence": false
  },
  "onFailure": {
    "action": "retry",
    "sentence": true
  }
}
---
