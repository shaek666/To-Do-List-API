# To-Do List API

A task management API with user authentication and full CRUD operations.
Each user can only access their own tasks.

## Features

- User registration and login
- JWT-based authentication
- Create, read, update, and delete tasks
- Task status tracking (Pending, InProgress, Completed)
- Pagination with offset-based paging
- Case-insensitive search on task title
- Status filter
- Global exception handling middleware
- Request rate limiting (100 requests per minute)
- Swagger UI documentation

## Tech Stack

| Layer             | Technology                 |
| ----------------- | -------------------------- |
| Runtime           | .NET 10                    |
| Database          | PostgreSQL 16 (via Docker) |
| ORM               | Entity Framework Core 10   |
| Auth              | JWT with HMAC-SHA256       |
| Password hashing  | BCrypt (BCrypt.Net-Next)   |
| API documentation | Swagger (Swashbuckle)      |

## Quick Start

**Prerequisites:** .NET 10 SDK and Docker.

1. Start the PostgreSQL database.

```
docker compose up -d
```

2. Apply the database migration.

```
dotnet ef database update
```

3. Start the application.

```
dotnet run
```

4. Open the Swagger UI.

```
http://localhost:5265/swagger
```

Use the register endpoint to create a new user.
Copy the token from the response.
Click the Authorize button and paste the token.
You can now test all task endpoints.

## API Endpoints

### Auth (public)

| Method   | Path                   | Description             |
| -------- | ---------------------- | ----------------------- |
| `POST` | `/api/auth/register` | Register a new user     |
| `POST` | `/api/auth/login`    | Log in with credentials |

### Tasks (requires Bearer token)

| Method     | Path                | Description       |
| ---------- | ------------------- | ----------------- |
| `GET`    | `/api/tasks`      | List all tasks    |
| `GET`    | `/api/tasks/{id}` | Get a task by ID  |
| `POST`   | `/api/tasks`      | Create a new task |
| `PATCH`  | `/api/tasks/{id}` | Update a task     |
| `DELETE` | `/api/tasks/{id}` | Delete a task     |

The `GET /api/tasks` endpoint supports these query parameters:

| Parameter   | Type   | Default | Description                                       |
| ----------- | ------ | ------- | ------------------------------------------------- |
| `Status`  | string | (none)  | Filter by status (Pending, InProgress, Completed) |
| `Search`  | string | (none)  | Case-insensitive search on title                  |
| `Page`    | int    | 1       | Page number for pagination                        |
| `PerPage` | int    | 20      | Items per page (max 100)                          |

## Environment Variables

The configuration is in `appsettings.Development.json`.
In production, replace the values with environment variables.

| Key                                     | Description                                  |
| --------------------------------------- | -------------------------------------------- |
| `Jwt:Secret`                          | Symmetric key for JWT signing (min 32 chars) |
| `Jwt:ExpiryHours`                     | Token lifetime in hours                      |
| `ConnectionStrings:DefaultConnection` | PostgreSQL connection string                 |

The dev secret is `this-is-a-development-key-replace-in-production-min-32-chars!!`.
Replace it before deployment.

## Project Structure

```
Controllers/            API endpoints (AuthController, TasksController)
Services/               Business logic (AuthService, TaskService)
Models/                 Entity classes (User, TodoTask)
Dtos/                   Request and response data transfer objects
Data/                   DbContext and EF Core configuration
Middleware/             Global exception handling middleware
Migrations/             EF Core database migrations
Properties/             Launch settings
```

## Scope

**This API provides:**

- User authentication with registration and login.
- Full CRUD for personal tasks.
- Task status tracking through defined states.
- Paginated, searchable, and filterable task lists.
- Structured error responses for all failure modes.

**This API does not provide:**

- Refresh tokens. Access tokens only.
- Email verification or password reset.
- Role-based access control. All users have the same permissions.
- Integration tests. The codebase targets unit-testable service layers.
