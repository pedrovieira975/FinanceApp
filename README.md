# FinanceApp

This project is a small financial management platform developed as a **technical mini-project** with the main goal of demonstrating **clean architecture, good coding practices, and backend design**, rather than feature quantity.

It was planned and developed under a **short time constraint (5 days)**.

---

## Project Goal

The objective of this project is to showcase:
- Clean and layered architecture
- Proper separation of concerns
- Backend-focused development
- Readable, maintainable, and scalable code

This project is intended to serve as a **practical demonstration** for junior backend positions, especially in business-oriented environments.

---

## Architecture Overview

The solution follows a **simplified Clean Architecture** approach:

- **Domain**
  - Core business entities
  - Business rules and domain logic
- **Application**
  - Services containing business logic
  - Interfaces (contracts) for repositories
- **Infrastructure**
  - Data access layer
  - EF Core DbContext and repository implementations
- **API**
  - REST controllers
  - DTOs for data transfer
  - Application configuration

This structure helps keep the business logic independent from frameworks and infrastructure concerns.

---

## Technologies Used

- **Backend:** ASP.NET Core Web API, C#
- **ORM:** Entity Framework Core
- **Database:** MySQL Server
- **Frontend (planned):** React.js
- **Other tools & concepts:**
  - async/await
  - DTOs
  - Dependency Injection
  - LINQ
  - Git & GitHub

---

## Implemented Features

### Companies
- Retrieve all companies
- Retrieve company by NIF
- Add a new company

### Financial Movements
- Retrieve all financial movements
- Retrieve financial movements by company NIF
- Add a new financial movement

All endpoints are implemented using **asynchronous operations**.

---

## Data Flow

1. HTTP request reaches the API Controller  
2. Controller delegates logic to the Application Service  
3. Service calls the Repository interface  
4. Repository interacts with the database via DbContext  
5. Data is returned back through the layers to the client  

This flow ensures clear responsibility boundaries between layers.

---

## Testing & Frontend Status

Due to the limited time scope of this mini-project, the main focus was placed on
**backend architecture and code quality**.

- Automated tests: planned but not yet implemented
- Frontend (React dashboard): planned
- Additional features (filters, reports): planned

The current version provides a solid backend foundation that can be easily extended
with tests and a frontend layer.

---

## Notes

This project does not aim to be a complete financial system, but rather a **clean and realistic backend foundation** that reflects how enterprise applications are typically structured.

Decisions were made prioritizing:
- Code clarity over complexity
- Architecture over feature quantity
- Maintainability over quick solutions

---

## Author

Developed as a personal learning and demonstration project, with a focus on professional backend development practices.