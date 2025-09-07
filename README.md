# FalcoServer

A functional-first web API built with F# and the Falco framework, demonstrating modern F# web development patterns with type-safe database operations and clean domain modeling.

## Overview

This project showcases a RESTful API server built using:
- **F#** - Functional programming language
- **Falco** - Lightweight, functional-first web framework for ASP.NET Core
- **Dapper.FSharp** - Type-safe SQL query builder for F#
- **SQLite** - In-memory database for data persistence
- **FSharp.SystemTextJson** - F#-aware JSON serialization

## Architecture

The project follows a modular, domain-driven design where each feature is organized into separate modules:

```
Server/
├── Common/              # Shared utilities and patterns
│   ├── Database.fs      # Database connection and type handlers
│   ├── Json.fs          # JSON serialization configuration
│   ├── Result.fs        # Custom Result type and computation expressions
│   └── Pagination.fs    # Pagination utilities
├── People/              # Example domain module
│   ├── Models.fs        # Domain types and validation
│   ├── Data.fs          # Database operations
│   ├── Handlers.fs      # HTTP request handlers
│   ├── Route.fs         # Endpoint definitions
│   └── people.http      # HTTP test file
└── Program.fs           # Application entry point
```

## Features

- **Type-safe database operations** using Dapper.FSharp query expressions
- **Strong typing** with wrapper types for IDs and extensible union types
- **Functional error handling** with custom Result types
- **In-memory SQLite database** with shared cache for development
- **JSON API** with F#-aware serialization for union types
- **HTTP test files** for easy endpoint testing

## Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later
- [Fantomas](https://fsprojects.github.io/fantomas/) for F# code formatting (optional)

## Getting Started

### 1. Clone the Repository

```bash
git clone <repository-url>
cd FalcoServer
```

### 2. Restore Dependencies

```bash
dotnet restore
```

### 3. Run the Application

```bash
dotnet run --project Server/Server.fsproj
```

The server will start and listen on `https://localhost:5001`.

### 4. Test the API

Use the provided HTTP test files to interact with the API:

- Open `Server/People/people.http` in VS Code with the REST Client extension
- Or use curl/Postman with the following endpoints:

```bash
# Get all people (with pagination)
GET https://localhost:5001/people?page[number]=1&page[size]=10

# Get person by ID
GET https://localhost:5001/people/1

# Create a new person
POST https://localhost:5001/people
Content-Type: application/json

{
    "name": "John Doe",
    "birthDate": "1990-01-01",
    "age": 34,
    "gender": { "type": "Male" }
}

# Update a person
PUT https://localhost:5001/people/1
Content-Type: application/json

{
    "id": 1,
    "name": "Jane Doe",
    "birthDate": "1990-01-01",
    "age": 34,
    "gender": { "type": "Female" }
}

# Delete a person
DELETE https://localhost:5001/people/1
```

## Development Setup

### Code Formatting

The project uses Fantomas for F# code formatting. To set it up:

```bash
dotnet new tool-manifest
dotnet tool install fantomas
```

### VS Code Configuration

Add these settings to your VS Code workspace:

```json
{
    "editor.inlayHints.enabled": "offUnlessPressed",
    "editor.fontFamily": "'Fira Code', 'Cascadia Code'",
    "editor.fontLigatures": true,
    "[fsharp]": {
        "editor.defaultFormatter": "paolodellepiane.fantomas-fmt",
        "editor.formatOnSave": true
    },
    "files.associations": {
        "*.fs": "fsharp"
    }
}
```

## Project Structure Explained

### Domain Modules
Each domain feature (like `People`) follows a consistent 4-file pattern:
- **Models.fs** - Domain types, validation, and database type handlers
- **Data.fs** - Database operations using Dapper.FSharp
- **Handlers.fs** - HTTP handlers for CRUD operations
- **Route.fs** - Endpoint route definitions

### Common Utilities
- **Database.fs** - Shared database connection and custom type handlers
- **Json.fs** - JSON serialization with F# union type support
- **Result.fs** - Functional error handling patterns
- **Pagination.fs** - Reusable pagination logic

## Key Patterns

### Strong Typing
```fsharp
type PersonId = private | PersonId of int64
type Gender = Male | Female | Others of string | Unspecified
```

### Type-Safe Database Queries
```fsharp
select {
    for p in table<Person> do
        where (p.id = id)
}
|> conn.SelectAsync<Person>
```

### Functional Error Handling
```fsharp
let asGetResult person =
    match person with
    | Some _ -> Success person
    | None -> Failure [ "Person not found" ]
```

## Adding New Features

1. Create a new folder under `Server/` (e.g., `Products/`)
2. Add the 4-file pattern: `Models.fs`, `Data.fs`, `Handlers.fs`, `Route.fs`
3. Register database initialization in `Program.fs`
4. Add routes to the main endpoints list
5. Update `Server.fsproj` with correct file order

## Technology Stack

- **[Falco](https://www.falcoframework.com/)** - Functional web framework for F#
- **[Dapper.FSharp](https://github.com/Dzoukr/Dapper.FSharp)** - Type-safe SQL query builder
- **[FSharp.SystemTextJson](https://github.com/Tarmil/FSharp.SystemTextJson)** - F#-aware JSON serialization
- **[Microsoft.Data.Sqlite](https://docs.microsoft.com/en-us/dotnet/api/microsoft.data.sqlite)** - SQLite database provider
