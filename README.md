![Logo](screenshots/logo.png)
# ScrumTaskDesign

A web-based project management and CRM application designed for digital design teams.

The project combines task management, role-based access control and centralized file storage in a single web application. The main concept is to keep files produced during a task directly associated with the corresponding task and its workflow.

**Project type:** Personal portfolio project

**Status:** Work in progress

## 📋 Overview

Digital design projects usually involve both project management and a large number of files created by designers.

In many workflows, these two parts are handled by separate tools: one application is used to manage tasks, while files are stored somewhere else. This can make it difficult to keep the work process and its results connected.

ScrumTaskDesign explores an alternative approach by combining task management and file management in one application.

The central idea is:

**A task should not only describe what needs to be done — it should also provide access to the files produced as a result of that work.**

## ✨ Features

**Task Management**
- Create and manage tasks
- Assign tasks to users
- Track task status
- Manage task-related information
- Organize tasks according to a Scrum-oriented workflow

**File Management**
- Upload files directly to tasks
- Associate files with individual tasks
- Store project files within the application
- Access files through their related tasks

**Authentication & Authorization**
- User registration and authentication
- ASP.NET Core Identity
- Role-based authorization
- Administrator and Manager roles
- Employee-specific authorization policies

## 🖥️ Screenshots


![Task management](screenshots/Task%20management.png)


![Task details and files](screenshots/Task%20details%20and%20files.png)


## 🛠️ Technology Stack

### Backend
- **C#**
- **ASP.NET Core 7**
- **Entity Framework Core 7**

### Frontend
- **Razor Views**
- **HTML5**
- **CSS**
- **JavaScript**

### Database
- **Microsoft SQL Server**

### Authentication & Authorization
- **ASP.NET Core Identity**
- **Role-based authorization**
- **Authorization policies**

### Architecture & Application Services
- **Repository pattern**
- **Service layer**
- **Dependency Injection**
- **Entity Framework Core migrations**

## 🏗️ Application Architecture

The application is organized into several logical layers and components.
```text
ScrumTaskDesign/
├── Areas/
│   └── Identity/          # ASP.NET Core Identity
├── Controllers/           # MVC controllers
├── Core/                  # Core application components
├── Models/                # Application models
├── Migrations/            # EF Core database migrations
├── Views/                 # Razor views
├── wwwroot/               # Static files and file storage
├── Program.cs             # Application configuration and DI
├── STD.csproj             # Project configuration
└── STD.sln                # Solution file
```

The application uses dependency injection to register repositories and services, including task and file repositories and the task service.

## 🔐 Authentication & Authorization

User authentication is implemented using ASP.NET Core Identity.

The application also uses role-based authorization with dedicated roles for different types of users.

Currently defined roles include:

- Administrator
- Manager

Additional authorization policies can be applied based on user claims, such as an employee number.

## 📁 File Management

File management is one of the main concepts of the application.

Files are associated with individual tasks rather than being treated as completely independent resources.

The application uses a physical file provider connected to the application's file library:

```text
wwwroot/
└── FileLibrary/
```

This allows a task to act as the central point of reference for both the work process and the files produced during that process.

## 🗄️ Database

The application uses Microsoft SQL Server as its database.

Entity Framework Core is used for:

- Database access
- Entity mapping
- Data persistence
- Database migrations

The project contains a dedicated Migrations directory for managing database schema changes.

## ⚙️ Dependency Injection

The application makes use of ASP.NET Core's built-in dependency injection system.

Examples include:

builder.Services.AddScoped<IBaseRepository<TaskEntity>, TaskRepository>();
builder.Services.AddScoped<IBaseRepository<FileEntity>, FileRepository>();
builder.Services.AddScoped<ITaskService, TaskService>();

This separates application logic from concrete implementations and makes the individual components easier to maintain and replace.

## 🚀 Getting Started
### Prerequisites

To run the project locally, you will need:

- .NET 7 SDK
- Microsoft SQL Server
- Visual Studio 2022 or another compatible IDE

### Clone the repository
```text
git clone https://github.com/AlexNoche/ScrumTaskDesign.git
```

**Navigate to the project directory:**
```text
cd ScrumTaskDesign
```

### Database Configuration

**Configure the SQL Server connection string in:**
```text
appsettings.json
```
**The application expects a connection string named:**
```text
ApplicationDbContextConnection
```
### Apply Database Migrations

After configuring the database connection, apply the Entity Framework Core migrations:
```text
dotnet ef database update
```
### Run the Application
```text
dotnet run
```
The application will be available at the local address provided by ASP.NET Core.

## 🎯 Design Concept

The application was created specifically with digital design workflows in mind.

A typical workflow could look like this:
```text
Project
   │
   ├── Task: Redesign Landing Page
   │       │
   │       ├── Assigned Designer
   │       ├── Status
   │       └── Files
   │             ├── landing-page-v1.psd
   │             ├── landing-page-v2.psd
   │             └── landing-page-final.psd
   │
   └── Task: Create Social Media Assets
           │
           ├── Assigned Designer
           └── Files
                 ├── instagram-post.psd
                 └── instagram-story.psd
```

This approach keeps the task, workflow and deliverables connected instead of treating them as separate pieces of information.

## 🔮 Future Development

Possible future improvements include:

- Migration to a newer supported .NET version
- Deployment to Microsoft Azure
- Cloud-based file storage
- More granular role and permission management
- Project and team dashboards
- Activity history and audit logs
- Notifications
- Improved responsive UI
- REST API for external integrations
- Additional project management features

## 📌 Project Status

This project is currently under development and serves as a personal portfolio project for exploring C#, ASP.NET Core, Entity Framework Core, SQL Server and web application architecture.

## 👨‍💻 Author

Aleksandr Nochevnikov

GitHub: @AlexNoche

nochevnikov.aa@gmail.com
