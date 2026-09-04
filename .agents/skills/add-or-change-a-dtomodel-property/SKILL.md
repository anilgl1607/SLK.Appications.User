---
name: add-or-change-a-dtomodel-property
description: Add Or Change A DTO/Model Property
---
## Skill: Add Or Change A DTO/Model Property

Update in this order:

1. `SLK.Models`
2. `SLK.Dto`
3. DTO Mapperly mappings
4. entity mapper
5. EF entity if persisted
6. controller/service/repository logic

Verification:
- build the smallest impacted project
- then build the API host

