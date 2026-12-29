---
{
  "kind": "agent",
  "producer": "generated",
  "title": "Drafting the section",
  "description": [
    "The medications section is drafted only when the letter names a medication."
  ],
  "format": {
    "$ref": "markdown",
    "x-layout": "block"
  },
  "using": "text_writer",
  "if": {
    "or": [
      {
        "!==": [
          {
            "var": "item.id"
          },
          "medications"
        ]
      },
      {
        "===": [
          {
            "var": "node.mentions_medication.value"
          },
          true
        ]
      }
    ]
  },
  "alwaysRun": null,
  "expect": {
    "reproducible": false,
    "reads": {}
  },
  "dependsOn": {
    "model": true,
    "run": false,
    "profile": false
  },
  "prompt": {
    "format": "plaintext",
    "parts": null,
    "markers": {
      "ordered": false,
      "sentence": true
    }
  },
  "onInvalid": {
    "action": "retry",
    "sentence": true
  },
  "onEmpty": {
    "action": "retry",
    "sentence": "The section came back empty twice."
  },
  "onFailure": {
    "action": "retry",
    "sentence": true
  }
}
---
Write one section of a clinic note.

The section is called: {{ item.value.heading }}
Write at most {{ item.value.max_sentences }} sentences.
{{~ snippet.house_style.content }}

What this section holds:
{{ item.content }}

The referral letter:
{{ input.referral_letter.content }}

The visit notes:
{{ input.visit_notes.content }}
