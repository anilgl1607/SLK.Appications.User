---
name: fix-mapperly-issues
description: Fix Mapperly Issues
---
## Skill: Fix Mapperly Issues

Checklist:

1. Compare model, DTO, entity, and mapper signatures.
2. Verify every `nameof(...)` in Mapperly attributes points to a real property.
3. Remove or update stale ignore attributes.
4. Build the mapper-owning project first.

Common repo pitfall:
- `EntityMapper.cs` may fail if `RoleDto` and mapper attributes drift apart.

