# EmployeeManagement - CQRS Pattern

## Project Structure

### API Layer
Controllers → EmployeeController.cs

### DAL Layer

Data → ApplicationDBContext.cs

Entities → BaseEntity.cs, Employee.cs, Department.cs

Models  
CommandModel → EmployeeCommandModel.cs  
QueryModel → EmployeeQueryModel.cs

Repository  
Command → IEmployeeCommandRepository.cs, EmployeeCommandRepository.cs  
Query → IEmployeeQueryRepository.cs, EmployeeQueryRepository.cs

Service  
Command → IEmployeeCommandService.cs, EmployeeCommandService.cs  
Query → IEmployeeQueryService.cs, EmployeeQueryService.cs

## Features Implemented

- Employee CRUD Operations
- REST APIs
- Entity Framework Core
- CQRS Pattern
- Command & Query Separation
- Repository Pattern
- Service Layer Pattern
- Soft Delete Functionality
- SQL Server Integration
- Department-wise Employee Management
- Asynchronous Database Operations
