# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Environment

- Platform: Windows 11, bash shell available
- .NET: 8.0.419 LTS
- Framework: ASP.NET Core Web API
- Database: SQLite (file-based, `todos.db`)
- Language: C# with modern patterns (record types, top-level statements, nullable reference types enabled)

## Getting Started

### Prerequisites
- .NET 8 SDK installed (check with `dotnet --version`)
- Git installed

### Setup and Run

1. **Restore NuGet packages:**
   ```bash
   dotnet restore
   ```

2. **Build the project:**
   ```bash
   dotnet build
   ```

3. **Run the API:**
   ```bash
   dotnet run
   ```

   The API starts at: `https://localhost:7001` (or configured port)

4. **View Swagger UI:**
   - Navigate to: `https://localhost:7001/` (redirects to Swagger UI)
   - Swagger endpoint: `/swagger/index.html`
   - API spec: `/swagger/v1/swagger.json`

### Database Migrations

Entity Framework Core migrations are configured with SQLite:

```bash
# Create new migration
dotnet ef migrations add MigrationName

# Apply migrations (auto-runs on app start)
dotnet ef database update
```

Database file: `todos.db` (created automatically on first run)

## Project Structure

```
CSharpTodoApi/
├── Controllers/
│   └── TodosController.cs        # API endpoints
├── Data/
│   └── TodoDbContext.cs          # Entity Framework DbContext
├── Dtos/
│   ├── CreateTodoDto.cs          # Request DTO
│   ├── UpdateTodoDto.cs          # Update request DTO
│   └── TodoDto.cs                # Response DTO
├── Models/
│   └── Todo.cs                   # Domain model
├── Services/
│   └── TodoService.cs            # Business logic & interfaces
├── Program.cs                    # Startup configuration
├── appsettings.json              # Configuration
└── CSharpTodoApi.csproj          # Project file
```

## Architecture

### Design Patterns Used

- **Dependency Injection**: Services registered in DI container
- **Repository Pattern**: Entity Framework Core as data access layer
- **Service Layer**: Business logic separated from controllers
- **DTO Pattern**: Data Transfer Objects for request/response separation
- **Interface Segregation**: Service interfaces define contracts

### Key Components

**Models** (`Models/Todo.cs`):
- Domain model representing a Todo item
- Properties: Id, Title, Description, IsCompleted, CreatedAt, UpdatedAt, DueDate

**DbContext** (`Data/TodoDbContext.cs`):
- Entity Framework configuration
- Table mapping and constraints
- Column specifications (max length, required fields, defaults)

**DTOs** (`Dtos/`):
- `TodoDto` - Response model
- `CreateTodoDto` - Create request model
- `UpdateTodoDto` - Update request model (partial updates)

**Service** (`Services/TodoService.cs`):
- `ITodoService` interface - Contract definition
- `TodoService` class - Implementation with CRUD operations
- MapToDto helper for model-to-DTO conversion

**Controller** (`Controllers/TodosController.cs`):
- RESTful endpoints
- HTTP status codes (201 Created, 204 No Content, 404 Not Found)
- Input validation
- Error responses

## API Endpoints

### Todos

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/todos` | Get all todos |
| GET | `/api/todos/{id}` | Get specific todo |
| POST | `/api/todos` | Create new todo |
| PUT | `/api/todos/{id}` | Update todo |
| DELETE | `/api/todos/{id}` | Delete todo |
| PATCH | `/api/todos/{id}/complete` | Mark todo as complete |

### Request Examples

**Create Todo (POST /api/todos):**
```json
{
  "title": "Learn C#",
  "description": "Master C# and ASP.NET Core",
  "dueDate": "2026-04-30T00:00:00Z"
}
```

**Update Todo (PUT /api/todos/1):**
```json
{
  "title": "Learn C# Advanced",
  "isCompleted": false
}
```

**Response (Todo):**
```json
{
  "id": 1,
  "title": "Learn C#",
  "description": "Master C# and ASP.NET Core",
  "isCompleted": false,
  "createdAt": "2026-03-28T12:00:00Z",
  "updatedAt": "2026-03-28T12:00:00Z",
  "dueDate": "2026-04-30T00:00:00Z"
}
```

## Development Workflow

### Adding New Features

1. **Add model property** to `Models/Todo.cs`
2. **Update DbContext** - Add property configuration in `OnModelCreating`
3. **Create migration**: `dotnet ef migrations add <name>`
4. **Update DTOs** - Add properties to Dtos if needed
5. **Update Service** - Add methods to `ITodoService` and `TodoService`
6. **Add Controller endpoint** - Map HTTP endpoint in `TodosController`
7. **Test** with Swagger UI or tools like curl/Postman

### Testing the API

**Using Swagger UI:**
- Navigate to `https://localhost:7001`
- Click "Try it out" on any endpoint
- Enter parameters and view responses

