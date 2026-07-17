# TaTU-CS-CLMS

A Visual Basic Windows Forms application for laboratory and computer lab management.

## Requirements

- .NET SDK 8.0 or later
- Windows OS with Windows Forms support
- Visual Studio or Visual Studio Code with VB.NET support

## Build

From the project root:

```powershell
dotnet build
```

## Run

From the project root:

```powershell
dotnet run
```

Or open `TaTU-CS-CLMS.vbproj` in Visual Studio and run the project.

## Default Login Credentials

The seeded accounts are:

- Administrator
  - Username: `admin`
  - Password: `Password123`
- Lab Technician
  - Username: `tech`
  - Password: `Tech1234`
- Staff
  - Username: `staff`
  - Password: `Staff123`
- Director
  - Username: `director`
  - Password: `Director123`
- Lecturer
  - Username: `lecturer`
  - Password: `Lecture123`
- Student
  - Username: `student`
  - Password: `Student123`

## How to Login

1. Run the app using `dotnet run` or from Visual Studio.
2. When the login window opens, enter one of the usernames above and the corresponding password.
3. Click **Sign In**.

## UI Update

The login form includes the standard window controls: minimize, maximize, and close buttons.

## Notes

This project uses SDK(Software Development Kit.)-style implicit file inclusion, so individual `.vb` files do not need to be listed in the project file.

## Project Overview

`TaTU-CS-CLMS` is a Windows Forms application built in VB.NET for managing laboratory resources, user roles, reservations, maintenance, and reports. The app is organized into:

- `Program.vb`: application entry point.
- `Forms/LoginForm.vb` and `Forms/LoginForm.Designer.vb`: login UI and authentication flow.
- `Forms/MainForm.vb` and `Forms/MainForm.Designer.vb`: main dashboard, module navigation, module panels, and settings.
- `Controls/`: reusable UI controls including `DashboardCard.vb`, `ModernDataGrid.vb`, `IconFactory.vb`, and theme helpers.
- `Services/`: database access, seeded data, user authentication, settings persistence, and app configuration.
- `Models/`: data models such as `User`, `Computer`, `Laboratory`, `LabSession`, `Reservation`, and others.
- `Assets/`: optional image assets for module icons and the dashboard banner.

## Source Code Explanation

The source code is designed to keep UI, logic, and data access separate.

- `Program.vb`
  - The application entry point.
  - Loads the login form and starts the Windows Forms event loop.
- `Forms/LoginForm.vb`
  - Handles the login screen and user authentication.
  - Validates username/password and passes the logged-in user to `MainForm`.
- `Forms/MainForm.vb`
  - The main application controller.
  - Loads the dashboard, module panels, and routes user actions.
  - Contains the logic for switching views, creating module panels, and displaying data.
- `Forms/MainForm.Designer.vb`
  - Defines the layout and control properties for the main window.
  - Includes the sidebar, top bar, footer, and dashboard container.
- `Controls/DashboardCard.vb`
  - Defines a reusable card control used by the dashboard.
  - Displays a title, value, description, and icon.
- `Controls/ModernDataGrid.vb`
  - Provides consistent styling for table views.
  - Used by module panels to display rows of data.
- `Controls/IconFactory.vb`
  - Loads image assets from `Assets/` when available.
  - Falls back to generated placeholder icons.
- `Services/DatabaseHelper.vb`
  - Centralizes SQLite database access.
  - Executes queries, handles connections, and returns data.
- `Services/UserService.vb`
  - Manages login, password hashing, and profile updates.
- `Services/SettingsService.vb`
  - Saves and loads theme preferences.
  - Persists settings to a JSON file.

This structure keeps the project organized so the user interface, business logic, and data access are easy to understand and maintain.

## How to Present the Project

Our project is the Computer Laboratory Management System (CLMS) developed for the Department of Computer Science, Tamale Technical University.

The purpose of this system is to improve the management of the computer laboratory by replacing manual processes with a digital solution. It allows administrators, technicians, lecturers, staff, directors, and students to perform different tasks based on their responsibilities.

Today, we will explain the major sections of the application and demonstrate how they work.

1. User Roles and Login Flow

(Open the Login Form)

The first part of our application is the Login System.

The login system is responsible for:

Authenticating users
Verifying usernames and passwords
Identifying the user's role
Granting only the permissions assigned to that role

The system contains six predefined user roles:

Administrator
Technician
Staff
Director
Lecturer
Student

Each role has different responsibilities.

Administrator

First, we log in as the Administrator.

The Administrator has full control over the system.

This user can:

Manage students
Manage lecturers
Register computers
View reports
Configure settings
Manage reservations
Monitor laboratory sessions
Perform maintenance records
Manage inventory
Send notifications

This demonstrates Role-Based Access Control (RBAC).

Student

Next, we log in as a Student.

Notice that most management modules disappear.

The student can only access features relevant to students, such as:

Viewing available laboratories
Viewing reservations
Checking session information

Students cannot:

Delete records
Edit system settings
Access reports
Manage users

This improves security because users only see what they are authorized to use.

Why this matters

This login structure is important because it

protects sensitive information,
prevents unauthorized access,
simplifies the interface for different users,
improves overall security.
2. Dashboard Features

After login, the user is taken to the Dashboard.

