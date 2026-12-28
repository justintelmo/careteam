# CareTeam

Prototype care-coordination app for a PACE-style care team. Portfolio project aimed at a .NET/Azure role, so code should look like a careful enterprise codebase. Synthetic data only; never add real patient data.

## Stack
- `src/CareTeam.Api`: ASP.NET Core Web API, .NET 10, Microsoft.Azure.Cosmos, DefaultAzureCredential
- `src/CareTeam.Functions`: Azure Functions, .NET 10 isolated worker
- `tests/CareTeam.Tests`: NUnit
- `web/`: Vite + React + TypeScript, Vitest
- `infra/`: Bicep. Every Azure resource is defined here; nothing created in the portal.
- `.github/workflows/`: CI/CD, OIDC login to Azure

## Rules
- I'm strong in C# from Unity but new to ASP.NET Core and Azure. Explain framework concepts (DI, middleware, hosting, Bicep resources) briefly when you use them.
- No keys or connection strings in code or config except the local Cosmos emulator. Use managed identity and Key Vault.
- Never log note text or participant names.
- `dotnet test` and `npm test -- --run` (in web/) must pass before a commit. Run `az bicep build --file infra/main.bicep` after Bicep edits.
- Give me deploy and `az` commands to run myself; don't run them.

## Token budget (keep usage low)
- Don't read bin/, obj/, node_modules/, dist/, lockfiles or .env files.
- Read only the files a task needs; ask me where something lives instead of scanning.
- Targeted edits, not whole-file rewrites. Show only failures or the last ~30 lines of test/build output.
