# Tax Calculator API

Web API for simulating tax calculations, based on progressive tax rules in GB.
Built on **.NET 8**.
Additionally, it is created using Onion architecture, so it is open for future extensions with minimal effort.

## Tech Stack
*   **Runtime:** .NET 8 (ASP.NET Core)
*   **Database:** MS SQL
*   **Documentation:** Swagger / OpenAPI
*   **Testing:** xUnit / FluentAssertions as a single example, for understanding of use.


## Getting started

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com)
- Any IDE (VS Code, Visual Studio 2022)
- Docker Desktop is installed and running (in case you want to use it).
- SQL Server on the host machine with **SQL Server Authentication** enabled.
- TCP/IP protocol enabled in SQL Server Configuration Manager 

### Local Setup
- Clone from repository.
- Change connection string to use your proper Sql server in appsettings.json file in case you dont want to use Docker.
- If you use Docker - connection string to database should be places as a secret into .env file, in the roor folder, like DB_PASSWORD=<InsertYourPasswordHere> 
- Run an IDE (TaxCalculatior.Api should be set as main project). 
Migrations should create Table TaxBound and seed with data
- Once the application is up and running, you can explore the interactive Swagger UI at:
http://localhost:5000/swagger or http://localhost:32770/swagger (depending what way of start you use).

In case there is a need to create Database manually, use next sql please:

Create table TaxBands
(
ID int Identity(1,1) primary key,
LowerLimit int NOT NULL,
UpperLimit INT NULL,
TaxRate INT NOT NULL
)

INSERT INTO TaxBands (LowerLimit, UpperLimit, Taxrate)
VALUES 
(0, 5000, 0),
(5000, 20000, 20),
(20000, null, 40)