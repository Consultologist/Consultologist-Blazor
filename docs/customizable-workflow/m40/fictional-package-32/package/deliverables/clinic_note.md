---
{
  "title": "Clinic note",
  "kind": "rendered",
  "description": [
    "Blocked until the clinician confirms the review, or releases it."
  ],
  "format": {
    "$ref": "markdown",
    "x-layout": "block"
  },
  "if": null,
  "check": "check.clinician_review",
  "onEmpty": {
    "action": "hold",
    "sentence": true
  },
  "expect": {
    "reads": {}
  }
}
---
# Clinic note

{{ node.greeting.content }}

## Summary of the referral

{{ node.key_points.value.summary }}

{{ node.note_body.content }}

{{ node.closing_route.content }}

{{ profile.signature }}
