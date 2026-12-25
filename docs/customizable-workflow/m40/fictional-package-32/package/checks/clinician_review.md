---
{
  "kind": "computed",
  "producer": "computed",
  "title": "The clinician has read the draft",
  "description": [
    "Fails while the input 'clinician_reviewed' is off. An input alone decides it."
  ],
  "format": "check_result",
  "if": null,
  "expect": {
    "reproducible": {
      "pass": true,
      "message": true,
      "uncovered": true,
      "untested": true,
      "passed": true,
      "total": true
    },
    "reads": {
      "model": false
    }
  },
  "dependsOn": {
    "model": false,
    "run": false,
    "profile": false
  },
  "expression": {
    "object": {
      "pass": {
        "var": "input.clinician_reviewed.value"
      },
      "message": {
        "if": [
          {
            "var": "input.clinician_reviewed.value"
          },
          null,
          "The clinician has not confirmed reading the draft against the letter."
        ]
      },
      "uncovered": null,
      "untested": null,
      "passed": null,
      "total": null
    }
  }
}
---
