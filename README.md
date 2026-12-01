# ChatRoom Legacy Code Exam

**Филип Велков, 12. А клас**

ChatRoom is an ASP.NET Core MVC application for creating chat rooms, managing members and exchanging messages.

## Requirements

- .NET 10 LTS SDK. The solution was verified with SDK **10.0.404**.
- Visual Studio 2026 with the **ASP.NET and web development** workload, or the .NET CLI.
- SQL Server Express LocalDB on Windows, or a SQL Server instance the application can reach. The tests use EF Core InMemory.

## Local database

The default connection uses Windows authentication and the `ChatRoom` database on `(localdb)\MSSQLLocalDB`. Install SQL Server Express LocalDB and run `sqllocaldb start MSSQLLocalDB` if the instance has stopped. On its first run, the application creates the database and seeds sample rooms, messages and users. An existing database is reused.

For another SQL Server instance, set `ConnectionStrings__DefaultConnection` in the environment or set the `ConnectionStrings:DefaultConnection` key with .NET user secrets for `ChatRoom.WebApp`. The chosen database account needs permission to create the database if it does not exist. Keep personal credentials in local configuration.

## Build, test and run

Open `ChatRoom.sln` in Visual Studio, set `ChatRoom.WebApp` as the startup project and press **F5**. To run the tests from Visual Studio, use **Test Explorer → Run All Tests**.

Run these commands from the solution directory if using the CLI:

```text
dotnet restore ChatRoom.sln
dotnet build ChatRoom.sln
dotnet test ChatRoom.sln
dotnet run --project ChatRoom.WebApp
```

Open [the application](https://localhost:13369) using the supplied development profile. It also listens on [HTTP port 13370](http://localhost:13370). If the development certificate is untrusted, run `dotnet dev-certs https --trust`.

| Demo username | Demo password |
| --- | --- |
| guest | guest |
| guest2 | guest2 |
| maria | maria |

## Changes

- Retargeted all five projects to `net10.0`. Aligned EF Core, SQL Server, InMemory and ASP.NET Core Identity packages on 10.0.15 and updated the NUnit test tooling.
- Moved room, home, message and member queries and business rules into four asynchronous services. MVC handles form validation, views and HTTP responses.
- Added owner-only member management. The room page shows the updated list after each change. The owner retains membership, and duplicate additions leave a single membership.
- Added NUnit assertions for room operations, membership, message persistence and authorization. Every test uses its own in-memory database.

## Source

Original teaching material by SoftUni / Software University, Software Engineering course. See the [exam instructions](docs/05.Working-with-Legacy-Code-Exam.docx) and [original ChatRoom project](https://github.com/SoftUni/ChatRoom). Third-party licenses are retained in `ChatRoom.WebApp/wwwroot/lib`.
