---
{
  "title": "Review reminder",
  "description": [
    "A fixed sentence. The clinician chooses it for a run, and a question decides whether it fits."
  ],
  "if": {
    "var": "input.include_review_reminder.value"
  },
  "format": "plaintext",
  "instruction": [
    "A fixed reminder to book a review visit goes on a line of its own at this place.",
    "Put its marker there:",
    "{{~ macro.review_reminder.content }}"
  ],
  "classifier": {
    "producer": "generated",
    "format": {
      "$ref": "judgement",
      "x-evidence": "none"
    },
    "using": "judgement",
    "body": [
      "{{ input.visit_notes.content }}"
    ],
    "question": [
      "Do the notes say that the patient should come back for a review visit?"
    ],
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
      "action": "accept",
      "sentence": false
    },
    "onFailure": {
      "action": "retry",
      "sentence": true
    },
    "expect": {
      "reproducible": {
        "answer": false,
        "reason": false,
        "evidence": false
      },
      "reads": {}
    }
  }
}
---
Please book a review visit within three months. Call the front desk if you need to come sooner.
