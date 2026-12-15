# What Should You Study? --- FindIt Project Study Guide

This guide is designed to help the two team members prepare for the
**FindIt --- Lost & Found Management System** project discussion and
evaluation.

It is divided into two tracks:

-   **Frontend Track:** Study the user interface, Razor Views, CSS, and
    JavaScript files.
-   **Backend Track:** Study the C# models, controllers, authentication,
    authorization, and database files.

Each section explains what the file does and what you should understand
before the project discussion.

> The file names below follow the project structure used during
> development. If a file has a slightly different name in your solution,
> use the corresponding file in Solution Explorer.

------------------------------------------------------------------------

# Part 1 --- Frontend Track

## 1. `Views/Shared/_Layout.cshtml`

**What does this file do?**

This is the shared layout used by the website pages. It contains common
interface elements so they do not need to be repeated in every View.

**Study these topics:** - What a Razor View is and how Razor syntax
works. - The purpose of `asp-controller` and `asp-action`. - How
navigation links connect to Controller Actions. - How the navigation bar
changes based on authentication and user role: - Admin sees Dashboard,
Manage Items, and Add Item. - User sees Home and Browse Items. - Guests
see Login and Register. - The Logout form and why it uses POST. - How
Bootstrap, `site.css`, and JavaScript files are included. - The purpose
of `RenderBody()`.

**Possible questions:** 1. Why do we use `_Layout.cshtml`? 2. What is
the difference between `asp-controller` and `asp-action`? 3. How does
the navigation bar display different links for different roles? 4. What
is the purpose of `RenderBody()`?

## 2. `Views/Home/Index.cshtml`

**What does this file do?**

This is the public landing page shown to visitors before they sign in.

**Main sections:** - A headline introducing FindIt. - A short
description of the system. - Login and Create Account buttons. - Three
feature cards introducing item search, item management, and reconnecting
belongings with their owners.

**Study these topics:** - HTML structure inside a Razor View. - Using
`asp-controller` and `asp-action` in links and buttons. - The difference
between a View and a Controller. - How CSS styles the page elements.

## 3. `Views/Account/Login.cshtml`

**What does this file do?**

It provides the login form.

**Study these topics:** - Email and Password fields. - `asp-for` and how
it binds an input to a ViewModel property. - `asp-validation-for` for
displaying validation messages. - `asp-validation-summary` for
displaying model-level errors. - How the form sends data to the Login
POST Action.

**Possible questions:** 1. What is the difference between GET and POST?
2. What does `asp-for` do? 3. Why is the password field not displayed as
normal text?

## 4. `Views/Account/Register.cshtml`

**What does this file do?**

It provides the new-account registration form.

**Study these topics:** - Full Name, Email, Password, and Confirm
Password fields. - Binding inputs to `RegisterViewModel`. - Validation
messages. - How the form submits registration data to
`AccountController`.

## 5. `Views/Admin/Index.cshtml`

**What does this file do?**

It is the Admin Dashboard interface.

**Information displayed:** - Total Items. - Lost Items. - Found Items. -
Links to item-management pages.

**Study these topics:** - Displaying values sent by the Controller
through `ViewBag`. - Dashboard card layout. - Links that navigate to
item-management actions.

## 6. `Views/User/Index.cshtml`

**What does this file do?**

It is the regular User Dashboard. It displays item statistics and
provides access to the item list.

**Study these topics:** - Displaying `ViewBag` values. - The difference
between the Admin and User dashboards. - Why regular users do not see
item-management buttons.

## 7. Files inside `Views/Items/`

### `Views/Items/Index.cshtml`

**What does this file do?**

It displays the list of registered lost and found items.

**Study these topics:** - Using `foreach` to display records. -
Displaying Title, Category, Location, Date, and Type. - The Details
link. - Showing Create, Edit, and Delete controls only to Admin users in
the interface. - The search input and type filter. - The `data-type`
attribute and element IDs used by JavaScript. - Loading `items.js`
through the Scripts section.

### `Views/Items/Create.cshtml`

**What does this file do?**

It provides the form for adding a new item.

**Study these topics:** - Title, Description, Category, Location, Date,
and Type fields. - `asp-for` and `asp-validation-for`. - Submitting the
form to the Create POST Action. - Displaying validation errors.

