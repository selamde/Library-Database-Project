# 📚 Library Database Project

A database-driven Book Management API built with **C# and ASP.NET Core**. This project was developed to practice RESTful API development, database design, Entity Framework Core, and relationships between database entities.

## 🚀 Overview

The project focuses on building a backend API for managing library/bookstore data while applying fundamental database and backend development concepts.

## 🛠️ Tech Stack

- **Language:** C#
- **Framework:** ASP.NET Core Web API
- **ORM:** Entity Framework Core
- **Database:** Configured database provider
- **API Architecture:** RESTful API

## ✨ Key Concepts & Features

- RESTful API development
- CRUD operations (Create, Read, Update, Delete)
- Entity Framework Core integration
- Database migrations
- Primary Keys (PK) and Foreign Keys (FK)
- One-to-Many and Many-to-One relationships
- Data validation using Data Annotations
- DTOs (Data Transfer Objects)
- Asynchronous programming
- Database seeding

## 🗄️ Database Design

The project explores relational database design and entity relationships.

The main entities include:

- **Authors:** Stores author information.
- **Books:** Stores book information and references its author and category.
- **Categories:** Organizes books into different categories.

### Entity Relationships

| Relationship     | Type              |
| ---------------- | ----------------- |
| Author → Books   | One-to-Many (1:N) |
| Category → Books | One-to-Many (1:N) |

Foreign keys are used to establish relationships between entities and maintain referential integrity.

## 📂 Project Structure

```text
Library-Database-Project/
│
├── BookStore.Api/
│   ├── Data/
│   ├── Dtos/
│   ├── Endpoints/
│   ├── Models/
│   ├── Migrations/
│   ├── Program.cs
│   └── appsettings.json
│
├── BookStore.slnx
└── .gitignore
```

## ⚙️ Getting Started

### Prerequisites

- .NET SDK
- Visual Studio or Visual Studio Code
- A configured database provider

### 1. Clone the repository

```bash
git clone https://github.com/selamde/Library-Database-Project.git
```

### 2. Navigate to the project

```bash
cd Library-Database-Project
```

### 3. Restore dependencies

```bash
dotnet restore
```

### 4. Configure the database

Update the database connection string in `appsettings.json` according to your database configuration.

### 5. Apply database migrations

```bash
dotnet ef database update
```

### 6. Run the application

```bash
dotnet run --project BookStore.Api
```

## 🎯 Learning Objectives

This project helped me strengthen my understanding of:

- Designing relational databases.
- Understanding primary and foreign keys.
- Implementing entity relationships.
- Building REST APIs with ASP.NET Core.
- Working with Entity Framework Core.
- Managing database schema changes through migrations.
- Writing maintainable and structured backend code.

## 🔮 Future Improvements

- Implement authentication and authorization.
- Add advanced book search and filtering.
- Implement pagination.
- Add automated unit and integration tests.
- Build a frontend to interact with the API.

## 👨‍💻 Author

**Selam**

- GitHub: [@selamde](https://github.com/selamde)

---

⭐ If you find this project useful, feel free to explore the repository!
