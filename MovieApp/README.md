# Movie Database Application

An ASP.NET Core MVC application developed for **SDF101 Week 15–17: Activity 2**. The project demonstrates basic movie database operations using the Model-View-Controller (MVC) architecture.

This project is a modern adaptation of the instructor's original tutorial. It uses ASP.NET Core MVC, .NET 10, SQLite, and Entity Framework Core instead of the legacy ASP.NET MVC and SQL Server Express environment.

## Features

### Required Activity Features
- Display a list of movie records.
- Add new movie records.
- Edit existing movie records.
- View movie details.
- Validate required input fields.

### Additional Feature
- Delete movie records with a confirmation page.

## Technologies Used

- C#
- ASP.NET Core MVC
- .NET 10
- Entity Framework Core
- SQLite
- HTML
- CSS
- Bootstrap

## Database Structure

**Database:** `MoviesDB.db`

**Table:** `Movies`

| Column | Data Type | Constraints |
|---|---|---|
| Id | Integer | Primary Key, Auto-generated |
| Title | String | Required, Maximum 100 characters |
| Director | String | Required, Maximum 100 characters |
| DateReleased | DateTime | Required |

## Sample Movie Records

| Title | Director | Date Released |
|---|---|---|
| Inception | Christopher Nolan | 2010-07-16 |
| Interstellar | Christopher Nolan | 2014-11-07 |
| The Dark Knight | Christopher Nolan | 2008-07-18 |
| Avatar | James Cameron | 2009-12-18 |
| Titanic | James Cameron | 1997-12-19 |

## Project Structure

```text
MovieApp/
├── App_Data/
│   └── MoviesDB.db
├── Controllers/
│   └── MoviesController.cs
├── Data/
│   └── MoviesDBContext.cs
├── Models/
│   └── Movie.cs
├── Views/
│   ├── Movies/
│   │   ├── Index.cshtml
│   │   ├── Create.cshtml
│   │   ├── Edit.cshtml
│   │   ├── Details.cshtml
│   │   └── Delete.cshtml
│   └── Shared/
├── wwwroot/
├── Program.cs
├── MovieApp.csproj
└── README.md