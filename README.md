# Video Game Shop Management System

A desktop inventory and user-management application for a video game store, built in **C# / .NET (Windows Forms)** with **ADO.NET** and **SQL Server LocalDB**. It was built for the CSC 2210 — Object Oriented Programming 2 coursework, demonstrating class-based encapsulation, a data-access layer separated from the UI, and role-based authentication.

The solution is made up of two Windows Forms applications that share the same data-access classes:

| Project | Purpose |
|---|---|
| `Login-and-Register-main-20261203T080719Z-1-001/Login-and-Register-main/Login and Register` | The main app: Login, Sign-Up, and a Dashboard that launches the inventory screen |
| `EmployeeDetails-20261203T080719Z-1-001/EmployeeDetails/EmployeeDetails` | The Game inventory CRUD screen (`Form1`), also runnable standalone |

`Form1`, `Form1.Designer.cs`, `Form1.resx`, and `Game.cs` are **linked** into the "Login and Register" project (not copied) — editing them from either project edits the same file on disk, and both apps compile the identical source.

## Key Features

- **User Login & Sign-Up** — authenticates against a `Users` table, with passwords stored as SHA-256 hashes (never plain text). Sign-up lets a new user pick a role (`Admin` or `Staff`).
- **Role-based dashboard** — after logging in, the user lands on a simple welcome dashboard with an **Employee** button that opens the Game inventory screen.
- **Full Game inventory CRUD**:
  - **Add** a new game (Title, Genre, Platform, Price, Stock Quantity, Release Year)
  - **View** all games in a `DataGridView`
  - **Search / Filter** by Title, Genre, or Platform (with a "Show All" to clear the filter)
  - **Update** a game by selecting its row, editing the fields, and saving
  - **Delete** a selected game, with a confirmation prompt (restricted to the `Admin` role in the main app)
- **Input & stock validation** — Title/Genre/Platform are required, Price must be greater than 0, Stock Quantity must be 0 or more, and Release Year is range-checked.

## Tech Stack & OOP Architecture

- **Language / Runtime:** C# on .NET Framework (Windows Forms)
- **UI:** Windows Forms (`frmLogin`, `frmRegister`, `frmDashboard`, `Form1`)
- **Data access:** ADO.NET (`System.Data.SqlClient`) with parameterized queries throughout (no string-concatenated SQL)
- **Database:** SQL Server / LocalDB (`(localdb)\MSSQLLocalDB`)

Object-oriented structure:
- **Model / service classes** (`Game.cs`, `User.cs`) encapsulate both the entity's data (auto-implemented properties) and its own data-access logic (`GetGames`, `SearchGames`, `InsertGame`, `UpdateGame`, `DeleteGame`, `ValidateLogin`, `RegisterUser`) — the UI layer never writes raw SQL itself.
- **Encapsulation:** connection strings and SQL text are `private`/`private static readonly` members of the class that owns them; forms only call public methods.
- **Separation of concerns:** forms (`frmLogin`, `frmRegister`, `frmDashboard`, `Form1`) handle only UI events and validation feedback; all persistence goes through `Game` and `User`.

## Database Schema

**`Users`**

| Column | Type | Notes |
|---|---|---|
| `UserId` | `INT IDENTITY(1,1)` | Primary key |
| `Username` | `NVARCHAR(50)` | Unique, not null |
| `Password` | `NVARCHAR(256)` | SHA-256 hash, not null |
| `Role` | `NVARCHAR(20)` | `Admin` or `Staff`, defaults to `Staff` |

**`Games`**

| Column | Type | Notes |
|---|---|---|
| `GameId` | `INT IDENTITY(1,1)` | Primary key |
| `Title` | `NVARCHAR(150)` | Not null |
| `Genre` | `NVARCHAR(50)` | Not null |
| `Platform` | `NVARCHAR(50)` | Not null |
| `Price` | `DECIMAL(10,2)` | Not null, must be > 0 |
| `StockQuantity` | `INT` | Not null, must be ≥ 0 |
| `ReleaseYear` | `INT` | Not null |

The setup script also seeds four sample games.

## Setup & How to Run

### 1. Create the database

Open the setup script with SSMS, Azure Data Studio, or `sqlcmd`, pointed at your LocalDB instance:

```
Login-and-Register-main-20261203T080719Z-1-001/Login-and-Register-main/dbo.Table.sql
```

Using `sqlcmd`:

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -Q "IF DB_ID('dbVideoGameShop') IS NULL CREATE DATABASE dbVideoGameShop;"
sqlcmd -S "(localdb)\MSSQLLocalDB" -d dbVideoGameShop -i "Login-and-Register-main-20261203T080719Z-1-001\Login-and-Register-main\dbo.Table.sql"
```

This creates the `Users` and `Games` tables and seeds four sample games. The `Users` table starts empty — register an account from the app's Sign-Up screen (or insert one with a SHA-256-hashed password) before logging in.

### 2. Configure the connection string

Both projects' `App.config` already point at:

```xml
<connectionStrings>
  <add name="connString" connectionString="Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=dbVideoGameShop;Integrated Security=True;Connect Timeout=30;Encrypt=False;"/>
</connectionStrings>
```

If your SQL Server instance name or auth method differs, update the `connectionString` value in:
- `Login-and-Register-main-20261203T080719Z-1-001/Login-and-Register-main/Login and Register/App.config`
- `EmployeeDetails-20261203T080719Z-1-001/EmployeeDetails/EmployeeDetails/App.config`

### 3. Build and run in Visual Studio

1. Open `Login-and-Register-main-20261203T080719Z-1-001/Login-and-Register-main/Login and Register.sln` in Visual Studio.
2. Set **"Login and Register"** as the startup project (it's the main entry point: Login → Register → Dashboard → Employee).
3. Build the solution (`Ctrl+Shift+B`) and run (`F5`).
4. Sign up for an account (pick `Admin` to get Delete access on the Game screen), then log in.

The `EmployeeDetails` project can also be run on its own — it opens directly to the Game inventory screen (`Form1`) and uses the same database.

### Command-line build (alternative to Visual Studio)

```powershell
dotnet build "Login-and-Register-main-20261203T080719Z-1-001\Login-and-Register-main\Login and Register.sln"
```
