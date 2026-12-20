# DonationHub

DonationHub is a .NET 10 ASP.NET Core Web API for Tawjeh Academy’s .NET Level 2, Round 2. The solution contains four Clean Architecture projects and a separate xUnit project.

## What's new in Sprint 2

- Identity and Categories from Sprint 1 now use CQRS with MediatR. Each use case has a command or query and its own handler under `DonationHub.Application/Features`.
- Campaigns support Admin writes, public bilingual reads, soft deletion and optimistic concurrency. Public responses select one language per request. Create and update responses include both languages.
- FluentValidation runs before handlers. Expected errors use the Result pattern and a shared error catalogue. The API returns RFC 9457 ProblemDetails for errors.
- Request cancellation flows through MediatR to supported I/O operations. An injectable `TimeProvider` supplies UTC time. Unit tests exercise rules, validators, the pipeline and handlers with a fixed clock.

## Prerequisites

- .NET 10 SDK
- SQL Server for running the API
- EF Core CLI 10.0.15 for applying migrations. Install it if needed with `dotnet tool install --global dotnet-ef --version 10.0.15`.

## Restore, build and run unit tests

From the folder containing `DonationHub.slnx`, run the following commands. After package restore, the tests run locally without starting the API or connecting to SQL Server. They require no User Secrets.

```sh
dotnet restore
dotnet build --no-restore
dotnet test --no-build
```

To run only the test project or check the Release configuration, use the following commands.

```sh
dotnet test DonationHub.UnitTests/DonationHub.UnitTests.csproj --no-build
dotnet build -c Release --no-restore
dotnet test -c Release --no-build
```

[`DonationHub.UnitTests`](DonationHub.UnitTests) uses xUnit, Moq `[4.18.4]` and FluentAssertions `[7.0.0]`. Domain tests build campaigns and donations through their public methods. Application tests run real validators, the validation behavior and handlers with mocked repositories, Unit of Work, Identity and clock dependencies. The concurrency tests distinguish a stale input from a save that throws `DbUpdateConcurrencyException`. The HTTP exercise below checks the real database path.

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

## Try Campaigns in Scalar or Postman

Use the development base URL `https://localhost:7107`. Sign in as Admin for writes and use the Bearer authentication field. A missing or invalid token returns 401. A signed-in Donor or CampaignManager receives 403 on campaign writes.

| Method | Path | Access | Success |
|---|---|---|---|
| GET | `/api/v1/campaigns` | Public | 200, active campaigns with a future end date |
| GET | `/api/v1/campaigns/success-stories` | Public | 200, completed campaigns |
| GET | `/api/v1/campaigns/{id}` | Public | 200, details including `rowVersion`, `progressPercent` and `daysLeft` |
| POST | `/api/v1/campaigns` | Admin | 201, campaign ID, bilingual text and a `Location` header |
| PUT | `/api/v1/campaigns/{id}` | Admin | 200, updated bilingual data and a new `rowVersion` |
| DELETE | `/api/v1/campaigns/{id}` | Admin | 204, empty body |

### Create a campaign and check both languages

1. Copy an ID from `GET /api/v1/categories`. Replace the category placeholder below and choose a future UTC end date. Send the body as JSON to `POST /api/v1/campaigns`.

```json
{
  "titleAr": "مكتبة المدرسة",
  "titleEn": "School library",
  "descriptionAr": "شراء كتب للطلاب",
  "descriptionEn": "Buy books for students",
  "goalAmount": 5000,
  "endDate": "2030-12-31T18:00:00Z",
  "categoryId": "<category-guid>"
}
```

2. Follow the returned `Location` with GET. A new campaign has `status` equal to `Active`, zero raised and zero progress. A partial remaining day counts as a full day. Days left stop at zero and progress stops at 100%.
3. In the request headers in Scalar or Postman, set `Accept-Language` to `ar` and send the GET again. Expect `title` to be `مكتبة المدرسة` and `description` to be `شراء كتب للطلاب`. Change the header to `en`, omit it or try `fr` to get the English fields. The same selection applies to both list routes. A new database can return an empty list of success stories.

