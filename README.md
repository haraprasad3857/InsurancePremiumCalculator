# Insurance Premium Calculator

## Overview

This is an ASP.NET Core MVC (.NET 8) application developed as part of the TAL coding assessment.

The application calculates the monthly insurance premium based on:
- Member Name
- Age Next Birthday
- Date of Birth
- Occupation
- Death Sum Insured

The premium is calculated automatically when all mandatory fields are entered and the occupation is selected.

---

## Technology Stack

- ASP.NET Core MVC
- .NET 8
- C#
- HTML
- CSS
- JavaScript
- Swagger/OpenAPI
- xUnit
- Moq

---

## Project Structure

```
InsurancePremiumCalculator
│
├── Controllers
├── Models
├── Views
├── Services
├── Repositories
├── Interfaces
├── Middleware
├── wwwroot/js
└── Program.cs
```
---

## Premium Formula

```
Monthly Premium =
(Death Cover × Occupation Factor × Age) / 1000
```

---

## Occupation Factors

| Rating       | Factor    |
|--------------|-----------|
| Professional |  1.50m    |
| White Collar |  2.25m    |
| Light Manual |  11.50m   |
| Heavy Manual |  31.75m   |

---

## Features

- MVC Architecture
- Repository Pattern
- Service Layer
- Dependency Injection
- REST API
- Swagger Documentation
- Exception Handling Middleware
- Client-side Validation
- Automatic Premium Calculation
- Logging
- Unit Testing

---

## REST API

### Calculate Premium

POST

```
/api/premium/calculate
```

Sample Request

```json
{
  "age": 30,
  "occupation": "Doctor",
  "deathCover": 100000
}
```

Sample Response

```json
{
  "monthlyPremium": 3000
}
```

---

## Unit Tests

The project contains xUnit tests for:

- Premium calculation
- Invalid occupation
- Multiple occupation scenarios

All tests pass successfully.

---
---

## Assumptions

- All fields are mandatory.
- Premium is calculated only when all required fields are entered.
- Occupation determines the rating factor.
- Occupation data is stored in an in-memory repository.

---

## How to Run

1. Clone the repository.
2. Open the solution in Visual Studio.
3. Restore NuGet packages.
4. Build the solution.
5. Press **F5** to run the application.
6. Browse to `/swagger` to test the API.

---

## Author

Developed by H.P Pradhan as part of the TAL Insurance Coding Assessment.