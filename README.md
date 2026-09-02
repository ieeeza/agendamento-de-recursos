# Resource Scheduler

Resource Scheduler is a full-stack application for managing shared rooms, notebooks, and other equipment. It combines reservation workflows with resource availability, user access controls, operational alerts, automated email notifications, and administrative tools.

The project is designed for teams, community spaces, educational environments, and other groups that need one place to coordinate shared resources without tying the software to a specific organization.

## Key features

- Account registration, email verification, login challenges, password reset, and session recovery
- JWT authentication with access and refresh tokens stored in cookies
- Refresh-token hashing, rotation, revocation, and logout
- Room reservations with time-conflict validation and optional audiovisual support
- Notebook reservations for a time window or a multi-day period
- Booking of other configurable devices and equipment
- Waiting-list-style booking interests for rooms and notebooks
- Resource availability and activation controls
- Blocked-date management with automatic cancellation notifications
- Application alerts and administrative announcements
- Administrative users, functions, assignments, and room-level permissions
- Daily email reports and automatic cleanup of expired bookings and tokens through Hangfire
- Optional Telegram bot for authentication and room/notebook booking flows

## Screenshots

Screenshots will be added after the public demo environment is configured. Before adding images, verify that they contain only fictional accounts, resources, and booking data.

<!-- Suggested files:
docs/screenshots/login.png
docs/screenshots/dashboard.png
docs/screenshots/resource-booking.png
docs/screenshots/administration.png
-->

## Architecture

```mermaid
flowchart TD
    Web[Next.js static web client]
    Bot[Telegram bot worker]
    API[ASP.NET Core REST API]
    Services[Application services and validators]
    EF[Entity Framework Core]
    DB[(SQL Server)]
    Jobs[Hangfire server]
    SMTP[SMTP server]

    Web -->|HTTPS / JSON| API
    Bot -->|HTTPS / JSON| API
    API --> Services
    Services --> EF
    EF --> DB
    API --> Jobs
    Jobs --> DB
    Services --> SMTP
    Jobs --> SMTP
```

The API uses controllers, services, repositories, DTOs, FluentValidation validators, domain helpers, dependency injection, and centralized exception middleware. The Next.js application uses the App Router, React Query hooks, a typed API layer, client-side validation, and a shared user context. The Telegram worker consumes the same REST API rather than accessing the database directly.

## Technology stack

### Frontend

- Next.js 16 with static export
- React 19
- TypeScript 5
- Tailwind CSS 4
- TanStack React Query
- Jest and Testing Library

### Backend

- C# and ASP.NET Core on .NET 10
- Entity Framework Core 10
- SQL Server
- FluentValidation
- BCrypt password hashing
- JWT bearer authentication
- Hangfire with SQL Server storage
- MailKit SMTP client
- Swagger/OpenAPI through Swashbuckle
- In-memory IP rate limiting

### Telegram bot

- .NET 9 worker application
- Telegram.Bot
- Typed `HttpClient` integration with the API

### Continuous integration

- GitHub Actions builds both .NET applications and runs frontend lint, tests, and build

## Repository structure

```text
/
├── .github/workflows/ci.yml       # Portable CI checks
├── backend/authAPI/               # ASP.NET Core REST API and EF Core migrations
├── frontend/my-app/               # Next.js web client
├── telegram_bot/                  # Optional Telegram worker
├── .env.example                   # Environment-variable reference
└── README.md
```

## Prerequisites

- .NET SDK 10 for the API
- .NET SDK 9 for the Telegram bot
- Node.js 20 or newer and npm
- SQL Server 2019 or newer, SQL Server Developer, or another compatible SQL Server instance
- An SMTP account if email-based flows will be exercised
- A Telegram bot token only when running the optional bot

The repository does not currently include Docker or Docker Compose files.

## Getting started

```bash
git clone <repository-url>
cd Agendamentos-de-recursos-sistema
```

