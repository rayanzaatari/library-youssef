

\# Library Management System



A Library Management System developed using C# and .NET 10 as part of the Step Forward IT Software Development Internship.



\## Technologies Used



\- C#

\- .NET 10

\- ASP.NET Core

\- Entity Framework Core

\- SQL Server Express

\- Git and GitHub



\## Project Architecture



The solution follows a layered architecture:



\- \*\*Domain:\*\* Contains the core entities and business models.

\- \*\*Application:\*\* Contains application logic and use cases.

\- \*\*Infrastructure:\*\* Handles database access and Entity Framework Core configurations.

\- \*\*Web:\*\* Contains the ASP.NET Core web application.

\- \*\*Tests:\*\* Contains automated unit tests.



\## Database



The project uses SQL Server with Entity Framework Core Code First.



Main entities include:



\- Books

\- Authors

\- Categories

\- Loans

\- Stock Movements



\## Prerequisites



\- .NET 10 SDK

\- SQL Server Express

\- Visual Studio 2022 or later



\## Setup Instructions



1\. Clone the repository:



&#x20;  ```bash

&#x20;  git clone https://github.com/rayanzaatari/library-youssef.git

&#x20;  ```



2\. Navigate to the project directory:



&#x20;  ```bash

&#x20;  cd library-youssef

&#x20;  ```



3\. Configure the SQL Server connection string in:



&#x20;  `src/LibrarySystem.Web/appsettings.Development.json`



4\. Restore dependencies:



&#x20;  ```bash

&#x20;  dotnet restore LibrarySystem.slnx

&#x20;  ```



5\. Apply database migrations:



&#x20;  ```bash

&#x20;  dotnet ef database update -p src/LibrarySystem.Infrastructure -s src/LibrarySystem.Web

&#x20;  ```



6\. Run the application:



&#x20;  ```bash

&#x20;  dotnet run --project src/LibrarySystem.Web

&#x20;  ```



\## Build and Test



Build the solution:



```bash

dotnet build LibrarySystem.slnx

```



Run automated tests:



```bash

dotnet test LibrarySystem.slnx

```



\## Continuous Integration



GitHub Actions automatically restores, builds, and tests the solution when code is pushed or a Pull Request is opened against the `main` or `develop` branches.



\## Author



Developed as part of the Step Forward IT Software Development Internship — Batch 3.



