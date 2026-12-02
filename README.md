# DonationHub

DonationHub is a .NET 10 ASP.NET Core Web API for Tawjeh Academy’s .NET Level 2, Round 2. Sprint 1 implements Identity and Categories in a four-project Clean Architecture solution (`DonationHub.slnx`).

## Prerequisites

- .NET 10 SDK
- SQL Server
- EF Core CLI 10.0.15. Install it if needed with `dotnet tool install --global dotnet-ef --version 10.0.15`.

## Configure User Secrets

Run all commands from the repository root, where `DonationHub.slnx` is located. Replace the placeholders with local values. Use three distinct email addresses and passwords of at least eight characters with an uppercase letter, a lowercase letter, and a digit. Use a random JWT signing key of at least 32 ASCII characters. Keep real values out of Git.

```sh
dotnet user-secrets set "ConnectionStrings:DefaultConnection" '<sql-server-connection-string>' --project DonationHub.Api
dotnet user-secrets set "Jwt:SecretKey" '<jwt-signing-key>' --project DonationHub.Api
dotnet user-secrets set "SeedAdmin:Email" '<admin-email>' --project DonationHub.Api
dotnet user-secrets set "SeedAdmin:Password" '<admin-password>' --project DonationHub.Api
dotnet user-secrets set "SeedAdmin:FullName" '<admin-full-name>' --project DonationHub.Api
dotnet user-secrets set "DevelopmentSeed:CampaignManagerEmail" '<campaign-manager-email>' --project DonationHub.Api
dotnet user-secrets set "DevelopmentSeed:CampaignManagerPassword" '<campaign-manager-password>' --project DonationHub.Api
dotnet user-secrets set "DevelopmentSeed:DonorEmail" '<donor-email>' --project DonationHub.Api
dotnet user-secrets set "DevelopmentSeed:DonorPassword" '<donor-password>' --project DonationHub.Api
```

Development settings supply `Jwt:Issuer`, `Jwt:Audience`, `Jwt:ExpiryMinutes` (15), and `Jwt:RefreshTokenExpiryDays` (7).

At startup, the API seeds the `Admin`, `CampaignManager`, and `Donor` roles and the configured Admin account. In Development, it also seeds one CampaignManager, one Donor, and five categories with Arabic and English names. Seed passwords are used when accounts are first created.

## Apply Database Migrations

Apply the existing migrations in `DonationHub.Infrastructure/Persistence/Migrations` before starting the API. The command uses the API startup project and loads Development configuration, including User Secrets.

```sh
dotnet ef database update --context AppDbContext --project DonationHub.Infrastructure --startup-project DonationHub.Api -- --environment Development
```

## Run and Test the API

Trust the local HTTPS development certificate and start the API with the `https` launch profile.

```sh
dotnet dev-certs https --trust
dotnet run --project DonationHub.Api --launch-profile https
```

Open [Scalar](https://localhost:7107/scalar/v1) or the [OpenAPI document](https://localhost:7107/openapi/v1.json). Both are available in Development.

1. In Scalar, send `POST /api/v1/auth/login` with the `email` and `password` of a seeded user. Copy `accessToken` from the response.
2. Open `GET /api/v1/auth/me`, paste the token into the Bearer authentication field, and send the request. The API returns the signed-in user’s profile.
3. Send `GET /api/v1/categories` to view the seeded categories. This endpoint is public.

For clients that accept raw headers, use `Authorization: Bearer <access-token>` on protected requests.

**Mentor clarification pending.** Register and Create Staff return HTTP 201. The `Location` header is unresolved because Sprint 1 defines no GET route for the newly created account.

## Design Decisions

The Generic Repository stages category inserts and deletes and loads tracked categories for updates. The Unit of Work saves the pending changes together through the shared `AppDbContext`.

Category queries use `AppDbContext` directly so EF Core can filter and project the data in SQL. `AsNoTracking()` avoids change-tracking overhead on read-only queries. Projecting to `CategoryResponse` selects only the fields the API needs and keeps persistence entities out of responses. [DonationHub SRS §3.3, Rule 5](https://github.com/fares-ma/.NET-Level-2-RoadMap/blob/Fares-Dev/resources/SRS-DonationHub.md#33-architecture-rules-core)
