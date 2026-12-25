---
{
  "title": "Terms looked up",
  "kind": "rendered",
  "description": [
    "Not gated. It is released on every run that completes."
  ],
  "format": {
    "$ref": "markdown",
    "x-layout": "block"
  },
  "if": null,
  "check": null,
  "onEmpty": {
    "action": "release",
    "sentence": false
  },
  "expect": {
    "reads": {
      "profile": false
    }
  }
}
---
{{ node.coded_terms.content }}