### `Views/Items/Edit.cshtml`

**What does this file do?**

It provides the form for editing an existing item.

**Study these topics:** - Displaying the current item values in the
form. - The hidden input containing the item ID. - Sending the ID with
the edit request. - The difference between Create and Edit.

### `Views/Items/Details.cshtml`

**What does this file do?**

It displays the details of one selected item.

**Study these topics:** - Receiving a Model from the Controller. -
Displaying the item's properties. - The difference between displaying a
list and displaying one record.

### `Views/Items/Delete.cshtml`

**What does this file do?**

It displays the selected item before the deletion is confirmed.

**Study these topics:** - Displaying the item that will be deleted. -
Submitting a POST request to confirm deletion. - The difference between
opening the confirmation page and actually deleting the record.

## 8. `wwwroot/css/site.css`

**What does this file do?**

It contains the website's visual styling.

**Study these topics:** - CSS selectors. - Classes and IDs. - Colors,
fonts, margins, and padding. - Flexbox and how it arranges elements. -
Styling the navigation bar, tables, forms, buttons, and cards. - Styling
the landing page and dashboards. - Hover and transition effects.

Be ready to explain how the landing page, dashboard cards, and shared
website layout were styled.

## 9. `wwwroot/js/items.js`

**What does this file do?**

It adds client-side interaction to the item list.

**Implemented features:** - Text search while the user types. -
Filtering by item type: Lost, Found, or All. - Displaying a message when
no records match the search and filter.

**Study the code in this order:** 1. `DOMContentLoaded`: waits until the
page has loaded before accessing its elements. 2. `getElementById`:
finds the search input, filter, table, and no-results message. 3.
`querySelectorAll`: gets the table rows. 4.
`addEventListener("input", ...)`: runs the search while typing. 5.
`addEventListener("change", ...)`: runs the filter when the selected
option changes. 6. `textContent`, `toLowerCase`, and `includes`: compare
the search text with row content. 7. `dataset.type`: reads the item type
from the `data-type` attribute. 8. `style.display`: shows or hides a
table row. 9. `hidden`: shows or hides the no-results message.

**Possible questions:** 1. What is the difference between the `input`
and `change` events? 2. Why do we use `DOMContentLoaded`? 3. How do
search and filtering work together? 4. What is the purpose of `dataset`?

------------------------------------------------------------------------

# Part 2 --- Backend Track

## 1. `Program.cs`

**What does this file do?**

It is the application's entry point. It configures services, middleware,
and routes before the application starts.

**Study these topics:** - `WebApplication.CreateBuilder(args)`. -
Registering services through `builder.Services`. - Configuring the
database through `AddDbContext`. - Configuring Identity through
`AddDefaultIdentity`. - Enabling Roles. - Registering MVC and Razor
Pages. - `UseAuthentication()` and `UseAuthorization()`. - Middleware
execution order. - `MapControllerRoute()` and `MapRazorPages()`. -
Running `IdentitySeeder` to create roles and the Admin account.

**Possible questions:** 1. What is the responsibility of `Program.cs`?
2. What is the difference between Authentication and Authorization? 3.
Why is `UseAuthentication()` placed before `UseAuthorization()`? 4. What
is Dependency Injection?

## 2. `Models/ApplicationUser.cs`

**What does this file do?**

It extends the default Identity user model to store additional
application-specific information.

**What it contains:** - Inherits from `IdentityUser`. - Adds the
`FullName` property.

**Study these topics:** - Inheritance in C#. - The properties already
provided by `IdentityUser`. - Why we created a custom user class instead
of using `IdentityUser` directly.

## 3. `Models/LostFoundItem.cs`

**What does this file do?**

It represents a lost or found item. It defines the data stored for each
item in the database.

**Properties:** - `Id` - `Title` - `Description` - `Category` -
`Location` - `Date` - `Type`

**Study these topics:** - The meaning of a Model in MVC. - Data
Annotations such as `[Required]` and `[StringLength]`. - How validation
helps check submitted data. - The relationship between C# model
properties and database columns.

## 4. `ViewModels/RegisterViewModel.cs`

**What does this file do?**

It groups the information required by the registration form and
validates it before an account is created.

