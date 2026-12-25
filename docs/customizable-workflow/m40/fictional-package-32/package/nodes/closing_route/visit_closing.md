---
{
  "kind": "agent",
  "producer": "generated",
  "title": "Writing the closing paragraph",
  "description": [
    "Places the review reminder once, and a second time for a first visit."
  ],
  "format": {
    "$ref": "markdown",
    "x-layout": "block"
  },
  "using": "text_writer",
  "if": null,
  "alwaysRun": null,
  "expect": {
    "reproducible": false,
    "reads": {
      "profile": false
    }
  },
  "dependsOn": {
    "model": true,
    "run": false,
    "profile": false
  },
  "prompt": {
    "format": "plaintext",
    "parts": {
      "first_visit": {
        "if": {
          "===": [
            {
              "var": "input.visit_kind.value"
            },
            "new_patient"
          ]
        },
        "text": [
          "This is a first visit. After the reminder, add one sentence on how to reach the clinic.",
          "Then end the paragraph with the reminder once more.",
          "{{~ macro.review_reminder.instruction }}"
        ]
      }
    },
    "markers": {
      "ordered": true,
      "sentence": true
    }
  },
  "onInvalid": {
    "action": "retry",
    "sentence": true
  },
  "onEmpty": {
    "action": "fail",
    "sentence": "The closing paragraph came back empty."
  },
  "onFailure": {
    "action": "retry",
    "sentence": true
  }
}
---
Write the closing paragraph of a clinic note, in two or three sentences.
{{~ snippet.house_style.content }}
{{~ macro.review_reminder.instruction }}
{{~ part.first_visit.text }}

The notes from the visit:
{{ input.visit_notes.content }}
