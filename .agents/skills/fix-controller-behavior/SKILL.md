---
name: fix-controller-behavior
description: Fix Controller Behavior
---
## Skill: Fix Controller Behavior

Checklist:

- Validate route/body IDs consistently.
- Return framework helpers like `BadRequest`, `NotFound`, `Ok`, `Created`, `NoContent`.
- **Do NOT use `try-catch` blocks for domain exceptions in controllers.** Rely on the Global Exception Middleware to catch and format exceptions like `KeyNotFoundException` or `OperationCanceledException`.
- Make sure `[ProducesResponseType]` exactly matches the actual return codes used inside the action (e.g., if returning `201 Created`, the attribute must be `StatusCodes.Status201Created`, not `Status200OK`).
- Keep messages resource-specific.

Common repo pitfalls:
- inverted `ErrorCode` or `ErrorMessage` checks
- `204 No Content` with a response body
- logging the wrong entity name after copy-paste
- Mismatched `[ProducesResponseType]` tags compared to the actual `StatusCode(...)` or `Ok()`/`Created()` result.
