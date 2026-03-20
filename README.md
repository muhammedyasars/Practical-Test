# Task Management System (Clean Architecture)

This is a simple Task Management Web API built using ASP.NET Core by following Clean Architecture.

## Architecture

The project is divided into 4 layers:

* Domain → contains core models like Task and basic interfaces
* Application → contains business logic, DTOs, and services
* Infrastructure → handles database using EF Core and repository implementations
* API → controllers and endpoints

## Prerequisites

* .NET SDK (9.0 or above)
* SQL Server (I'm using: YAAZOOZ\SQLEXPRESS)

## Setup

1. Check the connection string in `appsettings.json` and update if needed
2. Run database migrations (or you can use `EnsureCreated()` for quick setup)
3. Run the project using:

```
dotnet run --project TaskManagementSystem.Api
```

## Authentication (Simulated)

This project uses a simple custom middleware for authentication.

To test in Swagger:

* For Admin → use `admin` as Bearer token
* For User → use `user` as Bearer token

## Features

* Create Task → Any logged-in user can create a task
* Update Task → Only the owner can update their task
* Get Tasks →

  * User → only their tasks
  * Admin → all tasks
* Mark as Completed → Only Admin can do this

## Testing

Unit tests are included.

Run using:

```
dotnet test
```