**Properties:** - FullName. - Email. - Password. - ConfirmPassword.

**Study these topics:** - The difference between a Model and a
ViewModel. - Data Annotations. - `[Compare]` for checking that Password
and ConfirmPassword match. - Why the registration form does not need to
submit every property from `ApplicationUser`.

## 5. `Data/ApplicationDbContext.cs`

**What does this file do?**

It connects the application to the database through Entity Framework
Core.

**Study these topics:** - Inheriting from
`IdentityDbContext<ApplicationUser>`. - The meaning of `DbContext`. -
The meaning of `DbSet<LostFoundItem>`. - The role of
`DbContextOptions`. - How EF Core translates C# data operations into
database operations.

## 6. `Data/IdentitySeeder.cs`

**What does this file do?**

It creates the required roles and the initial Admin account when the
application starts, if they do not already exist.

**Study these topics:** - What database seeding means. -
`RoleManager`. - `UserManager`. - Creating the Admin and User roles. -
Creating the initial Admin account. - Why the code checks whether a role
or user already exists before creating it.

**Development Admin credentials configured in the project:** - Email:
`admin@findit.com` - Password: `Admin@12345`

These are development credentials. Change them before using the
application in a shared or production environment.

## 7. `Controllers/AccountController.cs`

**What does this file do?**

It handles registration, login, and logout.

**Study each Action:**

### Register GET

Displays the registration page.

### Register POST

1.  Receives the `RegisterViewModel`.
2.  Checks `ModelState`.
3.  Creates an `ApplicationUser`.
4.  Uses `UserManager.CreateAsync`.
5.  Adds the new account to the User role.
6.  Signs the user in after successful registration.

### Login GET

Displays the login page.

### Login POST

1.  Finds the user by email.
2.  Checks the password.
3.  Signs the user in through `SignInManager`.

### Logout POST

Ends the signed-in session through `SignInManager`.

**Possible questions:** 1. What is the role of `UserManager`? 2. What is
the role of `SignInManager`? 3. What is the difference between
`CreateAsync` and `SignInAsync`? 4. Why is every new account assigned
the User role? 5. Why should passwords not be stored as plain text?

## 8. `Controllers/HomeController.cs`

**What does this file do?**

It decides which page to open when a user visits the home route, based
on the user's role.

**Routing logic:** - Admin is redirected to the Admin Dashboard. - User
is redirected to the User Dashboard. - A guest sees the public landing
page.

**Study these topics:** - `IActionResult`. - `RedirectToAction`. -
`User.IsInRole()`. - The difference between `RedirectToAction` and
`View`.

## 9. `Controllers/AdminController.cs`

**What does this file do?**

It displays the Admin Dashboard and calculates item statistics.

**Study these topics:** - `[Authorize(Roles = "Admin")]`. - Injecting
`ApplicationDbContext` through the constructor. - `CountAsync`. -
`ViewBag`. - Counting all items, lost items, and found items.

**Important question:**

Why is `[Authorize(Roles = "Admin")]` applied to the Controller?

Because it prevents users who are not Admins from accessing its Actions,
even if they try to open the URL directly.

## 10. `Controllers/UserController.cs`

**What does this file do?**

It displays the regular User Dashboard.

**Study these topics:** - `[Authorize(Roles = "User")]`. - Reading item
statistics from the database. - Passing statistics to the View through
`ViewBag`.

## 11. `Controllers/ItemsController.cs`

**What does this file do?**

It handles displaying and managing item records.

**Study each Action:**

  Action                   Responsibility
  ------------------------ -----------------------------------------
  `Index`                  Displays all items
  `Create` GET             Displays the create form
  `Create` POST            Validates and saves a new item
  `Details`                Displays one item's details
  `Edit` GET               Displays the item in the edit form
  `Edit` POST              Saves the changes
  `Delete` GET             Displays the deletion confirmation page
  `DeleteConfirmed` POST   Deletes the item from the database

**Important concepts:** - `[Authorize]`. -
`[Authorize(Roles = "Admin")]`. - `[HttpGet]` and `[HttpPost]`. -
`[ValidateAntiForgeryToken]`. - `ModelState.IsValid`. - `ToListAsync`. -
`FindAsync`. - `FirstOrDefaultAsync`. - `SaveChangesAsync`. - `Add`,
`Update`, and `Remove`. - `NotFound()` and `RedirectToAction()`.

