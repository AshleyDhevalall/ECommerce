# AGENTS.md

## Project Context
- **Tech Stack:** C# 12 / .NET 8 Web API
- **Dependency Injection:** Native .NET `IServiceCollection`
- **Testing:** xUnit with FluentAssertions and Moq

## Working Agreements
- **Architecture:** Follow Clean Architecture principles (Domain -> Application -> Infrastructure -> WebAPI).
- **Style:** Strict C# PascalCase for properties/methods, camelCase for local variables, and `_camelCase` for private fields.
- **Asynchronous:** Always use `async` / `await` down to the data access layer. Never use `.Result` or `.Wait()`.
- **Nullable Context:** `<Nullable>enable</Nullable>` is on. Do not suppress null warnings with `!`.

## Verification Commands
- **Build & Check:** `dotnet build`
- **Run Tests:** `dotnet test`
- **Format Code:** `dotnet format`

## Execution Plans Workflow
- When writing complex features or significant refactors, use an ExecPlan (as described in .agent/PLANS.md) from design to implementation.
