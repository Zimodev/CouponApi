# 🧾 Coupon API

## 📋 Project Overview

Coupon API is an ASP.NET Core Web API for creating and validating discount coupons.

The project was built to practice backend development concepts such as:

* Layered Architecture
* Repository Pattern
* Unit of Work Pattern
* DTO Pattern
* FluentValidation
* Entity Framework Core
* Global Exception Handling Middleware

---

## 🛠️ Technology Stack

| Component     | Technology                     |
| ------------- | ------------------------------ |
| Framework     | ASP.NET Core Web API (.NET 10) |
| ORM           | Entity Framework Core          |
| Database      | SQL Server                     |
| Validation    | FluentValidation               |
| Documentation | Swagger / OpenAPI              |

---

## 📦 Project Structure

```text
CouponApi/
├── Controllers/
│   ├── CouponsController.cs
│   └── TestController.cs
│
├── Models/
│   ├── Coupon.cs
│   └── DiscountType.cs
│
├── Dtos/
│   ├── Requests/
│   └── Responses/
│
├── Services/
│   ├── Interfaces/
│   └── CouponService.cs
│
├── Repositories/
│   ├── Interfaces/
│   └── CouponRepository.cs
│
├── Data/
│   ├── AppDbContext.cs
│   └── SeedData.cs
│
├── Validators/
├── Middleware/
├── Exceptions/
├── UnitOfWork/
├── Migrations/
│
└── Program.cs
```

---

## 🚀 Getting Started

### Prerequisites

* .NET 10 SDK
* SQL Server

---

### 1. Restore Packages

```bash
dotnet restore
```

---

### 2. Configure Database

Update the connection string inside:

```text
appsettings.json
```

Example:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=CouponDb;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

---

### 3. Apply Migrations

```bash
dotnet ef database update
```

This command will:

* Create the database
* Apply migrations

---

### 4. Run the Application

```bash
dotnet run
```

---

### 5. Open Swagger

After running the application, open:

```text
/swagger
```

using the application's configured URL.

---

## 📚 API Endpoints

### Create Coupon

```http
POST /api/coupons
```

Request:

```json
{
  "code": "SUMMER25",
  "discountType": 0,
  "value": 25,
  "minPurchaseAmount": 100,
  "expirationDate": "2027-12-31T00:00:00"
}
```

Response:

```json
{
  "couponId": "guid",
  "couponCode": "SUMMER25",
  "discountType": 0,
  "value": 25,
  "minPurchaseAmount": 100,
  "expirationDate": "2027-12-31T00:00:00"
}
```

---

### Validate Coupon

```http
POST /api/coupons/validate
```

Request:

```json
{
  "couponCode": "Test0",
  "purchaseAmount": 1000000
}
```

Successful Response:

```json
{
  "discountAmount": 250000,
  "finalPrice": 750000
}
```

---

## ✅ Validation Rules

### Create Coupon

* Code is required
* Code length must be between 2 and 50 characters
* DiscountType must be a valid enum value
* Percentage discount value must be between 1 and 100
* Fixed amount discount value must be greater than 0
* MinPurchaseAmount must be greater than 0
* ExpirationDate must be in the future

---

## ⚠️ Business Rules

When validating a coupon:

* Coupon must exist
* Coupon must be active
* Coupon must not be expired
* Purchase amount must satisfy minimum purchase amount

---

## 🌱 Seed Data

When the application starts for the first time, the database is seeded with sample coupons.

| Code  | Type             | Status   |
| ----- | ---------------- | -------- |
| Test0 | Percentage (25%) | Active   |
| Test1 | Fixed Amount     | Expired  |
| Test2 | Percentage (45%) | Active   |
| Test3 | Percentage (30%) | Inactive |
| Test4 | Fixed Amount     | Active   |

These coupons can be used to test different validation scenarios.

---

## 🧪 Testing Scenarios

### Valid Coupon

```json
{
  "couponCode": "Test0",
  "purchaseAmount": 1000000
}
```

Expected Result:

```text
200 OK
```

---

### Expired Coupon

```json
{
  "couponCode": "Test1",
  "purchaseAmount": 2000000
}
```

Expected Result:

```text
400 Bad Request
```

---

### Inactive Coupon

```json
{
  "couponCode": "Test3",
  "purchaseAmount": 30000000
}
```

Expected Result:

```text
400 Bad Request
```

---

### Coupon Not Found

```json
{
  "couponCode": "INVALID_CODE",
  "purchaseAmount": 1000000
}
```

Expected Result:

```text
404 Not Found
```

---

## 🧪 Testing Global Exception Middleware

A dedicated test endpoint is available:

```http
GET /api/test/error
```

Purpose:

* Verify that Global Exception Middleware works correctly.
* Verify that unhandled exceptions are converted into proper API responses.

Expected Response:

```json
{
  "message": "Intentional test exception."
}
```

Expected Status Code:

```text
500 Internal Server Error
```

---

## 🚨 Error Handling

The application uses Global Exception Middleware.

Example Error Response:

```json
{
  "message": "Coupon has expired."
}
```

Possible Status Codes:

| Status Code | Meaning                           |
| ----------- | --------------------------------- |
| 200         | Success                           |
| 201         | Resource Created                  |
| 400         | Validation or Business Rule Error |
| 404         | Coupon Not Found                  |
| 500         | Unexpected Server Error           |

---

## 🏗️ Architecture

```text
Controllers
    ↓
Services
    ↓
Repositories
    ↓
Unit Of Work
    ↓
Entity Framework Core
    ↓
Database
```

Business logic is implemented in the Service layer.

---

## 🔧 Useful Commands

Restore packages:

```bash
dotnet restore
```

Build:

```bash
dotnet build
```

Run:

```bash
dotnet run
```

Create migration:

```bash
dotnet ef migrations add MigrationName
```

Update database:

```bash
dotnet ef database update
```

Remove last migration:

```bash
dotnet ef migrations remove
```

---

## 📚 Concepts Demonstrated

* ASP.NET Core Web API
* Entity Framework Core
* Repository Pattern
* Unit Of Work Pattern
* DTO Pattern
* Dependency Injection
* FluentValidation
* Global Exception Middleware
* Layered Architecture

---

## 👨‍💻 Author

Backend practice project built with ASP.NET Core.