### Reproduce a stale edit

1. Copy the Base64 `rowVersion` from the details GET. Open two PUT requests for the same campaign ID. Use all seven fields from the original POST body in both requests and add `"rowVersion": "<value-from-get>"` to each JSON object. Keep both copies of the original version.
2. Change `titleEn` to `School library A` in the first request and `School library B` in the second. Send A. Expect 200 and a different version.
3. Send B with the **original** version. Expect 409 ProblemDetails with `code` equal to `Campaign.ConcurrencyConflict`. A fresh GET should show A. Review the latest data before retrying with its new version.
4. To check soft deletion, DELETE that test campaign and repeat the GET. Expect 204 followed by 404 with `Campaign.NotFound`. The row remains stored and its category remains protected from deletion.

### Check error responses

Try sending a zero goal for validation (400, `Validation.Failed`), a past end date for a business rule (422, `Campaign.EndDateInPast`), or an unknown category ID (404, `Category.NotFound`). Check `application/problem+json` for `type`, `title`, `status`, `code` and `traceId`. Validation failures also include field-level `errors`.

## Mandatory Sprint 2 Task 5 Regression Tests

For both `POST /api/v1/auth/register` and Admin-authorized `POST /api/v1/admin/staff`, submit otherwise valid data with a unique email and verify each case returns HTTP 400 with `Validation.Failed` and persists no account.

- Set `preferredLanguage` to an explicit empty string.
- Supply an email address longer than the 256-character storage limit.

## Design Decisions

**Commands and queries.** Controllers bind HTTP input, check claims where needed, dispatch through MediatR and map results. A command changes state. A query builds a response. Separate handlers add files, but each use case can be tested without a running web host.

**Writes.** The Generic Repository stages inserts and removals and loads tracked entities for changes. Domain methods enforce rules before `IUnitOfWork.CompleteAsync` saves through the shared `AppDbContext`. This gives a command one place to commit pending changes. Identity operations use dedicated service abstractions for account and credential handling.

**Reads.** Category and campaign queries use the context through `IApplicationDbContext`. EF Core can filter and project directly to DTOs with `Select`. `AsNoTracking()` avoids the cost of tracking read-only entities. This ties those queries to EF Core's query API and avoids loading whole aggregates or adding a repository method for every response shape. See [SRS §3.3, rule 5](https://github.com/fares-ma/.NET-Level-2-RoadMap/blob/Fares-Dev/resources/SRS-DonationHub.md#33-architecture-rules-core).

**Validation and failures.** MediatR's `ValidationBehavior` runs registered validators before the handler and combines errors by field. Invalid input returns `Validation.Failed` immediately. Domain rules such as the minimum goal after funds have been raised stay in the entity. `Result` and `Result<T>` make expected failures explicit, so callers must check for failure before accessing a value. The [error catalogue](DonationHub.Domain/Common/Errors.cs) and [HTTP mapping](DonationHub.Api/Extensions/ErrorExtensions.cs) keep codes and status choices consistent. The global `IExceptionHandler` logs unexpected exceptions with the trace ID and returns a generic 500. Status code pages supply bodies for otherwise empty HTTP errors.

**Concurrent writes and deletion.** SQL Server generates an eight-byte `RowVersion`. PUT checks the supplied bytes against the loaded entity, then sets the original EF value so a write racing the save is also detected. Both conflicts return 409. This avoids holding a lock while an Admin edits, at the cost of reloading stale edits. The save interceptor turns campaign removal into a timestamped soft delete. A global query filter hides the row while preserving relationships. The category deletion guard explicitly checks even hidden campaigns.

**Cancellation and time.** The request token flows from the controller through MediatR to repositories and supported EF Core calls. Identity calls without token parameters have cancellation checks around them. Cancellation can stop remaining work but cannot undo a committed write. Handlers obtain UTC time from `TimeProvider` and pass it into the domain, so tests can check date boundaries without sleeping.

**Version choices.** The sprint pins MediatR `[12.5.0]`, Moq `[4.18.4]` and FluentAssertions `[7.0.0]` to keep restores reproducible and avoid changes in licensing or tooling in later releases.