**Very important:**

Hiding Create, Edit, and Delete buttons in a View is not enough to
protect the application. The actual protection is enforced on the server
through authorization attributes in the Controller.

## 12. `Migrations/`

**What does this folder do?**

It stores Entity Framework Core migrations, which record changes to the
database schema.

**Study these topics:** - What a Migration is. - Why `Add-Migration` is
used. - What `Update-Database` does. - The relationship between a Model,
a Migration, and the Database. - Why migrations are useful when the
model changes.

Common Package Manager Console commands:

``` powershell
Add-Migration MigrationName
Update-Database
```

Equivalent .NET CLI commands:

``` bash
dotnet ef migrations add MigrationName
dotnet ef database update
```

## 13. `appsettings.json`

**What does this file do?**

It stores application configuration, including the database connection
string.

**Study these topics:** - What a Connection String is. - `Server`. -
`Database`. - Windows Authentication. - Why real passwords and secrets
should not be committed to a public repository.

------------------------------------------------------------------------

# Important Application Workflows

## 1. New User Registration

``` text
Register.cshtml
      |
      v
AccountController - Register POST
      |
      v
RegisterViewModel Validation
      |
      v
UserManager.CreateAsync()
      |
      v
UserManager.AddToRoleAsync("User")
      |
      v
SignInManager.SignInAsync()
      |
      v
User Dashboard
```

## 2. User Login

``` text
Login.cshtml
      |
      v
AccountController - Login POST
      |
      v
Find User by Email
      |
      v
Check Password
      |
      v
SignInManager.SignInAsync()
      |
      v
HomeController
      |
      +---- Admin ----> Admin Dashboard
      |
      +---- User -----> User Dashboard
```

## 3. Adding an Item

``` text
Create.cshtml
      |
      v
ItemsController - Create POST
      |
      v
ModelState.IsValid
      |
      v
ApplicationDbContext
      |
      v
SaveChangesAsync()
      |
      v
SQL Server
```

## 4. Displaying Items

``` text
ItemsController - Index
      |
      v
ApplicationDbContext
      |
      v
LostFoundItems.ToListAsync()
      |
      v
Views/Items/Index.cshtml
      |
      v
items.js (Search & Filter)
```

------------------------------------------------------------------------

# Suggested Study Plan

## Frontend Team Member

1.  Start with `_Layout.cshtml` and understand the shared website
    structure.
2.  Study `Home/Index.cshtml`.
3.  Study the Login and Register Views.
4.  Study the Admin and User dashboards.
5.  Study all files inside `Views/Items/`.
6.  Study `site.css` and understand the styling.
7.  Study `items.js` line by line.

## Backend Team Member

1.  Start with `Program.cs` and understand application startup.
2.  Study the Models and ViewModels.
3.  Study `ApplicationDbContext`.
4.  Study `IdentitySeeder`.
5.  Study `AccountController`.
6.  Study `HomeController`.
7.  Study the Admin and User Controllers.
8.  Study `ItemsController` carefully.
9.  Review Migrations and the database connection string.

------------------------------------------------------------------------

# Questions Both Team Members Should Be Able to Answer

1.  What problem does FindIt address?
2.  What is ASP.NET Core MVC?
3.  What is the difference between Model, View, and Controller?
4.  What is the difference between Authentication and Authorization?
5.  What is the difference between Admin and User?
6.  How does the application prevent a regular User from creating,
    editing, or deleting an item?
7.  How is data saved in SQL Server?
8.  What is the role of Entity Framework Core?
9.  What does JavaScript do on the item list page?
10. What happens from the moment a user logs in until the correct
    dashboard is displayed?

## How to Prepare for the Project Discussion

For every file:

1.  Understand its responsibility.
2.  Read the complete code.
3.  Explain each important method or section in your own words.
4.  Try a small change in the development environment and understand its
    effect.
5.  Practice explaining the related workflow without reading directly
    from the code.

**Most important:** Do not memorize method names only. Understand why
each method is used, what data it receives, and what result it produces.

------------------------------------------------------------------------

**FindIt --- Frontend & Backend Study Guide**
