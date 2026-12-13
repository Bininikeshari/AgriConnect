
# AgriConnect

AgriConnect is a service-oriented agricultural management platform that connects farmers, suppliers, agriculture officers and administrators. The system supports agricultural supply procurement, crop marketing, officer verification and administrative monitoring.

Developed for the CSE5203 – Service Oriented Computing module (PRAC1).

## System Architecture

The application follows a Service-Oriented Architecture (SOA) with four RESTful APIs and a shared web client. Each backend service maintains an independent SQL Server database.

| Component | Responsibility | Port |
|---|---|---|
| FarmerApi | Supply requests, crop listings and orders | 5001 |
| SupplierApi | Inventory, quotations, notifications and deliveries | 5002 |
| OfficerApi | Verification, recommendations and compliance | 5003 |
| AdminApi | Authentication, user management and profiles | 5004 |
| AgriConnect.Client | Role-based web interface | 5100 |

## Key Features

- **Farmer:** Registration, supply requests, quotation comparison, order confirmation, crop listings and agricultural recommendations.
- **Supplier:** Inventory management, regional notifications, quotation submission, stock validation and delivery management.
- **Agriculture Officer:** Assigned request verification, approval and rejection, recommendations and compliance monitoring.
- **Administrator:** Staff account creation, user management, account status management, order monitoring and analytics.

## Technologies Used

- C# and .NET 10
- ASP.NET Core Web API
- Entity Framework Core
- Microsoft SQL Server
- HTML5, CSS3 and JavaScript
- JWT Authentication and BCrypt
- Scalar API Reference
- Git, GitHub and Visual Studio Code

## Project Structure

```text
AgriConnect/
├── AdminApi/
├── FarmerApi/
├── SupplierApi/
├── OfficerApi/
├── AgriConnect.Client/
├── .gitignore
└── README.md
```

Each backend service uses controllers, entities, DTOs, database contexts, service interfaces and service implementations. Dedicated API clients support inter-service communication.

## Database Architecture

| Service | Database |
|---|---|
| AdminApi | AgriConnect_Admin_db |
| FarmerApi | AgriConnect_Farmer_db |
| SupplierApi | AgriConnect_Supplier_db |
| OfficerApi | AgriConnect_Officer_db |

Entity Framework Core migrations are included for database schema creation and maintenance.

## System Workflow

1. A farmer submits an agricultural supply request.
2. Regional suppliers receive request notifications and submit quotations.
3. The assigned agriculture officer reviews and approves or rejects the request.
4. The farmer compares quotations and confirms an order after approval.
5. The selected supplier manages the delivery process.
6. The administrator monitors users, orders and platform activities.

Farmers can also publish harvested crop listings for suppliers to browse.

## Security

- JWT authentication and role-based authorization
- BCrypt password hashing
- Server-side input and resource ownership validation
- District-based request filtering
- Internal service key verification
- Sensitive configuration using .NET User Secrets

Actual passwords and secret keys must not be committed to the repository.

## Prerequisites

- .NET 10 SDK
- Microsoft SQL Server
- Entity Framework Core CLI
- Git
- Visual Studio Code or Visual Studio
- A modern web browser

SQL Server Management Studio is recommended for database inspection.

## Installation and Setup

### 1. Clone the Repository

```powershell
git clone https://github.com/Bininikeshari/AgriConnect.git
cd AgriConnect
```

### 2. Restore Dependencies

```powershell
dotnet restore AdminApi
dotnet restore FarmerApi
dotnet restore SupplierApi
dotnet restore OfficerApi
dotnet restore AgriConnect.Client
```

### 3. Configure SQL Server

Update the `DefaultConnection` value in each backend API's `appsettings.json` according to the local SQL Server environment.

