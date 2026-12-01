# Banking Management System

An enterprise-style Banking Management System built using **ASP.NET Core .NET 10, Entity Framework Core 10, React, TypeScript, SQL Server and Microsoft Azure**.

The objective is to develop a secure, scalable and maintainable banking application following industry-standard software engineering practices.

## 1. Project Overview

The Banking Management System will provide functionality for managing customers, bank accounts, financial transactions and account statements.

The application follows **Clean Architecture** with a modular monolith approach.

## 2. Technology Stack

### Backend
- .NET 10 LTS
- ASP.NET Core Web API
- Entity Framework Core 10
- C#
- SQL Server 2022

### Frontend
- React
- TypeScript
- Vite

### Cloud and DevOps
- Microsoft Azure
- Azure App Service
- Azure SQL Database
- Azure Key Vault
- Azure DevOps / GitHub Actions
- Docker

### Testing
- xUnit
- Moq
- Integration Testing

## 3. Solution Architecture

```text
BankingManagementSystem
│
├── src
│   ├── BankingManagement.API
│   ├── BankingManagement.Application
│   ├── BankingManagement.Domain
│   └── BankingManagement.Infrastructure
│
├── tests
│   ├── BankingManagement.UnitTests
│   └── BankingManagement.IntegrationTests
│
├── frontend
│   └── React + TypeScript
│
├── BankingManagementSystem.slnx
└── README.md
```

### Project Responsibilities

**BankingManagement.API**
- REST API endpoints
- Dependency injection
- Middleware
- Authentication and authorization

**BankingManagement.Application**
- Application services
- Use cases
- Interfaces
- DTOs
- Validation

**BankingManagement.Domain**
- Domain entities
- Business rules
- Domain events
- Value objects

**BankingManagement.Infrastructure**
- Entity Framework Core
- SQL Server integration
- Repository implementations where justified
- External service integrations

## 4. Engineering Principles

The project follows:

- SOLID principles
- DRY – Don't Repeat Yourself
- KISS – Keep It Simple
- YAGNI – You Aren't Gonna Need It

Design patterns will be introduced only when they provide genuine architectural or business value.

## 5. Planned Business Modules

1. Customer Management
2. Bank Account Management
3. Savings Account Management
4. Current Account Management
5. Deposit Management
6. Withdrawal Management
7. Fund Transfers
8. Transaction History
9. Account Statements
10. Authentication and Authorization
11. Role-Based Access Control
12. Audit Logging

## 6. Important Banking Design Considerations

- Use decimal for monetary values.
- Maintain accurate transaction records.
- Ensure atomic fund transfers.
- Prevent duplicate transaction processing.
- Implement concurrency handling.
- Maintain audit trails.
- Protect sensitive customer information.

## 7. Development Setup

### Prerequisites

- .NET 10 SDK
- Node.js LTS
- npm
- SQL Server 2022
- Visual Studio Code
- Git

### Build Backend

```powershell
dotnet build BankingManagementSystem.slnx
```

### Run Backend

```powershell
dotnet run --project src/BankingManagement.API
```

### Frontend

Frontend setup instructions will be added when the React application is initialized.

## 8. Git Workflow

The project uses Git and GitHub for source control.

Main branches:

- main
- develop
- feature/*
- bugfix/*

Commit messages follow conventional commit naming.

Examples:

- feat: add customer registration
- feat: implement bank account creation
- fix: prevent duplicate fund transfers
- test: add account service unit tests
- refactor: simplify transaction processing

## 9. Project Roadmap

- [x] Initial .NET 10 solution setup
- [x] Clean Architecture project structure
- [ ] Repository configuration and documentation
- [ ] Unit test project
- [ ] Integration test project
- [ ] Customer Management
- [ ] Bank Account Management
- [ ] Deposit and Withdrawal
- [ ] Fund Transfers
- [ ] Authentication and Authorization
- [ ] React frontend
- [ ] Docker integration
- [ ] Azure deployment
- [ ] CI/CD pipeline

## 10. Project Status

**Current Status:** Initial backend foundation established.

**Repository:** https://github.com/NotchTechnologies/BankingManagementSystem

---

Developed and maintained by **NotchTechnologies**.