# Copilot Instructions for FalcoServer

## Architecture Overview

This is an F# web API built with the **Falco** framework, using SQLite with Dapper.FSharp for data access. The project follows a modular, domain-driven structure where each feature (like `People`) is organized into separate modules with clear responsibilities.

## Key Patterns & Conventions

### Module Structure
Each domain feature follows this pattern (see `Server/People/` as reference):
- `Models.fs` - Domain types, validation, and type handlers
- `Data.fs` - Database operations using Dapper.FSharp query expressions
- `Handlers.fs` - HTTP handlers organized by operation (Get, Find, Create, Update, Delete)
- `Route.fs` - Endpoint definitions using Falco routing
- `{feature}.http` - HTTP test files for manual testing

### JSON & Serialization
- Custom JSON configuration in `Common/Json.fs` uses `FSharp.SystemTextJson` with union handling
- Union types are serialized with internal tags using `WithUnionInternalTag().WithUnionNamedFields()`
- Use `asJson` and `getJson<'T>` functions for consistent serialization patterns

### Database Patterns
- In-memory SQLite database with shared cache connection string
- Custom type handlers for domain types (see `PersonIdTypeHandler`, `UnionTypeHandler<'T>`)
- Dapper.FSharp query expressions for type-safe SQL operations
- Database initialization in `Common/Database.fs` with module-specific init functions

### Error Handling
- Custom `Result<'TSuccess, 'TError>` type in `Common/Result.fs` with computation expression support
- Consistent result transformation patterns (e.g., `Person.asGetResult`, `Person.asDeleteResult`)
- Error messages focus on operation context rather than generic failures

### Strong Typing
- Wrapper types for IDs (`PersonId = private | PersonId of int64`)
- Union types for enums with extensibility (`Gender` type with `Others of string` case)
- `[<CLIMutable>]` records for Dapper compatibility

## Development Workflow

### Running the Server
```bash
dotnet run --project Server/Server.fsproj
```
Server runs on `https://localhost:5001` with Swagger-like endpoint testing via `.http` files.

### Code Formatting
- Uses Fantomas for F# formatting (configured in `initialization.md`)
- Format on save enabled for F# files

### Testing Endpoints
Use the `.http` files in feature folders (e.g., `People/people.http`) for manual API testing with variables like `@hostname` and `@port`.

## Adding New Features

1. Create feature folder under `Server/` with the 4-file pattern above
2. Add domain models with appropriate type handlers in `Models.fs`
3. Create database init function in `Data.fs` and register in `Program.fs`
4. Implement CRUD handlers following existing patterns
5. Define routes and add to main endpoints list in `Program.fs`
6. Update `Server.fsproj` with correct file order (Models → Data → Handlers → Route)

## Dependencies & Tools

- **Falco**: Functional-first web framework for F#
- **Dapper.FSharp**: Type-safe SQL query builder
- **FSharp.SystemTextJson**: F#-aware JSON serialization
- **Microsoft.Data.Sqlite**: SQLite database provider
- **Fantomas**: F# code formatter

The project prioritizes type safety, functional programming patterns, and clear separation of concerns over rapid prototyping approaches.
