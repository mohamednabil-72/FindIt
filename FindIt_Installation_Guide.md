# FindIt --- Installation & Setup Guide

This document explains everything required to prepare a new computer and
run the **FindIt --- Lost & Found Management System** project.

It is intended for anyone who downloads or receives the project for the
first time.

------------------------------------------------------------------------

## 1. Required Software

Install the following software before running the project.

  -----------------------------------------------------------------------
  Software                Requirement             Purpose
  ----------------------- ----------------------- -----------------------
  Visual Studio 2026      Recommended, with the   Open, edit, build, and
                          ASP.NET and web         run the project.
                          development workload    

  .NET 10 SDK             Required                Build and run the
                                                  project, which targets
                                                  `net10.0`.

  SQL Server Database     Required                Store application
  Engine                                          users, roles, and
                                                  lost/found item
                                                  records.

  SQL Server Management   Recommended             Connect to SQL Server
  Studio (SSMS)                                   and inspect the
                                                  database.
  -----------------------------------------------------------------------

**Target framework:** The project file `FindIt.csproj` specifies:

``` xml
<TargetFramework>net10.0</TargetFramework>
```

Make sure the .NET 10 SDK is installed. To check the installed SDKs,
run:

``` bash
dotnet --list-sdks
```

To check installed runtimes, run:

``` bash
dotnet --list-runtimes
```

> If you use Visual Studio, make sure the **ASP.NET and web
> development** workload is selected in Visual Studio Installer.

------------------------------------------------------------------------

## 2. NuGet Packages

The following NuGet packages are referenced by the project:

  --------------------------------------------------------------------------------------------------------
  Package                                                                    Version Purpose
  ----------------------------------------------------- ---------------------------- ---------------------
  `Microsoft.EntityFrameworkCore.SqlServer`                                `10.0.16` Enables Entity
                                                                                     Framework Core to
                                                                                     work with SQL Server.

  `Microsoft.EntityFrameworkCore.Tools`                                    `10.0.16` Provides Entity
                                                                                     Framework Core tools
                                                                                     in Visual Studio's
                                                                                     Package Manager
                                                                                     Console.

  `Microsoft.EntityFrameworkCore.Design`                                   `10.0.16` Provides design-time
                                                                                     services required by
                                                                                     Entity Framework Core
                                                                                     tooling and
                                                                                     migrations.

  `Microsoft.AspNetCore.Identity.EntityFrameworkCore`                      `10.0.16` Integrates ASP.NET
                                                                                     Core Identity with
                                                                                     Entity Framework Core
                                                                                     and the database.

  `Microsoft.AspNetCore.Identity.UI`                                       `10.0.16` Provides the ASP.NET
                                                                                     Core Identity UI
                                                                                     components used by
                                                                                     the project setup.
  --------------------------------------------------------------------------------------------------------

### Do I need to install these packages manually?

Usually, no. The package references are already defined in
`FindIt.csproj`.

After opening the project folder in a terminal, run:

``` bash
dotnet restore
```

This downloads the required NuGet packages.

To inspect the package references, open `FindIt.csproj`.

------------------------------------------------------------------------

## 3. Entity Framework Core CLI

The project uses Entity Framework Core migrations to create and update
the database.

Check whether the EF Core command-line tool is installed:

``` bash
dotnet ef --version
```

If the command is not available, install it:

``` bash
dotnet tool install --global dotnet-ef
```

If it is already installed and you need to update it:

``` bash
dotnet tool update --global dotnet-ef
```

------------------------------------------------------------------------

## 4. SQL Server Configuration

FindIt uses SQL Server and a database named `FindItDb`.

Before running the application:

1.  Install SQL Server Database Engine.
2.  Make sure the SQL Server service is running.
3.  Open `appsettings.json`.
4.  Check the `DefaultConnection` connection string.
5.  Update the server name if your SQL Server instance is different.

Example connection string for a local default SQL Server instance using
Windows Authentication:

``` json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=FindItDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
  }
}
```

