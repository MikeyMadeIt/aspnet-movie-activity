
# Movie Database

A simple movie management web application built with **ASP.NET Core Razor Pages (.NET 10)** and **SQLite**.

This project was developed for the SDF101 Week 15–17 Activity 1, which focuses on entering database data using web forms.

## Features

- **Add Movies** – Enter a movie title, genre, and release year.
- **View Movies** – Display saved movie records in a table.
- **Search by Genre** – Find movies using their genre.
- **Search by Title** – Search movie titles using partial text matches.
- **Input Validation** – Prevent submission of incomplete or invalid movie information.
- **SQLite Database** – Store movie records persistently.
- **ID-based Sorting** – Display movies in ascending ID order.

## Technologies Used

- C#
- ASP.NET Core Razor Pages
- .NET 10
- Entity Framework Core
- SQLite
- Bootstrap
- HTML and CSS

## Project Structure

```text
aspnet-movie-activity/
├── MovieDatabase/
│   ├── Data/
│   │   ├── Movie.cs
│   │   ├── MovieDbContext.cs
│   │   └── movies.db
│   ├── Pages/
│   │   ├── Index.cshtml
│   │   ├── Index.cshtml.cs
│   │   ├── Create.cshtml
│   │   ├── Create.cshtml.cs
│   │   └── Shared/
│   ├── wwwroot/
│   ├── Program.cs
│   ├── appsettings.json
│   └── MovieDatabase.csproj
└── README.md
```

## Getting Started

### Prerequisites

- .NET 10 SDK
- Visual Studio, Visual Studio Code, or GitHub Codespaces

### Installation

1. Clone the repository:

   ```bash
   git clone https://github.com/MikeyMadeIt/aspnet-movie-activity.git
   ```

2. Navigate to the project directory:

   ```bash
   cd aspnet-movie-activity/MovieDatabase
   ```

3. Restore dependencies:

   ```bash
   dotnet restore
   ```

4. Run the application:

   ```bash
   dotnet run
   ```

5. Open the local URL displayed in the terminal.

## Database

The application uses SQLite with Entity Framework Core.

The database is configured to be created automatically when the application starts for the first time.

## Learning Objectives

This activity demonstrates:

- Creating web forms.
- Handling HTTP GET and POST requests.
- Binding form inputs to C# models.
- Validating user input.
- Saving records to a database.
- Retrieving and displaying database records.
- Implementing basic search functionality.

## Author

**Michael Angelo Ricamata**

BS Computer Science Student

## Academic Project

Developed as part of SDF101 coursework.
