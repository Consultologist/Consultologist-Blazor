---
{
  "kind": "rendered",
  "producer": "computed",
  "title": "Listing the looked-up terms",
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
    "model": true,
    "run": false,
    "profile": false
  }
}
---
{{~ for t in node.term_lookups.items ~}}
{{~ if t.state == "completed" ~}}
### {{ t.item.value }}

{{~ for c in t.value.candidates ~}}
- {{ c.term }} ({{ c.id }})
{{~ end ~}}

{{~ else ~}}
{{~ end ~}}
{{~ end ~}}
