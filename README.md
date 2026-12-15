# FindIt --- Lost & Found Management System

A web-based Lost & Found Management System built with **ASP.NET Core
MVC**, **Entity Framework Core**, **SQL Server**, and **ASP.NET Core
Identity**.

FindIt provides a centralized place to browse lost and found item
records. It separates administrative responsibilities from regular user
access through role-based authentication and authorization.

------------------------------------------------------------------------

## Overview

Losing a personal belonging can be frustrating, and information about
lost or found items can be difficult to keep organized. FindIt addresses
this by providing a structured system where item records can be stored,
browsed, searched, and filtered.

The application has two roles:

-   **Admin** --- manages item records and has access to the
    administrative dashboard.
-   **User** --- can browse item records and view their details.

Newly registered accounts are assigned the **User** role. An
administrator account is seeded when the application starts.

## Key Features

### Authentication and Authorization

-   User registration, login, and logout.
-   Password and account management handled through ASP.NET Core
    Identity.
-   Role-based access control for Admin and User.
-   New registrations are automatically assigned the User role.
-   Administrative pages and item-management actions are protected on
    the server.

### Item Browsing

-   View the list of recorded lost and found items.
-   Open an item to see its details.
-   Search item records by text.
-   Filter records by type: **Lost** or **Found**.

### Item Administration

Administrators can: - Create item records. - View item details. - Edit
existing records. - Delete records.

Regular users have read-only access to item records.

### Role-Specific Dashboards

-   Admin dashboard with total, lost, and found item counts.
-   User dashboard with item statistics and access to the item list.
-   Users are redirected to the dashboard appropriate to their role
    after opening the home page.

## Technology Stack

  Technology                 Purpose
  -------------------------- ------------------------------------------------
  ASP.NET Core MVC           Web application structure and request handling
  C#                         Application programming language
  Entity Framework Core      Data access and database operations
  SQL Server                 Relational database
  ASP.NET Core Identity      Authentication and account management
  Role-based Authorization   Restricting features by user role
  HTML, CSS, Bootstrap       User interface and styling
  JavaScript                 Client-side item search and type filtering

## User Roles and Permissions

  Feature                      Admin   User
  --------------------------- ------- ------
  Register / Login / Logout     Yes    Yes
  View item list                Yes    Yes
  View item details             Yes    Yes
  Search and filter items       Yes    Yes
  Create item records           Yes     No
  Edit item records             Yes     No
  Delete item records           Yes     No
  Access Admin dashboard        Yes     No
  Access User dashboard         No     Yes

Authorization is enforced by the application on the server side, not
only by hiding interface elements.

## Item Information

Each item record contains:

-   **Title** --- item name.
-   **Description** --- additional information about the item.
-   **Category** --- item category.
-   **Location** --- where the item was lost or found.
-   **Date** --- date associated with the item.
-   **Type** --- whether the record is classified as Lost or Found.

## Getting Started

### Prerequisites

Install the following before running the project:

-   Visual Studio with the ASP.NET and web development workload, or the
    .NET SDK.
-   .NET SDK compatible with the project's target framework.
-   SQL Server.
-   SQL Server Management Studio (SSMS), recommended for database
    inspection.

> Check `FindIt.csproj` for the exact target framework configured in the
> project.

### 1. Clone the repository

``` bash
git clone <repository-url>
cd FindIt
```

Replace `<repository-url>` with the URL of your Git repository.

### 2. Configure the database connection

Open `appsettings.json` and update `ConnectionStrings:DefaultConnection`
to match your SQL Server instance.

Example for a local SQL Server instance using Windows Authentication:

``` json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=FindItDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
  }
}
```

If your SQL Server instance uses a different server name or
authentication method, update the connection string accordingly. Do not
commit real database passwords or other secrets to source control.

### 3. Restore dependencies

``` bash
dotnet restore
```

### 4. Apply database migrations

From the project directory, run:

``` bash
dotnet ef database update
```

If the `dotnet ef` command is unavailable, install the EF Core
command-line tool:

``` bash
dotnet tool install --global dotnet-ef
```

The project includes Entity Framework Core migrations for creating and
updating the database schema.

### 5. Run the application

``` bash
dotnet run
```

Or open `FindIt.sln` / `FindIt.csproj` in Visual Studio and run the
project using the configured launch profile.

## Administrator Account

The application seeds an initial administrator account through its
identity seeding logic.

The development seed credentials configured in the project are:

  Field      Value
  ---------- --------------------
  Email      `admin@findit.com`
  Password   `Admin@12345`

**Important:** These are development credentials. Change the password
before using the application in any shared or production environment. Do
not publish production credentials in a public repository.

## Typical Usage

### Administrator

1.  Sign in using the administrator account.
2.  Open the Admin dashboard.
3.  Create, edit, view, or delete item records.
4.  Use the item list to search and filter records.

### Regular User

1.  Create an account or sign in.
2.  Open the User dashboard.
3.  Browse the available item records.
4.  Search or filter the list.
5.  Open an item to view its details.

## Project Structure

The project follows the ASP.NET Core MVC structure. The main folders
include:

``` text
FindIt/
├── Controllers/       # MVC controllers and application actions
├── Data/              # EF Core DbContext and identity seeding
├── Models/            # Application and item data models
├── ViewModels/        # Models used by views and forms
├── Views/             # Razor views
│   ├── Account/
│   ├── Admin/
│   ├── Home/
│   ├── Items/
│   ├── Shared/
│   └── User/
├── wwwroot/
│   ├── css/           # Application styles
│   └── js/            # Client-side scripts
├── Migrations/        # EF Core database migrations
├── appsettings.json   # Application configuration
└── Program.cs         # Application startup and service configuration
```

## Security Notes

-   Access to administrative actions is restricted using ASP.NET Core
    authorization.
-   The application uses ASP.NET Core Identity for account and password
    handling.
-   Database connection settings should be configured for each
    environment.
-   Replace the sample administrator password before deployment.
-   Use HTTPS and secure secret storage when deploying outside a local
    development environment.

## Scope

FindIt is a Lost & Found record management application. In the current
project scope, regular users can browse and view records, while
administrators are responsible for creating, updating, and deleting
them. User-submitted lost/found reports are not part of this version.

## Future Improvements

Possible extensions for a future version include: - Image attachments
for item records. - More advanced search options. - Pagination for large
item lists. - Item status tracking. - Deployment to a production hosting
environment.

These are potential enhancements and are not presented as existing
features.

------------------------------------------------------------------------

**FindIt --- A simple, organized way to manage lost and found item
records.**
