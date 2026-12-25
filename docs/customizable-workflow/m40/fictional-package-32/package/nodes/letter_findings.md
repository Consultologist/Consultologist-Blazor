---
{
  "kind": "detect",
  "producer": "detected",
  "title": "Finding the clinical terms in the letter",
  "description": null,
  "format": "health_findings",
  "using": "health_text",
  "if": null,
  "alwaysRun": null,
  "expect": {
    "reproducible": {
      "findings": true,
      "relations": true
    },
    "reads": {}
  },
  "dependsOn": {
    "model": true,
    "run": false,
    "profile": false
  },
  "with": {
    "text": "input.referral_letter.content"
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
