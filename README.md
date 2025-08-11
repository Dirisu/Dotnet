# FirstAllyBanking Overview

 This project demonstrates the implementation of a robust banking transaction system using the .NET stack. The system is designed with an emphasis on domain-driven design, CQRS pattern, data persistence, transactional integrity, and integration with external services.

 ## Features

- Account creation
- View account details, balances, and transaction history
- Deposits and withdrawals
- Account-to-account transfers

## Tech Stack
- Backend Framework: ASP.NET Core 8
- Architecture: CQRS
- Database: SQL Server
- ORM: Entity Framework Core
- API Documentation: Swagger / OpenAPI
- Security: JWT authentication, data validation
- Logging: OpenTelemetry
- Testing: xUnit

## Security
- Sensitive data is encrypted (e.g., email, address, BVN)
- Role-Based Access Control (RBAC) to protect endpoints and user roles