**Using curl:**
```bash
# Get all todos
curl https://localhost:7001/api/todos

# Create todo
curl -X POST https://localhost:7001/api/todos \
  -H "Content-Type: application/json" \
  -d '{"title":"My Todo"}'

# Update todo
curl -X PUT https://localhost:7001/api/todos/1 \
  -H "Content-Type: application/json" \
  -d '{"isCompleted":true}'
```

**Using VS Code REST Client:**
- Install "REST Client" extension
- Create `test.http` file with endpoints
- Click "Send Request" above each endpoint

## Configuration

### appsettings.json

Default configuration:
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information"
    }
  },
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=todos.db"
  },
  "AllowedHosts": "*"
}
```

### Environment-Specific

- `appsettings.Development.json` - Development overrides
- `appsettings.Production.json` - Production overrides (create as needed)

## Key Technologies

- **C# 12** - Latest language features
- **ASP.NET Core 8** - Web framework
- **Entity Framework Core 8** - ORM
- **SQLite** - Embedded database
- **Swagger/OpenAPI** - API documentation

## Common Tasks

### Add a new Todo property

1. Add to `Models/Todo.cs`:
   ```csharp
   public string? Priority { get; set; }
   ```

2. Configure in `Data/TodoDbContext.cs`:
   ```csharp
   entity.Property(e => e.Priority).HasMaxLength(20);
   ```

3. Create migration:
   ```bash
   dotnet ef migrations add AddPriorityToTodo
   dotnet ef database update
   ```

4. Update DTOs to include the new property

5. Service already uses reflection, DTOs need manual update

### Run Tests (when added)

```bash
dotnet test
```

### Debug

```bash
# Run with debug symbols
dotnet run --configuration Debug

# Attach debugger in VS Code or Visual Studio
```

## Best Practices in This Project

- **Nullable reference types enabled**: `#nullable enable` context
- **Async/await patterns**: All I/O operations are async
- **Dependency injection**: Constructor injection for loose coupling
- **DTOs for API boundaries**: Separate internal models from API contracts
- **Input validation**: Check required fields and constraints
- **Proper HTTP status codes**: 200, 201, 204, 404, 400 based on operation
- **Error responses**: Consistent error message format
- **Timestamps**: UTC timestamps for CreatedAt, UpdatedAt

## Troubleshooting

**Build fails with "Type or namespace name could not be found":**
- Run `dotnet restore`
- Check that all packages are installed correctly

**SQLite database locked:**
- Ensure only one instance of the app is running
- Delete `todos.db` and restart (will create fresh database)

**HTTPS certificate issues:**
- Run: `dotnet dev-certs https --trust`
- Add `--no-https` flag when running: `dotnet run --no-https`

**Port already in use:**
- Check `Properties/launchSettings.json` for configured ports
- Or run with different port: `dotnet run -- --urls "http://localhost:5000"`

## Further Development

- Add authentication/authorization
- Add paging and filtering to GetAllTodos
- Add unit tests with xUnit
- Add logging with Serilog
- Add validation with FluentValidation
- Add API versioning
- Add caching with Redis
- Deploy to Azure, AWS, or Docker
