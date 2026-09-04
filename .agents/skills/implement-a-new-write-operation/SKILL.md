---
name: implement-a-new-write-operation
description: Implement A New Write Operation
---
## Skill: Implement A New Write Operation

Preferred pattern:

1. Add/adjust model
2. Add/adjust DTO
3. Update mappers
4. Add operation contract
5. Implement service
6. Implement repository
7. Add/update controller endpoint
8. Build host

Standards:
- use `Async` suffix
- pass `CancellationToken`
- keep business rules out of controllers
- throw `KeyNotFoundException` for missing update targets when the controller should return `404`