In this example:

-   `Server=.` means the local default SQL Server instance.
-   `Database=FindItDb` is the database name.
-   `Trusted_Connection=True` uses Windows Authentication.
-   `TrustServerCertificate=True` trusts the server certificate for this
    local development connection.

If SQL Server uses a named instance, replace `Server=.` with the correct
instance name.

------------------------------------------------------------------------

## 5. Run the Project on a New Computer

Open a terminal in the directory containing `FindIt.csproj`.

### Step 1 --- Restore NuGet packages

``` bash
dotnet restore
```

### Step 2 --- Create or update the database

``` bash
dotnet ef database update
```

This applies the migrations included in the project and creates the
`FindItDb` database if it does not already exist.

Make sure SQL Server is running and the connection string is correct
before executing this command.

### Step 3 --- Build the project

``` bash
dotnet build
```

This checks the project and compiles the application.

### Step 4 --- Run the application

``` bash
dotnet run
```

The terminal will display the local address where the application is
running. Open that address in a browser.

### Alternative: Run through Visual Studio

1.  Open `FindIt.csproj` in Visual Studio.
2.  Wait for NuGet package restoration to finish.
3.  Confirm the SQL Server connection string.
4.  Apply the database migrations if needed.
5.  Press the Run button.

------------------------------------------------------------------------

## 6. Development Administrator Account

The project seeds an initial Admin account through `IdentitySeeder`.

The development credentials configured in the project are:

  Field      Value
  ---------- --------------------
  Email      `admin@findit.com`
  Password   `Admin@12345`

**Security warning:** These are development credentials. Change the
password before using the application in a shared or production
environment. Never publish real production credentials in a public
repository.

New accounts registered through the application are assigned the
**User** role automatically.

------------------------------------------------------------------------

## 7. What Does Not Need a Separate Installation?

-   **C#**: Supported through the .NET SDK and Visual Studio tooling.
-   **Entity Framework Core packages**: Restored automatically through
    NuGet with `dotnet restore`.
-   **Bootstrap and jQuery**: Check the project's `wwwroot/lib` folder.
    If the required files are already included, no separate installation
    is needed.
-   **FindItDb database**: Created by applying the project's migrations,
    as long as SQL Server is installed, running, and reachable.

------------------------------------------------------------------------

## 8. Troubleshooting

### `dotnet` is not recognized

The .NET SDK may not be installed, or its installation directory may not
be available in the system PATH. Install the .NET 10 SDK and reopen the
terminal.

### `dotnet ef` is not recognized

Install the EF Core CLI tool:

``` bash
dotnet tool install --global dotnet-ef
```

Then reopen the terminal and check:

``` bash
dotnet ef --version
```

### Cannot connect to SQL Server

Check the following:

-   SQL Server Database Engine is installed and running.
-   The server name in `appsettings.json` is correct.
-   The selected authentication method is supported by the SQL Server
    instance.
-   The Windows account running the application has permission to
    connect to SQL Server and create or update the database.

### Database does not exist

Run the migration command from the project directory:

``` bash
dotnet ef database update
```

### Build errors after downloading the project

Try restoring packages and building again:

``` bash
dotnet restore
dotnet build
```

------------------------------------------------------------------------

## 9. Setup Checklist

Use this checklist when preparing a new computer:

-   [ ] Install Visual Studio with the ASP.NET and web development
    workload, or install the .NET 10 SDK.
-   [ ] Install SQL Server Database Engine.
-   [ ] Install SSMS (recommended).
-   [ ] Confirm that the SQL Server service is running.
-   [ ] Check the connection string in `appsettings.json`.
-   [ ] Run `dotnet restore`.
-   [ ] Confirm that the EF Core CLI tool is available.
-   [ ] Run `dotnet ef database update`.
-   [ ] Run `dotnet build`.
-   [ ] Run `dotnet run`.
-   [ ] Open the application in a browser and test login.

------------------------------------------------------------------------

**FindIt --- Installation & Setup Guide**
