---
name: trace-a-request
description: Trace A Request
---
## Skill: Trace A Request

Use this path for any API bug or feature:

1. Read the controller endpoint.
2. Read the matching service in `SLK.BServices`.
3. Read the repository in `SLK.DataAccess`.
4. Read the related DTO/model mapper.
5. Read the entity and EF mapping only if persistence shape matters.

Use this for:
- wrong status codes
- validation bugs
- missing fields
- database write/read issues

Token-saving rule:
- Stop expanding once the root cause is found unless another layer must be changed.

