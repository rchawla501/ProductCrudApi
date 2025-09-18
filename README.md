# Product Management API (.NET 9)

A Web API built with **.NET 9** that provides **CRUD operations** for managing products using **RESTful endpoints**. The project uses **Entity Framework Core** with an **in-memory database** for data persistence and includes a **MSTest** project for basic unit testing.

---

## Features

- Create, Read, Update, and Delete products
- RESTful API endpoints
- Unit tests using MSTest
- In-memory database with EF Core
- Built with .NET 9 Web API template
- Swagger UI is available to test endpoints

## Prerequisites : 
- .NET 9 SDK
  
## Notes : 
1. MS Tests are only provided for controllers, using MOQ for creating mock repository and database context
2. Console logging is used to log errors.
3. Automapper is used to DTO mapping
4. Initial sample data is seeded in InMemory DB.

## Getting Started : 
1. Cloning the repo in your local
2. To test the application, run the solution in debug mode.
3. Paste "https://localhost:7130/swagger" in browser. This will load the Swagger UI page to test the endpoints.
4. To run test cases , right click on the Test project and select Run Tests.
5. Ensure the API application is running before the frontend app.
   

