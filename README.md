# CarpoolClub Backend

An ASP.NET Core 8 Web API for a simple carpool board. Drivers post rides between two locations with a number of free seats and a price. Other users book a seat, and can cancel the booking before the ride departs.

This is a personal project. It is a learning and portfolio codebase, not a hosted service.

## Contents

- [Features](#features)
- [Tech stack](#tech-stack)
- [Solution layout](#solution-layout)
- [Business rules](#business-rules)
- [Getting started](#getting-started)
- [Configuration](#configuration)
- [Authentication](#authentication)
- [API reference](#api-reference)
- [Running the tests](#running-the-tests)
- [Security notes](#security-notes)
- [Known limitations](#known-limitations)

## Features

- **Accounts:** sign up, log in, log out, and fetch the current user.
- **Rides:** create a ride, list all rides, filter upcoming rides by departure, arrival and time, and list the rides you have booked.
- **Bookings:** book a seat on a ride, and cancel your booking before departure. Each booking gives up one seat.
- **Locations:** a list of place names, seeded from `CarpoolClub.Backend/StaticFiles/Locations.json` on first run.
- **User settings:** create, update and read a per-user settings record (text size and colours).
- **Security basics:** passwords are hashed with PBKDF2, the signed-in user comes from the token and not from the request for bookings and your own rides, and internal error messages are not returned to clients.

## Tech stack

| Area | Technology |
| --- | --- |
| Framework | ASP.NET Core Web API on .NET 8 |
| Data access | Entity Framework Core 7 with SQL Server |
| Application layer | MediatR (command and query handlers), AutoMapper, FluentValidation |
| Authentication | JWT bearer tokens, delivered in an HttpOnly cookie |
| Password hashing | `Microsoft.AspNetCore.Identity` `PasswordHasher` (PBKDF2) |
| API docs | Swagger UI (Swashbuckle) |
| Tests | xUnit with the EF Core in-memory provider |

## Solution layout

The solution is `CarpoolClub.Backend.sln`. It has five projects.

```
CarpoolClub.Backend.sln
├── CarpoolClub.Domain/          Entities (Ride, BookedRide, User, Location, Setting) and shared base types
├── CarpoolClub.Application/     Use cases: one folder per command or query, DTOs, validators,
│                                exceptions, pipeline behaviours, password helper
├── CarpoolClub.Persistence/     DbContext, EF configurations, migrations, repositories, unit of work,
│                                interceptors (audit fields, soft delete, domain events), seed data
├── CarpoolClub.Backend/         Web host: controllers, JWT and cookie auth, exception middleware, Swagger
│                                (project file is CarpoolClub.API.csproj)
└── CarpoolClub.Tests/           xUnit tests for booking rules, cancellation and password hashing
```

Requests flow from a controller to MediatR, then to a handler in `Application`, which uses `IUnitOfWork` and the repositories in `Persistence`. Validation runs in a pipeline behaviour before the handler. Exceptions are mapped to HTTP status codes in `ExceptionHandlingMiddleware`.

## Business rules

**Creating a ride**

- Departure time must be in the future.
- Seats must be between 1 and 8.
- Price must be zero or more.
- Departure and arrival must be different places.
- The creator is recorded from the signed-in user.

**Booking a seat**

- You cannot book your own ride. Returns 400.
- You cannot book a ride that has already departed. Returns 400.
- A full ride cannot be booked. Returns 409.
- You cannot book the same ride twice. Returns 409.
- Booking takes one seat. `PersonCapacity` is the number of seats still free.

**Cancelling a booking**

- Only the passenger who holds the booking can cancel it.
- Cancelling gives the seat back, and only before departure.

**Searching**

- `get-filtered` returns only rides that have not departed and still have free seats, newest departure first.

## Getting started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server (Developer, Express or LocalDB). The default connection string points at the default local instance (`Data Source=.`) with Windows authentication.

### 1. Clone the repository

```powershell
git clone https://github.com/AdamBinAamir/CarpoolClub.Backend.git
cd CarpoolClub.Backend
```

### 2. Set the JWT signing key

The repository does not contain a working signing key. The config files hold the placeholder `***REMOVED***`, so the app will fail to issue or validate tokens until you set one. The key must be at least 32 characters (256 bits) for HMAC SHA-256.

Generate a random key in PowerShell:

```powershell
$bytes = New-Object byte[] 48
[System.Security.Cryptography.RandomNumberGenerator]::Create().GetBytes($bytes)
[Convert]::ToBase64String($bytes)
```

Then set it with either option.

Environment variable, for the current PowerShell session:

```powershell
$env:JwtConfiguration__SecretKey = "<your key>"
```

User secrets, stored outside the repository:

```powershell
dotnet user-secrets init --project CarpoolClub.Backend
dotnet user-secrets set "JwtConfiguration:SecretKey" "<your key>" --project CarpoolClub.Backend
```

### 3. Check the connection string (optional)

The default connection string is `Data Source=.;Database=CarpoolClubDB;Trusted_Connection=True;TrustServerCertificate=True;`. To use a different server, set:

```powershell
$env:ConnectionStrings__CarpoolClubSqlConnection = "Server=localhost\SQLEXPRESS;Database=CarpoolClubDB;Trusted_Connection=True;TrustServerCertificate=True;"
```

### 4. Run the API

```powershell
dotnet run --project CarpoolClub.Backend
```

On startup the app:

- applies any pending EF Core migrations to `CarpoolClubDB`, creating the database if it does not exist;
- seeds the `Locations` table from `StaticFiles/Locations.json` if it is empty.

Open Swagger at <http://localhost:5267/swagger>. The port comes from `Properties/launchSettings.json`.

> **Port clash:** the HairSaloon backend also uses port 5267 by default. Change the port in one of the two `launchSettings.json` files if you run both at once.

> **Environment name:** the launch profile sets `ASPNETCORE_ENVIRONMENT=Development.Local`. ASP.NET Core loads `appsettings.Development.json` only for the environment named `Development`, so put local overrides in environment variables or user secrets, not in that file.

## Configuration

| Key | Purpose | Repository value |
| --- | --- | --- |
| `ConnectionStrings:CarpoolClubSqlConnection` | SQL Server connection | Local default instance, `CarpoolClubDB` |
| `JwtConfiguration:SecretKey` | HMAC key that signs tokens | Placeholder. **Must be set.** |
| `JwtConfiguration:ValidIssuer` | Token issuer | `CarpoolClubApi` |
| `JwtConfiguration:ValidAudience` | Token audience | `CarpoolClubWeb` |
| `CorsOrigins` | Comma-separated list of allowed browser origins, with credentials | `http://localhost:3000` |
| `ClientUrlSettings:Login` | Front-end login URL setting | `http://localhost:3000/login` |
| `AllowedHosts` | Standard ASP.NET Core host filter | `*` |

Any key can be overridden with an environment variable using `__` in place of `:`.

## Authentication

1. `POST /api/Account/signup` creates the user. The password is hashed before it is stored.
2. `POST /api/Account/login` checks the email and password. On success it:
   - sets an `Access-Token` cookie that is `HttpOnly`, `Secure` and `SameSite=None`, with a 5-hour cookie lifetime;
   - returns the current user's id, setting id, name, email and phone.
3. Protected endpoints read the token from that cookie. The JWT inside it expires after 60 minutes, so a user must log in again after that.
4. `POST /api/Account/logout` deletes the cookie. It does not revoke the JWT, which stays valid until it expires.

The token carries these claims: user id (`NameIdentifier`), setting id, name, email and mobile phone.

Because the cookie is `Secure` and `SameSite=None`, browsers send it only over HTTPS. Most browsers make an exception for `localhost`. A front end on another origin must be listed in `CorsOrigins`, and its requests must include credentials.

## API reference

All routes are under `/api`. "Auth" means the request must carry a valid `Access-Token` cookie.

### Account

| Method | Route | Auth | Body | Returns |
| --- | --- | --- | --- | --- |
| POST | `/api/Account/signup` | No | `{ "userName", "emailAddress", "phoneNumber", "password", "name" }` | Created user |
| POST | `/api/Account/login` | No | `{ "emailAddress", "password" }` | Current user, and sets the cookie. 401 if the login is wrong. |
| POST | `/api/Account/logout` | Yes | none | Clears the cookie |
| GET | `/api/Account/get-current-user` | Yes | none | Current user |

### Rides

| Method | Route | Auth | Body | Returns |
| --- | --- | --- | --- | --- |
| POST | `/api/Ride/create` | Yes | `{ "departure", "arrival", "personCapacity", "price", "departureTime" }` | Created ride |
| POST | `/api/Ride/book` | Yes | `{ "id" }` (ride id) | Ride with updated seat count |
| POST | `/api/Ride/cancel-booking` | Yes | `{ "rideId" }` | Ride with updated seat count |
| GET | `/api/Ride/get-all` | Yes | none | All rides |
| POST | `/api/Ride/get-filtered` | Yes | `{ "departure", "arrival", "departureTime" }`, all optional | Upcoming rides with free seats |
| POST | `/api/Ride/get-user-rides` | Yes | `{}` | Rides you have booked |

### Locations

| Method | Route | Auth | Returns |
| --- | --- | --- | --- |
| GET | `/api/Location/get-all` | Yes | All seeded locations |

### Settings

| Method | Route | Auth | Body or query | Returns |
| --- | --- | --- | --- | --- |
| POST | `/api/Setting/create` | Yes | `{ "userId", "textSize", "textColor", "primaryColor", "secondaryColor" }` | Created setting |
| POST | `/api/Setting/update` | Yes | `{ "id", "userId", "textSize", "textColor", "primaryColor", "secondaryColor" }` | Updated setting |
| GET | `/api/Setting/get?id=<guid>` | Yes | Query `id` | Setting |

See [Known limitations](#known-limitations) for the settings endpoints.

### Errors

| Status | When |
| --- | --- |
| 400 | Validation failed, or a booking rule was broken (own ride, departed ride) |
| 401 | Not signed in, or wrong email or password |
| 404 | The ride or booking was not found |
| 409 | Conflict: no seats left, already booked, or duplicate |
| 500 | Unexpected error. The response body is a generic message. The details are written to the server log. |

## Running the tests

```powershell
dotnet test CarpoolClub.Backend.sln
```

The suite has 11 tests in two files:

- `BookingTests.cs` covers booking a seat, capacity going down, the own-ride, departed-ride, full-ride and duplicate rules, and cancellation.
- `PasswordTests.cs` covers login with a wrong password being rejected, and a legacy plain-text password being upgraded to a hash on login.

The tests use an EF Core in-memory database through `RideTestHarness`, so they need no SQL Server.

## Security notes

- Passwords are hashed with PBKDF2 through ASP.NET Core's `PasswordHasher`. A password stored as plain text is checked once, then replaced with a hash on the next successful login.
- Bookings, cancellations and "my rides" use the user id from the token. A client cannot book as someone else or read someone else's bookings.
- Ride creator, and the modified-by and deleted-by fields, are set by the audit interceptor from the token.
- Internal exceptions are logged in full, but the client receives only a generic message.
- The signing key and connection strings are not stored in the repository. Earlier commits did contain a signing key and a seeded password. The history was rewritten to remove them. If you ever ran an older build with those values, rotate the key.

## Known limitations

These are known gaps in a personal project, listed so nobody mistakes them for finished behaviour.

- **Race on the last seat.** The seat check and decrement are not atomic. Two people booking the last seat at the same moment can both succeed. The fix is a row-version concurrency token on `Ride` and a migration.
- **Settings are not owner-checked.** `create` and `update` take `userId` from the request body, and `get` returns any setting by id. Any signed-in user who knows a setting id can read or change it. The fix is to take the user id from the token, as the booking endpoints do.
- **Duplicate bookings are checked in code only.** `BookedRides` has no unique index on `(UserId, RideId)`.
- **Time zones are mixed.** Booking and cancellation compare against `DateTime.UtcNow`. The filtered search compares against `DateTime.Now`, so results can be off by the server's UTC offset.
- **Exact-match search.** `get-filtered` matches departure, arrival and departure time exactly, so "Lahore" does not match "lahore" or "Lahore, PK".
- **Logout does not revoke tokens.** A copied JWT works until it expires, 60 minutes after login.
- **No rate limiting or email verification** on sign-up or login.
- **Application Insights** is wired in through `AddApplicationInsightsTelemetry()`. Remove that call if you do not use it.
