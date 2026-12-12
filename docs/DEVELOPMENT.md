# Development guide

This guide covers local setup, configuration, testing, and the API. The application is a prototype; these instructions do not establish that it is safe for production deployment.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Node.js 24+ and npm
- An OpenID Connect (OIDC) provider for signing in through the frontend

The frontend can be built independently. Without OIDC configuration, the welcome page is available but its login button is disabled.

## Install and validate

From the repository root:

```bash
cd backend
dotnet restore
dotnet build
dotnet test

cd ../frontend
npm ci
npm run lint
npm test
npm run build
```

For browser tests, install Playwright's Chromium and run:

```bash
cd frontend
npx playwright install chromium
npm run test:e2e
```

The GitHub Actions workflow runs backend restore/build/tests, frontend lint/unit tests/build, and Playwright tests on pushes and pull requests targeting `main`. `npm ci` may report development-dependency vulnerabilities; review them before changing dependencies.

## Run locally

Start the API and frontend in separate terminals:

```bash
# Terminal 1: API
cd backend
ASPNETCORE_URLS=http://localhost:8000 dotnet run --project src/CryptoTaxHelper.Api

# Terminal 2: frontend
cd frontend
npm run dev
```

PowerShell equivalent for the API:

```powershell
cd backend
$env:ASPNETCORE_URLS = "http://localhost:8000"
dotnet run --project src/CryptoTaxHelper.Api
```

Open the Vite URL shown in the terminal, normally `http://localhost:5173`. The frontend defaults to the API at `http://localhost:8000`; override it with `VITE_API_URL` if needed.

### OIDC configuration

Set public frontend values in `frontend/.env.local` (do not commit it):

```text
VITE_API_URL=http://localhost:8000
VITE_OIDC_AUTHORITY=https://your-issuer.example.com
VITE_OIDC_CLIENT_ID=your-public-spa-client-id
VITE_OIDC_AUDIENCE=your-api-audience
VITE_OIDC_SCOPE=openid profile tax-helper.reports
```

Configure the API using environment variables:

```text
Authentication__Authority=https://your-issuer.example.com
Authentication__Audience=your-api-audience
Authentication__RequiredScope=tax-helper.reports
Cors__AllowedOrigins__0=http://localhost:5173
```

The SPA uses Authorization Code with PKCE and keeps access tokens in memory. Configure the provider to allow the exact redirect URI, such as `http://localhost:5173/`. Do not put a client secret in `VITE_*` variables.

**Current API behavior:** The report endpoints permit anonymous requests. Reports created by authenticated users are associated with the authenticated subject; anonymous reports are accessible to anyone holding their report ID. Although a scope-based authorization policy is configured, it is not applied to these endpoints. Do not assume that sign-in is required at the API boundary.

### LAN testing

For isolated LAN testing, bind the API and Vite to an appropriate interface, configure `VITE_API_URL` with the host's LAN address, add the frontend origin to `Cors__AllowedOrigins`, and register the exact redirect URI with the OIDC provider. For example, Vite can be started with `npm run dev -- --host 0.0.0.0`. The development build includes a SHA-256 fallback for PKCE on plain LAN HTTP; use HTTPS beyond isolated LAN testing. Binding to a LAN exposes the service to other devices on that network.

## API

| Method | Path | Description |
| --- | --- | --- |
| `POST` | `/report/generate?year=2024` | Multipart upload with a `file` field. The file must be a non-empty CSV. Returns a `report_id` and pricing metrics; `year` is optional. |
| `GET` | `/report/download/{reportId}` | Downloads `pdf_reports.zip` once, if available and accessible to the requester. |
| `POST` | `/feedback` | Accepts a feedback category, message, language, and optional contact email. |

Coinmotion quantities are reconciled before FIFO processing using a technical tolerance of `1e-13` crypto units. A deficit above that tolerance returns HTTP 422 with available, requested, difference, source row, and timestamp details. No balancing transaction is synthesized and no report is stored. The tolerance is an implementation policy, not a tax threshold. Use complete exports, including relevant purchases, sales, transfers, and fees, and investigate any reconciliation failure before filing.

Reports are held in process memory, consumed on download, and expire after 30 minutes by default. Configure retention with `ReportRetention:Ttl` and `ReportRetention:SweepInterval` (`hh:mm:ss`, or environment variables such as `ReportRetention__Ttl=00:10:00`).

The default upload limit is 10 MiB. Fixed-window rate limits apply per client IP: 20 report generations and 60 downloads per 60 seconds, and 5 feedback submissions per hour. The limiter uses the socket address, so clients behind a reverse proxy share the proxy's limit until forwarded headers are configured. Limits are configurable under `HttpLimits`.

Feedback is appended to the JSONL file configured by `Feedback:Path`. If `Feedback:WebhookUrl` is set (for example via `Feedback__WebhookUrl`), entries are also forwarded best-effort. Only category, message, language, and optional contact email are forwarded. Do not commit webhook URLs.

## Adding a broker

1. Implement `IBrokerFileParser` under `backend/src/CryptoTaxHelper.Infrastructure/Brokers/<Broker>/`.
2. Register the parser in `DependencyInjection.cs`.
3. Add the broker to `frontend/src/config/brokerConfigs.ts` only when the backend endpoint and parser are ready.
4. Add Finnish and English translations in `frontend/src/i18n.ts`.
5. Add parser, calculation, and endpoint tests using synthetic CSV fixtures.

## Data and deployment

Do not commit real transaction exports or generated reports, include them in logs or bug reports, or send them to external services. Configuration may contain secrets; use local environment files or deployment secret management instead of committing values.

In-memory storage, anonymous report access, HTTPS, authentication and authorization, CORS, retention, rate limiting behind proxies, and secret handling all require careful assessment before deployment. Review the current implementation rather than assuming these development defaults are production-safe.
