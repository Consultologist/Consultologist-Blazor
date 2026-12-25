---
{
  "kind": "agent",
  "producer": "quoted",
  "title": "Picking out the key points",
  "description": [
    "Every quote is checked against the letter and the notes."
  ],
  "format": {
    "$ref": "key_points",
    "x-evidence": "quoted"
  },
  "using": "custom_json",
  "if": null,
  "alwaysRun": null,
  "expect": {
    "reproducible": {
      "summary": false,
      "terms": false,
      "evidence": false
    },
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
    "action": "fail",
    "sentence": true
  },
  "onFailure": {
    "action": "retry",
    "sentence": true
  }
}
---
Read the referral letter and the visit notes below.

Write a summary of two or three sentences.
List at most five clinical terms that the letter names. Write each as one concept, in lower case.
For each thing you state, quote the words that say it.
{{~ snippet.house_style.content }}

The referral letter:
{{ input.referral_letter.content }}

The visit notes:
{{ input.visit_notes.content }}
