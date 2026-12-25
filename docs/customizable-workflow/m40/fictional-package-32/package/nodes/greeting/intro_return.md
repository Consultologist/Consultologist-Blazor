---
{
  "kind": "rendered",
  "producer": "computed",
  "title": "Opening line for a return visit",
  "description": null,
  "format": {
    "$ref": "markdown",
    "x-layout": "block"
  },
  "if": null,
  "alwaysRun": null,
  "expect": {
    "reproducible": true,
    "reads": {}
  },
  "dependsOn": {
    "model": false,
    "run": false,
    "profile": false
  }
}
---
Kind of visit: {{ input.visit_kind.value.title }}. The patient has been seen at the clinic before.
