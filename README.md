# Gym Access Backend

An ASP.NET Core Web API that lets gym members buy a daily pass. A purchase saves a reservation, takes payment, generates a QR code, and emails the QR code to the member.

## Features

- `POST /payment` endpoint to purchase a daily pass
- QR code generation (QRCoder), returned as a base64 string and attached to the confirmation email
- Reservation persistence with an in-memory repository (a SQLite repository is also present)
- Stub payment and email services (no real charges or emails are sent)
- OpenAPI document, Swagger UI, and ReDoc in Development

## Tech Stack

- .NET 9 / ASP.NET Core minimal APIs
- Entity Framework Core 9 with SQLite
- MailKit
- QRCoder
- Swashbuckle (Swagger UI, ReDoc)

## Project Structure

```
GymAccessBackend.sln
GymAccessBackend.Core/            Domain: models, enums, interfaces, and purchase logic
GymAccessBackend.Infrastructure/  Implementations of the Core interfaces
  Repositories/InMemory/          In-memory reservation repository (currently registered)
  Repositories/SQLite/            EF Core SQLite repository and context
  Services/                       Stub email and payment services
GymAccessBackend.WebAPI/          HTTP layer: endpoints, DI wiring, request/response DTOs
```

Dependencies flow `WebAPI` -> `Core` and `WebAPI` -> `Infrastructure` -> `Core`.

## Getting Started

### Prerequisites

- .NET 9 SDK

### Run

```bash
dotnet run --project GymAccessBackend.WebAPI
```

The API listens on http://localhost:5269 and https://localhost:7274 (see `Properties/launchSettings.json`).

### Build

```bash
dotnet build GymAccessBackend.sln
```

### Docker

A [Dockerfile](GymAccessBackend.WebAPI/Dockerfile) is provided in the WebAPI project.

## API

### `POST /payment`

Request body:

```json
{
  "cardNumber": "4111111111111111",
  "cardHolder": "Jane Doe",
  "email": "jane@example.com",
  "dayRequested": "2026-12-01"
}
```

All fields are required. A missing or blank field returns `400 Bad Request`.

On success, returns `200 OK` with the purchase result containing the QR code as a base64 string.

In Development, API docs are available at `/openapi/v1.json`, `/swagger` (Swagger UI), and ReDoc.

## How a Purchase Works

1. `PurchaseLogic` saves a reservation with status `Pending`.
2. A QR code is generated from the member's email.
3. The payment service charges 15.00.
4. The reservation is updated to `Confirmed` and the QR code is stored.
5. A confirmation email with the embedded QR code is sent.
6. The base64 QR code is returned to the caller.

Any failed step returns an unsuccessful result.

## Configuration

Settings live in `GymAccessBackend.WebAPI/appsettings.json` and `appsettings.Development.json`. Services are registered in [ServiceCollectionExtensions.cs](GymAccessBackend.WebAPI/ServiceCollectionExtensions.cs); swap the stub services or the repository there to use real implementations.
