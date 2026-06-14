# BookStoreApi

The Bookstore Management System API is a comprehensive RESTful web service built on the ASP.NET Core 7.0 framework using .NET, designed to digitize and automate the operations of a modern online bookstore. The system addresses the growing demand for scalable, secure, and maintainable backend services in the e-commerce domain, specifically targeting book retail businesses requiring robust API infrastructure.

The application implements a layered architecture comprising Controllers, Service Interfaces, Concrete Services, Entity Models, Data Transfer Objects (DTOs), and a centralized database context. It supports dual database providers — Microsoft SQL Server for production environments and SQLite for development and testing — configured dynamically via appsettings.json without requiring code modifications.

Key functional modules include: Authentication and Authorization (JWT Bearer tokens with refresh token rotation and BCrypt password hashing), Books Management (full CRUD with search and category filtering), Category Management, Shopping Cart (persistent per-user cart with quantity management), Order Processing (placement, status tracking, cancellation), and a Reviews System with admin moderation capability. Role-based access control differentiates between Customer and Admin privileges across all endpoints.

The system is documented using Swagger/OpenAPI 3.0 via Swashbuckle and includes a global exception handling middleware for consistent error responses. Technologies employed include ASP.NET Core 7.0, Entity Framework Core 7.0, JWT (Microsoft.IdentityModel.Tokens), BCrypt.Net-Next, Swashbuckle.AspNetCore 6.5, Newtonsoft.Json, and Azure.Identity. The development methodology followed is Agile with iterative delivery.

The resulting system provides a production-ready API foundation that can be consumed by web front-end clients, mobile applications, or third-party systems, demonstrating comprehensive understanding of modern RESTful API design, security best practices, and database-driven application development.

Keywords: RESTful API, ASP.NET Core, Entity Framework Core, JWT Authentication, BCrypt, Swagger/OpenAPI, Role-Based Access Control, Bookstore Management, SQL Server, SQLite, Clean Architecture
