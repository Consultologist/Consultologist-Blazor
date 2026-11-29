---
{"kind":"agent","producer":"generated","label":"Drafting the cover note","description":null,"format":"markdown_block","reproducible":false,"modelDerived":true,"runDependent":false,"profileCarrying":false,"if":{"===":[{"var":"node.urgent_plan.state"},"completed"]},"onInvalid":"fail","failIfEmpty":null,"parts":null,"ordered":false}
---
Write a short cover note for an urgent letter from these problem paragraphs.
{{ node.problem_loop.content }}
