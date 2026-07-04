# Recruitment System — .NET 10 Clean Architecture

A Web API for a recruitment/hiring platform, built as a reference implementation of Clean Architecture in **.NET 10**, with JWT authentication, role-based authorization, and the other technical requirements below.

> **Note on this scaffold:** this was hand-written in an environment without the .NET SDK installed, so it has **not** been compiled with `dotnet build`. The code was written carefully and reviewed line-by-line, but please run `dotnet restore && dotnet build` right away and treat the first build as a checkpoint — NuGet package versions in particular may need small bumps depending on what's current when you restore.

## Technical requirements covered

| Requirement | Where |
|---|---|
| Clean Architecture | `Domain` → `Application` → `Persistence`/`Infrastructure` → `WebApi`, dependencies point inward |
| JWT auth | `Infrastructure/Services/JwtTokenGenerator.cs`, wired in `Infrastructure/DependencyInjection.cs` |
| Role-based auth (Admin, HR, Applicant) | `Domain/Enums/UserRole.cs`, policies `AdminOnly` / `AdminOrHR` / `ApplicantOnly` |
| FluentValidation | One validator per request DTO under each `Features/*` folder |
| Email sender | `Application/Common/Interfaces/IEmailSender.cs` + MailKit implementation in `Infrastructure/Services/EmailSender.cs` |
| EF Core, entity configs from assembly | `Persistence/Configurations/*.cs` + `modelBuilder.ApplyConfigurationsFromAssembly(...)` in `ApplicationDbContext.cs` |
| EF Core Design | `Microsoft.EntityFrameworkCore.Design` package + `DesignTimeDbContextFactory.cs` |
| ASP.NET Web API with controllers | `WebApi/Controllers/*.cs` (no minimal APIs) |
| AutoMapper | `Application/Mappings/MappingProfile.cs` |
| Repository + Unit of Work | `Application/Common/Interfaces/IRepository.cs`, `IUnitOfWork.cs`; implementations in `Persistence/Repositories/` |
| Swagger | Configured in `Program.cs`, with a JWT bearer scheme so you can authorize directly in the UI |
| Serilog | Console + rolling file sink, configured in `Program.cs` |
| Global exception handler | `WebApi/Middleware/GlobalExceptionHandler.cs` using .NET's `IExceptionHandler`, returns RFC 7807 `ProblemDetails` |

## Solution layout

```
RecruitmentSystem.sln
global.json
src/
  Core/
    RecruitmentSystem.Domain/        # Entities, enums, domain exceptions — no dependencies
    RecruitmentSystem.Application/   # DTOs, FluentValidation validators, AutoMapper profile,
                                      # service interfaces + implementations, repository/UoW interfaces
  Infrastructure/
    RecruitmentSystem.Persistence/   # EF Core DbContext, entity configurations, repositories, UoW,
                                      # design-time factory for migrations
    RecruitmentSystem.Infrastructure/# JWT generation, password hashing (BCrypt), email (MailKit),
                                      # current-user service, auth scheme wiring
  Presentation/
    RecruitmentSystem.WebApi/        # Controllers, Program.cs, Swagger, Serilog, global exception handler
```

### Domain model

- **User** — `FirstName`, `LastName`, `Email`, `PasswordHash`, `Role` (`Admin` / `HR` / `Applicant`)
- **JobPosting** — created by an HR/Admin user
- **JobApplication** — submitted by an Applicant against a `JobPosting`, with a `Status` (`Pending`, `UnderReview`, `Shortlisted`, `Rejected`, `Accepted`)
- **RefreshToken** — supports JWT refresh/rotation and revocation

## Getting started

1. **Install the .NET 10 SDK** and restore:
   ```bash
   dotnet restore
   ```

2. **Configure secrets** — don't commit real secrets to `appsettings.json`. For local dev, use `dotnet user-secrets`:
   ```bash
   cd src/Presentation/RecruitmentSystem.WebApi
   dotnet user-secrets set "JwtSettings:Secret" "a-long-random-string-at-least-32-characters"
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "your-connection-string"
   dotnet user-secrets set "EmailSettings:SmtpHost" "smtp.yourprovider.com"
   dotnet user-secrets set "EmailSettings:Username" "your-username"
   dotnet user-secrets set "EmailSettings:Password" "your-password"
   ```

3. **Create the database and apply migrations.** The `Persistence` project targets SQL Server by default (swap the `Microsoft.EntityFrameworkCore.SqlServer` package + `UseSqlServer(...)` calls for PostgreSQL/MySQL/etc. if you prefer):
   ```bash
   dotnet tool install --global dotnet-ef   # if you don't have it already
   dotnet ef migrations add InitialCreate \
     --project src/Infrastructure/RecruitmentSystem.Persistence \
     --startup-project src/Presentation/RecruitmentSystem.WebApi
   dotnet ef database update \
     --project src/Infrastructure/RecruitmentSystem.Persistence \
     --startup-project src/Presentation/RecruitmentSystem.WebApi
   ```

4. **Run the API:**
   ```bash
   dotnet run --project src/Presentation/RecruitmentSystem.WebApi
   ```
   Swagger UI opens automatically at `/swagger` in Development.

## Auth flow

- `POST /api/auth/register` — self-service registration; always creates an **Applicant** account.
- `POST /api/auth/login` — returns an access token + refresh token.
- `POST /api/auth/refresh-token` — rotates the refresh token.
- `POST /api/auth/revoke-token` — logout.
- `POST /api/users` (**Admin only**) — the only way to create `HR` or `Admin` accounts, with an explicit `role` field.

In Swagger, click **Authorize** and paste the raw access token (no `Bearer ` prefix needed — Swashbuckle adds it).

## Role permissions at a glance

| Endpoint | Admin | HR | Applicant |
|---|:---:|:---:|:---:|
| `GET /api/job-postings` | ✅ | ✅ | ✅ |
| `POST/PUT/DELETE /api/job-postings` | ✅ | ✅ | ❌ |
| `POST /api/job-applications` | ❌ | ❌ | ✅ |
| `GET /api/job-applications` | all | all | own only |
| `PATCH /api/job-applications/{id}/status` | ✅ | ✅ | ❌ |
| `GET/POST/DELETE /api/users` | ✅ | ❌ | ❌ |

Changing a job application's status automatically emails the applicant (see `JobApplicationService.UpdateStatusAsync`).

## Things you'll likely want to adjust

- **Database provider**: SQL Server is the default; the `Persistence` project isolates this to one package + a couple of `UseSqlServer` calls.
- **Seeding**: there's no seed data yet — you'll need at least one Admin user to bootstrap the system (insert directly via SQL/migration seed, since registration only creates Applicants).
- **CORS**: currently wide open (`AllowAnyOrigin`) for convenience; lock this down before deploying.
- **NuGet versions**: pinned to versions current as of writing; run `dotnet restore` and `dotnet list package --outdated` to double check.
