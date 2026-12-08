---
{"label":"Urgent letter","kind":"rendered","description":null,"format":"markdown_block","if":{"===":[{"var":"node.urgent_plan.state"},"completed"]},"check":null,"whenEmpty":"release"}
---
{{ node.urgent_plan.content | string.strip }}

{{ node.cover_note.content | string.strip }}