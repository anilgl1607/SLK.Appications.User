---
name: diagnose-database-errors
description: Diagnose Database Errors
---
## Skill: Diagnose Database Errors

Checklist:

1. Inspect `appsettings.Development.json`.
2. Confirm whether the failing path uses `UserWriteOnly` or `UserReadOnly`.
3. Check `UserContext` configuration.
4. Distinguish:
   - connection failure
   - authentication failure
   - schema/table issue
   - EF mapping issue
5. Mention whether PostgreSQL verification was local-only or fully runtime-tested.

Common repo fact:
- Development points to PostgreSQL on `127.0.0.1:5432`.