The dashboard provides a quick overview of the laboratory.

At the top are the summary cards.

These cards display important statistics such as:

Total Students
Total Computers
Available Computers
Active Lab Sessions

Instead of searching through different modules, the administrator immediately knows the current status of the laboratory.

Lab Information Cards

Below the summary cards are the Laboratory Information Cards.

These display information about each laboratory, including:

laboratory name,
capacity,
availability,
current usage.

This helps administrators monitor laboratory resources.

Upcoming Session Panel

The dashboard also contains an Upcoming Sessions Panel.

This displays scheduled laboratory sessions.

Users can quickly know:

which laboratory will be used,
the lecturer,
the scheduled time.

This helps reduce scheduling conflicts.

Banner and Icons

The dashboard also includes:

banners,
icons,
color coding.

These improve the user interface by making information easier to identify quickly.

Instead of reading long text, users can recognize information visually.

Why the Dashboard matters

The dashboard serves as the application's control center.

It gives users immediate access to the most important information without opening multiple windows.

3. Module Navigation

The application is divided into several modules.

Each module performs a specific function.

This modular design makes the system organized and easy to maintain.

Students Module

This module manages student records.

Functions include:

Add Student
Edit Student
Delete Student
Search Student

Student information is stored inside the SQLite database.

Whenever a record is added, the table refreshes automatically.

Computers Module

This manages all computers in the laboratory.

It stores information such as:

Computer ID
Status
Laboratory Assignment
Availability

Administrators can monitor every computer from one place.

Maintenance Module

The Maintenance module records faulty computers.

It stores:

reported issue,
technician,
repair status,
maintenance history.

This helps track repairs.

Inventory Module

This module manages laboratory equipment.

Examples include:

keyboards,
monitors,
projectors,
networking devices.

It helps prevent equipment loss.

Reservations Module

Students or lecturers can reserve laboratory time.

The system checks availability before accepting reservations.

This prevents double booking.

Sessions Module

This module records active laboratory sessions.

It shows:

who is using the lab,
which laboratory,
start time,
end time.

This helps monitor laboratory usage.

Laboratories Module

This manages the available laboratories.

Information includes:

laboratory name,
capacity,
location,
available computers.
Lecturers Module

Stores lecturer information including:

lecturer ID,
department,
assigned laboratory sessions.
Reports Module

The Reports module generates useful reports.

Examples include:

student reports,
maintenance reports,
computer usage reports,
laboratory statistics.

These reports support management decision-making.

Notifications Module

This module allows the system to display important messages.

Examples:

maintenance reminders,
reservation updates,
announcements.
Settings Module

The Settings module allows users to manage:

profile information,
password,
personal preferences.
SQLite Database

All modules retrieve information from the SQLite database.

Whenever a user:

adds,
edits,
deletes

a record,

the database updates immediately and the interface refreshes automatically.

This demonstrates real-time synchronization between the user interface and the database.

Demonstration

During the demonstration:

Open the Students Module.

Click Add Student.

Enter a new student.

Click Save.

Immediately after saving, the new student appears in the table.

Repeat this process with another module to demonstrate consistency.

Why the modular structure matters

A modular system:

is easier to maintain,
reduces code duplication,
improves readability,
allows future expansion without affecting existing modules.
4. Settings and Theming

Finally, we demonstrate the Settings Module.

This allows users to:

update profile information,
change passwords,
personalize the application.
Theme Selector

The application includes a Theme Manager.

Users can switch between different themes.

Changing the theme updates:

colors,
buttons,
menus,
dashboard,
forms.

This improves user experience and accessibility.

Saving Preferences

Once the user selects a theme, the preference is saved.

The next time the application starts, the selected theme loads automatically.

This means users do not have to configure it every time.

Why this matters

Settings improve usability by allowing personalization while securely storing user preferences.

Conclusion

In conclusion, our Computer Laboratory Management System provides a complete solution for managing laboratory resources.

Its main strengths include:

Secure role-based login
Interactive dashboard
Organized modular design
SQLite database integration
Automatic data refresh
Theme customization
User-friendly interface

These features improve efficiency, reduce manual work, enhance security, and make laboratory management more organized and reliable.

5. Source code structure:
   - `Program.vb` starts the application and opens the login form.
   - `LoginForm.vb` handles user authentication and sends the logged-in user to `MainForm.vb`.
   - `MainForm.vb` is the main controller: it loads the dashboard, switches modules, and coordinates user actions.
   - `Services/DatabaseHelper.vb` manages SQLite database access and query execution.
   - `Controls/IconFactory.vb` provides icon support for dashboard and module headers.
   - Keep the explanation high level: focus on how forms, services, controls, and models work together.

## Why Visual Studio Code

Visual Studio Code was recommended for this project because it is lightweight, fast, and easy to use for both editing and presenting code. It supports:

- direct `dotnet build` and `dotnet run` workflows from the terminal;
- syntax highlighting, code navigation, and extensions for VB.NET;
- a cleaner presentation experience with fewer distractions than a full IDE.

The full Visual Studio IDE is still supported and can be used if you want the drag-and-drop WinForms designer or advanced debugging tools. For presentation and quick edits, `Visual Studio Code` is often a better fit because it keeps the focus on the source code and the app behavior.
"# TaTU-CS-CLMS" 