### Backend configuration

Copy the safe development template and replace every placeholder locally:

```bash
cp backend/authAPI/appsettings.Development.example.json backend/authAPI/appsettings.Development.json
```

`appsettings.Development.json` is intentionally ignored by Git. ASP.NET Core environment variables can be used instead; nested keys use double underscores, as shown in [`.env.example`](.env.example). The example `.env` file is a reference and is not loaded automatically by the application.

### Frontend configuration

```bash
cp frontend/my-app/.env.example frontend/my-app/.env.local
```

Set `NEXT_PUBLIC_API_BASE_URL` to the externally reachable API origin when frontend and API use different origins. Leave it empty for a same-origin deployment. Leave `NEXT_PUBLIC_ALLOWED_EMAIL_DOMAIN` empty to accept any valid email address, or set it to a domain when a deployment intentionally requires one.

### Telegram bot configuration

The bot is optional. Configure it with environment variables:

```text
Telegram__BotToken=<your-token>
AgendamentosApi__BaseUrl=http://localhost:5000
```

Do not commit a real bot token.

## Environment variables

| Variable | Purpose | Required |
| --- | --- | --- |
| `ConnectionStrings__DefaultConnection` | SQL Server connection used by EF Core and Hangfire | Yes |
| `Jwt__Key` | Long random key used to sign JWTs | Yes |
| `Jwt__Issuer` | Expected JWT issuer | Yes |
| `Jwt__Audience` | Expected JWT audience | Yes |
| `Application__FrontendUrl` | Public frontend URL used by verification and reset redirects | Yes |
| `Application__ApiPublicUrl` | Public API URL embedded in email links | Yes |
| `Application__CorsAllowedOrigins__0` | First allowed browser origin; add numbered entries for more origins | Yes |
| `Application__KnownProxies__0` | Trusted reverse-proxy IP allowed to supply forwarded client information | For remote reverse proxies |
| `Application__AllowedEmailDomain` | Optional registration/login domain restriction | No |
| `Application__Reporting__AudioSupportRoomName` | Room included in the audiovisual-support report | For that report |
| `Application__Reporting__AudioSupportRoleName` | Function whose members receive audiovisual reports | For that report |
| `Application__Reporting__LabRoomName` | Configurable monitored room/resource | For that report |
| `Application__Reporting__LabRoleName` | Function whose members receive monitored-resource reports | For that report |
| `Cookies__AutoLoginDomain` | Optional shared cookie domain for split frontend/API subdomains | No |
| `Email__DeliveryMethod` | `Smtp` for real delivery or `PickupDirectory` for local `.eml` files | For email flows |
| `Email__PickupDirectory` | Directory used when delivery method is `PickupDirectory` | For local email flows |
| `Email__Host` | SMTP host | For email flows |
| `Email__Port` | SMTP port | For email flows |
| `Email__Address` | SMTP account and sender address | For email flows |
| `Email__Password` | SMTP password or app password | For email flows |
| `NEXT_PUBLIC_API_BASE_URL` | API origin compiled into the static frontend; empty uses same-origin | Only for split-origin deployments |
| `NEXT_PUBLIC_ALLOWED_EMAIL_DOMAIN` | Optional client-side email-domain restriction matching the API | No |
| `Telegram__BotToken` | Telegram bot token | For the bot |
| `AgendamentosApi__BaseUrl` | API base URL consumed by the bot | For the bot |

## Database and migrations

The API uses one SQL Server database for application data and Hangfire storage. Existing EF Core migrations create users, resources, bookings, blocked dates, alerts, functions and permissions, refresh tokens, verification tokens, and device records. No production-derived seed data is included.

```bash
cd backend/authAPI
dotnet tool restore
dotnet ef database update
```

Run migrations only after `ConnectionStrings__DefaultConnection` or the local development settings file has been configured.

## Running the backend

```bash
cd backend/authAPI
dotnet restore
dotnet run
```

