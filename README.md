# Gym Access Backend

An ASP.NET Core Web API that lets gym members buy a daily pass. A purchase saves a reservation, takes payment, generates a QR code, and emails the QR code to the member.

## Features

- `POST /reservations` endpoint to purchase a daily pass
- QR code generation (QRCoder), returned as a base64 string and attached to the confirmation email
- Reservation persistence with an in-memory repository (a SQLite repository is also present)
- Stub payment service (no real charges) and SMTP email delivery (Gmail by default)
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
  Services/                       SMTP email service and stub payment service
GymAccessBackend.WebAPI/          HTTP layer: endpoints, DI wiring, request/response DTOs
```

Dependencies flow `WebAPI` -> `Core` and `WebAPI` -> `Infrastructure` -> `Core`.

## Getting Started

### Prerequisites

- .NET 9 SDK
- A Gmail account with 2-Step Verification and an [app password](https://myaccount.google.com/apppasswords) (used to send the QR code email)

### Set the email credentials

Required before the first run, otherwise purchases fail with "Failed to send confirmation email.". Run from the repo root, using your Gmail address and the app password (not your account password):

```bash
dotnet user-secrets set "Smtp:User" "you@gmail.com" --project GymAccessBackend.WebAPI
dotnet user-secrets set "Smtp:Password" "<app-password>" --project GymAccessBackend.WebAPI
```

They are stored outside the repo in `%APPDATA%\Microsoft\UserSecrets\<UserSecretsId>\secrets.json` and only loaded in the `Development` environment.

### Run

```bash
dotnet run --project GymAccessBackend.WebAPI --launch-profile http
```

The `http` profile listens on http://localhost:5269, which is what the frontend calls. See `Properties/launchSettings.json` for the other profiles.

### Build

```bash
dotnet build GymAccessBackend.sln
```

### Docker

A [Dockerfile](GymAccessBackend.WebAPI/Dockerfile) is provided in the WebAPI project.

## API

Endpoints are in `GymAccessBackend.WebAPI/Controllers`: `ReservationsController` and `ConfigurationController`.

### `POST /reservations`

Buys a daily pass.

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

On success, returns `200 OK` with `{ email, dayRequested, qrCodeToken }`, where `qrCodeToken` is the base64 PNG of the QR code. If a purchase step fails, returns a problem response (`500`) whose `detail` holds the error message.

### `GET /reservations`

Development only (`404` otherwise). Lists all reservations with the card number masked.

### `GET /configuration` and `POST /configuration`

Development only (`404` otherwise). `GET` returns `{ "emailEnabled": false }`. `POST` with body `{ "emailEnabled": true }` sets the value and returns it. See [Email sending switch](#email-sending-switch).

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

Settings live in `GymAccessBackend.WebAPI/appsettings.json`:

- `Cors:AllowedOrigins`: origins allowed to call the API (default `http://localhost:8080`, the frontend dev server).
- `Smtp`: `Enabled`, `Host`, `Port`, `FromName`, plus `User` and `Password` (set `User` and `Password` with user-secrets; see [Set the email credentials](#set-the-email-credentials)).

### Email sending switch

`Smtp:Enabled` is `false` in the committed `appsettings.json`. While disabled, a purchase still succeeds and returns the QR code, but no email is sent. To send real emails locally, enable it without touching the committed file:

```bash
dotnet user-secrets set "Smtp:Enabled" "true" --project GymAccessBackend.WebAPI
```

In `Development` you can also read and change the value at runtime with `GET /configuration` and `POST /configuration` (it resets to the configured value on restart).

Use the `http` profile when running with the frontend so it can call `http://localhost:5269` without an HTTPS redirect.

Services are registered in [ServiceCollectionExtensions.cs](GymAccessBackend.WebAPI/ServiceCollectionExtensions.cs); swap the payment service or the repository there to use real implementations.
