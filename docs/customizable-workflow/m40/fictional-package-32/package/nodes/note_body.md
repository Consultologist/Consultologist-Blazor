---
{
  "kind": "rendered",
  "producer": "computed",
  "title": "Putting the sections together",
  "description": [
    "Writes a heading over each section that was drafted."
  ],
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
{{~ for s in node.sections.items ~}}
{{~ if s.state == "completed" ~}}
{{ s.item.value | renderer.section_heading }}

{{ s.content }}

{{~ else ~}}
{{~ end ~}}
{{~ end ~}}