Development builds expose Swagger UI at `/swagger` and the Hangfire dashboard at `/hangfire`. The default development profile listens at `http://localhost:5000` and `https://localhost:5001`.

Development uses real SMTP when `Email:DeliveryMethod=Smtp`; configure the host, port, sender address and app password in the ignored `appsettings.Development.json`. For offline testing only, set the method to `PickupDirectory`; generated messages will then be written to `backend/authAPI/App_Data/emails`.

## Running the frontend

```bash
cd frontend/my-app
npm ci
npm run dev
```

The development server is normally available at `http://localhost:3000`. The production script creates a static export in `frontend/my-app/out`:

```bash
npm run build
npm start
```

## Running the Telegram bot

```bash
cd telegram_bot
dotnet restore
dotnet run
```

The bot currently supports authentication, listing personal bookings, and guided room/notebook booking flows. It requires the API to be running and reachable.

## Authentication and authorization

The API issues a short-lived JWT access token and a cryptographically random refresh token after successful authentication. Access and refresh tokens are stored in `HttpOnly` cookies; secure cookies are enabled outside development. Refresh tokens are stored as SHA-256 hashes, rotated on refresh, and revoked on logout.

Passwords are hashed with BCrypt. Email verification, password reset, and additional login verification use purpose-specific, expiring tokens. Protected controllers use ASP.NET Core authorization, while administrative access and resource permissions are enforced by application services using the user administrator flag, assigned functions, and room permission records.

Browser-origin protection combines an explicit CORS allowlist with origin/referer validation for unsafe API methods. Configure the same public origins in `Application__CorsAllowedOrigins` for each environment.

## Background jobs

Hangfire uses the application SQL Server connection and registers three daily jobs at 07:00 in the `America/Sao_Paulo` time zone:

- Send notebook, audiovisual-support, and configurable monitored-resource reports
- Inactivate completed room, notebook, and device bookings and expire booking interests
- Revoke and delete expired verification/login tokens

The report room and recipient-function names are configuration values so deployments are not tied to a specific organizational structure.

## Email flows

SMTP is used for account verification, login codes, password reset, booking confirmations, booking cancellations, and daily operational reports. Templates use neutral Resource Scheduler branding, and all public links are generated from `Application__ApiPublicUrl` and `Application__FrontendUrl`.

## API

Controllers are grouped by functional area, including users, rooms, notebooks, other devices, bookings, booking interests, blocked dates, alerts, functions, permissions, refresh tokens, and health checks. Swagger/OpenAPI is enabled in development and should be used as the source of truth for request and response schemas.

## Tests and quality checks

Backend test projects are not currently present. The commands below still restore and build every .NET project and execute any test projects added later:

```bash
dotnet restore backend/authAPI/authAPI.csproj
dotnet build backend/authAPI/authAPI.csproj --configuration Release
dotnet test backend/authAPI/authAPI.sln --configuration Release

dotnet restore telegram_bot/telegram_bot.csproj
dotnet build telegram_bot/telegram_bot.csproj --configuration Release
```

Frontend checks:

```bash
cd frontend/my-app
npm ci
npm run lint
npm test -- --runInBand
npm run build
```

## Development notes

- Keep controllers focused on HTTP concerns; place business rules in services, validators, and domain helpers.
- Keep database access in repositories and update the EF Core migrations when the persisted model changes.
- Add frontend server calls through the typed API modules and React Query hooks.
- Do not commit local appsettings files, `.env.local`, certificates, publish profiles, or generated build directories.
- Keep frontend and backend email-domain settings aligned when enabling a restriction.

## Roadmap

- Add backend integration and authorization tests
- Add a local container-based SQL Server development profile
- Publish sanitized screenshots and a demo dataset
- Add structured health checks for SQL Server, SMTP, and background processing

## Author

Developed by César Pereira.

## License

No license has been defined for this project yet.
