---
name: project-guidelines
description: Core operating rules, coding standards, and mapping rules for SLK.Applications.User
---

# AGENT.md

This file gives Gemini, ChatGPT Codex, and similar coding agents a compact operating guide for this repository.

## Project Snapshot

- Repository: `SLK.Appications.User`
- Solution file: `SLK.Appications.User.slnx`
- Main host: `src/Hosts/SLK.User.Api`
- Target framework: `.NET 10`
- Architecture style:
  - `src/Hosts`: ASP.NET API host and controllers
  - `src/Services/SLK.BServices`: business operations
  - `src/Services/SLK.Dto`: DTOs and Mapperly DTO mappers
  - `src/Data/SLK.DataAccess`: repositories and entity mappers
  - `src/Data/SLK.EfCore`: EF Core DbContext, entities, mappings
  - `src/Models/SLK.Models`: API/domain-facing models
- Data access: `EntityFrameworkCore` with `Npgsql`
- Mapping: `Riok.Mapperly`
- Shared infrastructure dependency: `Core.Libraries`

## Current Reality

- Development database is configured through `src/Hosts/SLK.User.Api/appsettings.Development.json`.
- The API uses PostgreSQL and currently expects `127.0.0.1:5432`.
- A startup connectivity check exists and will fail fast when database connectivity is broken.
- There is a known compile issue in `src/Data/SLK.DataAccess/MappingProfiles/EntityMapper.cs` caused by references to `RoleDto.RolePermissions` while `RoleDto` does not define that member.

## Primary Goal For Agents

Make focused, minimal, verifiable changes that preserve the layered structure:

1. Controllers should stay thin.
2. Business rules belong in `BServices`.
3. Persistence logic belongs in `DataAccess`.
4. EF entity configuration belongs in `EfCore`.
5. Mapping changes must stay consistent across `Models`, `Dto`, entities, and Mapperly attributes.

## How To Work In This Repo

1. Read the impacted files in the full request path before editing.
2. Trace the flow across layers:
   - Controller
   - Operation service
   - Repository
   - EF context/entity/mapping
   - DTO/model mapper
3. Prefer the smallest coherent fix.
4. Build the narrowest affected project first, then the API host when possible.
5. If build failure is unrelated, report it clearly with file and reason.

## Token-Optimal Behavior

- Do not scan `bin/`, `obj/`, or `.vs/` unless debugging generated output.
- Prefer `rg` to find symbols quickly.
- Read only the files directly on the execution path first.
- Summarize findings in short bullets instead of repeating file contents.
- Avoid rewriting files for style-only changes unless the user asked.
- Reuse existing patterns from nearby files instead of inventing new abstractions.
- When a problem spans layers, inspect one representative file per layer before expanding the search.
- Do not dump long command output back to the user; extract only the actionable lines.

## C# Coding Standards For This Repo

- Keep controllers responsible for HTTP concerns only:
  - input validation
  - status code selection
- **Global Exception Middleware**: Do NOT use `try-catch` blocks inside controllers for domain exceptions. Rely on a global exception handler (e.g., Exception Middleware or Exception Filter) to catch and format `KeyNotFoundException`, and general exceptions into proper HTTP responses.
- **Dependency Injection**: Use Extension Methods (e.g., `AddDataAccessServices()`) to group and register dependencies before calling them in `Program.cs`. Keep `Program.cs` clean and organized (the "Toybox" pattern).
- Prefer constructor injection.
- Use async/await end-to-end for I/O paths.
- Accept and pass through `CancellationToken`.
- Use `ActionResult`/`IActionResult` responses that match actual outcomes:
  - `400` for invalid input
  - `404` for missing resources
  - `201` for creates
  - `200` for successful reads/updates when returning a body
  - `204` for successful deletes or empty success responses
  - `500` only for unexpected failures
- **Swagger Documentation**: Ensure `[ProducesResponseType]` exactly matches the actual status code returned (e.g., use `StatusCodes.Status201Created` if returning `201 Created`).
- Do not use exceptions for normal control flow when a boolean or not-found path is enough.
- When missing records are exceptional in a repository update path, throw `KeyNotFoundException` and let the global exception handler map it to a `404 Not Found` response.
- Keep method names explicit: `AddXAsync`, `UpdateXAsync`, `DeleteXAsync`, `SoftDeleteXAsync`.
- Use nullable reference types correctly; do not silence nullability with `!` unless justified.
- Favor `BadRequest(...)`, `NotFound(...)`, `Ok(...)`, `NoContent()` over raw `StatusCode(...)` when an explicit helper exists.
- Avoid copy-paste logging messages; make sure resource names match the actual controller or operation.

## Mapping Rules

- Any model or DTO property change must be checked in all related layers:
  - `SLK.Models`
  - `SLK.Dto`
  - `DtoMappers`
  - `EntityMapper`
  - EF entities
- Mapperly ignore attributes must reference real members.
- If a mapper attribute references a removed property, fix the mapper before attempting a full build.

## Data Access Rules

- Keep EF configuration inside `UserContext` and mapping classes under `src/Data/SLK.EfCore/Mappings`.
- Preserve retry strategy and startup connectivity behavior unless the task explicitly changes it.
- When adding write operations, verify both entity persistence and any child/related entity persistence behavior.
- Avoid multiple `SaveChangesAsync` calls in a single logical transaction unless there is a clear reason.

## Validation And Verification

- Preferred verification command for the full host:
  - `dotnet build src/Hosts/SLK.User.Api/SLK.User.Api.csproj`
- If working in a single layer, start with that project first.
- If runtime behavior depends on PostgreSQL, state whether database verification was or was not possible.

## Response Style For Agents

- Be concise.
- Lead with findings, risks, or results.
- Include exact file paths when describing changes.
- Separate:
  - what was changed
  - what was verified
  - what remains blocked

## Avoid

- Do not add broad architectural refactors unless requested.
- Do not change package versions casually.
- Do not edit generated files in `bin/` or `obj/`.
- Do not assume build failures are caused by the current task without checking the exact error.
