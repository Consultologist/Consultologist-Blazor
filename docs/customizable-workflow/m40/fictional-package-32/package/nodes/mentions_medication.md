---
{
  "kind": "computed",
  "producer": "computed",
  "title": "Checking whether the letter names a medication",
  "description": [
    "True when a finding is a medication name that the letter states as a fact."
  ],
  "format": "boolean",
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
  },
  "expression": {
    "some": [
      {
        "var": "node.letter_findings.value.findings"
      },
      {
        "and": [
          {
            "===": [
              {
                "var": "item.value.category"
              },
              "medication_name"
            ]
          },
          {
            "===": [
              {
                "var": "item.value.certainty"
              },
              "positive"
            ]
          }
        ]
      }
    ]
  },
  "onEmpty": {
    "action": "accept",
    "sentence": false
  }
}
---
