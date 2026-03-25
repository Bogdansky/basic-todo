# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Commands

```powershell
# Build
.\build_be.ps1       # dotnet restore + build for Backend
.\build_fe.ps1       # dotnet restore + build for Frontend

# Run
.\run_application.ps1  # Starts Backend (localhost:5288) and Frontend (localhost:5149)

# Direct dotnet commands
dotnet build Backend/Backend.csproj
dotnet build Frontend/Frontend.csproj
dotnet run --project Backend/Backend.csproj
dotnet run --project Frontend/Frontend.csproj
```

No test projects exist in this repository.

## Architecture

**Full-stack .NET 9.0**: ASP.NET Core REST API (Backend) + Blazor WebAssembly SPA (Frontend). They communicate over HTTP/JSON. Data is persisted to a local JSON file (`Backend/data/todos.json`) with `SemaphoreSlim` for thread safety — no database.

### Backend (port 5288)

Layered architecture:

- **Controllers** → **Services** → **Repository** → JSON file
- `TodoService` enforces all business rules; `JsonTodoRepository` handles file I/O
- FluentValidation validators in `Validation/` are wired via DI
- `ApiExceptionMiddleware` maps `BusinessRuleException` and `EntityNotFoundException` to HTTP responses
- CORS is pre-configured for `localhost:5149` and `localhost:7025`

**Key business rules** (in `TodoService`):
- State transitions only allowed between neighboring states (Todo↔InProgress↔Done, not Todo→Done)
- Title and Description are only editable when the item is in `Todo` state
- `CreatedDate` is immutable; `UpdatedDate` is set only on actual updates

### Frontend (port 5149)

Blazor WebAssembly with a single main component:

- `TodoBoard.razor` / `TodoBoard.razor.cs` — owns all board state: columns (Todo/InProgress/Done), drag-and-drop logic, draft card lifecycle, and revert dialogs
- `TodoApiClient` — thin HTTP wrapper; throws `TodoApiException` on errors
- `TodoCardViewModel` wraps `TodoItemDto` with UI-only state: `IsDraft`, `IsDirty`, `IsBusy`
- `board.js` (JS interop via `IJSRuntime`) — detects outside clicks to trigger revert dialogs on unsaved draft cards
- Draft cards are ephemeral new items not yet saved; they show a revert confirmation dialog on blur/outside click
