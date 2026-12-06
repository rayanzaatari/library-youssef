# Library Management System

A Library Management System developed using C# and .NET 10 as part of the Step Forward IT Software Development Internship.

## Technologies Used

- C#
- .NET 10
- ASP.NET Core
- Entity Framework Core
- SQL Server Express
- Git and GitHub

## Project Architecture

The solution follows a layered architecture:

- **Domain:** Contains the core entities and business models.
- **Application:** Contains application logic and use cases.
- **Infrastructure:** Handles database access and Entity Framework Core configurations.
- **Web:** Contains the ASP.NET Core web application.
- **Tests:** Contains automated unit tests.

## Database

The project uses SQL Server with Entity Framework Core Code First.

Main entities include:

- Books
- Authors
- Categories
- Loans
- Stock Movements

The database diagram is available in `docs/db-diagram.png`.

## Practice Folder

The `practice/` folder contains a separate C# console application demonstrating the four main Object-Oriented Programming concepts using a library example:

- Encapsulation
- Inheritance
- Polymorphism
- Abstraction

It includes examples using `LibraryItem`, `PrintedBook`, `Magazine`, and `Dvd`.

To run the practice project:

```bash
dotnet run --project practice/OopPractice
```

## Prerequisites

- .NET 10 SDK
- SQL Server Express
- Visual Studio 2022 or later

## Setup Instructions

1. Clone the repository:

   ```bash
   git clone https://github.com/rayanzaatari/library-youssef.git
   ```

2. Navigate to the project directory:

   ```bash
   cd library-youssef
   ```

3. Configure the SQL Server connection string in:

   `src/LibrarySystem.Web/appsettings.Development.json`

4. Restore dependencies:

   ```bash
   dotnet restore LibrarySystem.slnx
   ```

5. Apply database migrations:

   ```bash
   dotnet ef database update -p src/LibrarySystem.Infrastructure -s src/LibrarySystem.Web
   ```

6. Run the application:

   ```bash
   dotnet run --project src/LibrarySystem.Web
   ```

## Build and Test

Build the solution:

```bash
dotnet build LibrarySystem.slnx
```

Run automated tests:

```bash
dotnet test LibrarySystem.slnx
```

## Continuous Integration

GitHub Actions automatically restores, builds, and tests the solution when code is pushed or a Pull Request is opened against the `main` or `develop` branches.

## Author

Developed as part of the Step Forward IT Software Development Internship - Batch 3.
