# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

This is a simplified educational ASP.NET Core Web API for playlist management using Entity Framework Core with SQLite. The API demonstrates CRUD operations, Repository Pattern with instance methods, and basic authentication (without JWT tokens) for learning purposes.

**Important**: This is a pedagogical project with simplified security - all endpoints are open (no token authentication). Passwords are stored in plain text for educational purposes.

## Technology Stack

- .NET 9.0 (ASP.NET Core)
- Entity Framework Core 9.0
- SQLite (database file: `PlaylistDB.db`)
- Swashbuckle/Swagger for API documentation
- No JWT authentication (simplified for learning)

## Common Commands

### Build and Run
```bash
# Restore dependencies
dotnet restore

# Build the project
dotnet build

# Run the application
dotnet run
```

The application starts on `https://localhost:5077/` with Swagger UI at the root.

### Database
- Database is created automatically on first run using `EnsureCreated()`
- Seed data is inserted automatically (see `AppDbContext.cs` for seed data)
- Database file: `PlaylistDB.db` in the project root
- No migrations are used (simplified approach for learning)

### Testing
- Use Swagger UI at `https://localhost:5077/` for interactive testing
- All endpoints are immediately accessible (no authentication required)
- Test credentials: `joao@email.com` / `senha123` or `maria@email.com` / `senha456`

## Architecture

This project follows a layered architecture with clear separation of concerns:

### Layer Structure

```
Controllers → Repositories → DbContext → Database
     ↓              ↓
   DTOs          Models
```

### Models (`Models/`)
Domain entities that map directly to database tables:
- `Usuario` - Users with playlists
- `Playlist` - User-owned playlists
- `Conteudo` - Content items (music, podcasts, etc.)
- `Criador` - Content creators
- `ItemPlaylist` - Join table for many-to-many relationship between Playlists and Conteudos

### Data Access (`Data/`)
- `AppDbContext` - EF Core DbContext with:
  - DbSet definitions for all entities
  - Fluent API relationship configurations in `OnModelCreating`
  - Seed data for initial testing
  - Cascade delete behaviors configured for all relationships

### Repositories (`Repositories/`)
Repository Pattern implementation using **instance methods** (not static):
- Each repository receives `AppDbContext` via dependency injection in constructor
- Repositories are registered as `Scoped` services (one instance per HTTP request)
- All repositories follow the same pattern: Get, GetByID, Add, Update, Delete
- Use Entity Framework's `Include` and `ThenInclude` for eager loading of related entities

### DTOs (`DTOs/`)
Data Transfer Objects to decouple API contracts from database models:
- Request DTOs: `Create*DTO`, `Update*DTO` for incoming data
- Response DTOs: `*DTO` for outgoing data with nested objects
- Simple DTOs: `*SimpleDTO` for nested references to avoid circular serialization

### Controllers (`Controllers/`)
API Controllers handling HTTP requests:
- `AuthController` - Login/Register (simplified, no JWT)
- `PlaylistsController` - Playlist CRUD + add content to playlist
- `UsuariosController` - User CRUD
- `ConteudosController` - Content CRUD
- `CriadoresController` - Creator CRUD

All controllers return appropriate HTTP status codes (200, 201, 400, 404, 500).

### Services (`Services/`)
- `AuthService` - Basic authentication logic (password verification in plain text)

## Key Relationships

### Entity Relationships
- `Usuario` 1:N `Playlist` - One user owns many playlists (cascade delete)
- `Criador` 1:N `Conteudo` - One creator has many contents (cascade delete)
- `Playlist` N:N `Conteudo` - Many-to-many via `ItemPlaylist` join table (cascade delete on both sides)

### Composite Primary Key
`ItemPlaylist` uses composite PK (`PlaylistID`, `ConteudoID`) to prevent duplicate content in playlists.

## Dependency Injection Configuration

All services are registered in `Program.cs`:
- `AddDbContext<AppDbContext>` - Scoped (one per request)
- `AddScoped<*Repository>` - All repositories scoped to request lifetime
- CORS policy "AllowAll" configured for development (allows any origin/method/header)

## Important Implementation Details

### Repository Pattern
- All repositories use **instance methods** with injected `AppDbContext`
- Each repository method includes try-catch blocks with console logging
- Use `Include()` for eager loading to avoid lazy loading issues
- Always call `SaveChanges()` after Add/Update/Remove operations

### Controllers
- All controllers inject repositories via constructor DI
- Controllers convert between Models and DTOs
- Error handling returns appropriate status codes with error messages
- `CreatedAtAction` used for POST endpoints to return location header

### Security Notes (Pedagogical Simplifications)
- No JWT authentication - endpoints are open
- Passwords stored in plain text (no BCrypt/hashing)
- No owner validation (any user can modify any playlist)
- CORS allows all origins (only suitable for development)

### Database Creation
`Program.cs` calls `dbContext.Database.EnsureCreated()` during startup to create the database with seed data if it doesn't exist.

## Common Development Patterns

### Adding a New Entity
1. Create model in `Models/` with navigation properties
2. Add `DbSet<T>` to `AppDbContext`
3. Configure relationships in `OnModelCreating` using Fluent API
4. Create DTOs in `DTOs/` for API contracts
5. Create repository in `Repositories/` following existing pattern
6. Register repository in `Program.cs` as `AddScoped`
7. Create controller in `Controllers/` with CRUD operations

### Working with Relationships
- Use `Include()` and `ThenInclude()` for eager loading related entities
- Configure cascade delete behavior in `AppDbContext.OnModelCreating`
- For many-to-many, use explicit join entity (`ItemPlaylist`) with composite key

### API Endpoint Patterns
- GET `/api/{resource}` - List all
- GET `/api/{resource}/{id}` - Get by ID
- POST `/api/{resource}` - Create new
- PUT `/api/{resource}/{id}` - Update existing
- DELETE `/api/{resource}/{id}` - Delete
- POST `/api/playlists/{id}/conteudos/{conteudoId}` - Add content to playlist

## Seed Data

The database includes test data for all entities:
- 2 Users (joao@email.com, maria@email.com)
- 3 Creators
- 5 Contents (music and podcasts)
- 3 Playlists with pre-assigned contents

## File Organization Notes

- All source code includes extensive pedagogical comments in Portuguese
- Console.WriteLine statements throughout for debugging/learning
- DTOs separate request/response models from database models
- No business logic in controllers - kept simple for educational purposes