Example:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=AgriConnect_Admin_db;Integrated Security=True;Encrypt=True;TrustServerCertificate=true;"
}
```

Use the corresponding database name for each service.

### 4. Configure JWT Authentication

Generate a secure JWT signing key and configure the same key for all four backend services.

```powershell
dotnet user-secrets set "JwtSettings:SecretKey" "YOUR_JWT_SECRET_KEY" --project AdminApi
dotnet user-secrets set "JwtSettings:SecretKey" "YOUR_JWT_SECRET_KEY" --project FarmerApi
dotnet user-secrets set "JwtSettings:SecretKey" "YOUR_JWT_SECRET_KEY" --project SupplierApi
dotnet user-secrets set "JwtSettings:SecretKey" "YOUR_JWT_SECRET_KEY" --project OfficerApi
```

The JWT issuer and audience must remain consistent across all backend services.

### 5. Configure Internal Service Keys

Configure a shared key between FarmerApi and SupplierApi.

```powershell
dotnet user-secrets set "Services:FarmerInternalKey" "YOUR_FARMER_SERVICE_KEY" --project FarmerApi
dotnet user-secrets set "Services:FarmerInternalKey" "YOUR_FARMER_SERVICE_KEY" --project SupplierApi
```

Configure a separate shared key between FarmerApi and OfficerApi.

```powershell
dotnet user-secrets set "Services:OfficerInternalKey" "YOUR_OFFICER_SERVICE_KEY" --project FarmerApi
dotnet user-secrets set "Services:OfficerInternalKey" "YOUR_OFFICER_SERVICE_KEY" --project OfficerApi
```

Replace all placeholder keys with securely generated values.

### 6. Configure the Initial Administrator

```powershell
dotnet user-secrets set "SeedAdmin:Email" "YOUR_ADMIN_EMAIL" --project AdminApi
dotnet user-secrets set "SeedAdmin:Password" "YOUR_ADMIN_PASSWORD" --project AdminApi
```

Replace the placeholders with valid administrator credentials. The database seeder creates the initial administrator during development startup if one does not already exist.

### 7. Apply Database Migrations

Install the EF Core CLI if it is not already installed.

```powershell
dotnet tool install --global dotnet-ef --version 10.0.12
```

Apply the existing migrations.

```powershell
dotnet ef database update --project AdminApi
dotnet ef database update --project FarmerApi
dotnet ef database update --project SupplierApi
dotnet ef database update --project OfficerApi
```

### 8. Run the Application

Run each command in a separate terminal from the project root.

```powershell
dotnet run --project AdminApi --launch-profile http
dotnet run --project FarmerApi --launch-profile http
dotnet run --project SupplierApi --launch-profile http
dotnet run --project OfficerApi --launch-profile http
dotnet run --project AgriConnect.Client --launch-profile http
```

Keep all five applications running and open:

http://localhost:5100

Sign in using the configured administrator account, create agriculture officer accounts and register farmers and suppliers through the application.

Demonstration records must be created separately through the application.

## API Documentation

Scalar API documentation is available in the Development environment.

| Service | URL |
|---|---|
| FarmerApi | http://localhost:5001/scalar |
| SupplierApi | http://localhost:5002/scalar |
| OfficerApi | http://localhost:5003/scalar |
| AdminApi | http://localhost:5004/scalar |

## System Testing

Manual testing focused on authentication, procurement workflows, quotation validation, officer verification, delivery management, database persistence and access control.

## Current Limitations

- Services communicate through synchronous HTTP requests.
- Cross-service operations do not use distributed transactions.
- The marketplace does not include a separate buyer account role.
- Automated testing and service resilience could be enhanced.

## Team Members

**Group No: 7**

| Student Name | Cardiff Student ID | ICBT Student ID | Assigned Components |
|---|---|---|---|
| G.W. Binini Keshari | st20356811 | CL/HDCSE/CMU/13733 | FarmerApi and OfficerApi |
| P.W.A. Nimthara Piyumandi Perera | st20356813 | CL/HDCSE/CMU/13735 | SupplierApi and AdminApi |

Individual contributions are documented separately in the reflective reports.

---

Developed for academic purposes.
