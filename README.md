# Tax Calculator API (https://github.com/MykhailoChuma/TaxCalculator)

Web API for simulating tax calculations, based on progressive tax rules in GB.
Built on **.NET 8**.
Additionally, it is created using Onion architecture, so it is open for future extensions with minimal effort.

## Tech Stack
*   **Runtime:** .NET 8 (ASP.NET Core)
*   **Database:** MS SQL
*   **Documentation:** Swagger / OpenAPI
*   **Testing:** xUnit / FluentAssertions as a single example, for understanding of use.
*   **Containerization** Simple example demonstrating how api can start in Docker container.


## Getting started

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com)
- Any IDE (VS Code, Visual Studio 2022)
- SQL Server on the host machine with **SQL Server Authentication** enabled.
- Docker Desktop is installed and running (in case you want to use it).

- TCP/IP protocol enabled in SQL Server Configuration Manager 

### Local Setup
- Clone from repository (https://github.com/MykhailoChuma/TaxCalculator).
- Change connection string to use your proper Sql server in appsettings.json file in case you are testing in IDE.
- Run an IDE (TaxCalculatior.Api should be set as main project). 
- If everything is OK - migrations should create table TaxBound and seed with data in your database, 
swagger should start on http://localhost:5000/swagger.

- In case you use Docker - connection string to database should be placed as a secret into .env file, in the roor folder, like DB_PASSWORD=<InsertYourPasswordHere> 
- Once the application is up and running, you can explore the interactive Swagger UI at:
http://localhost:32770/swagger.


- Do not consider this as readme part, just for demonstration purposes or additional help material.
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