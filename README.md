# Crypto Tax Helper

Crypto tax-reporting tool: upload a supported broker CSV, calculate FIFO cost basis, and download a ZIP containing PDF reports per cryptocurrency. The report is informational and is not tax advice; verify results against the source data and current Finnish Tax Administration guidance.

## Current status

- **Backend:** ASP.NET Core Minimal API targeting .NET 10.
- **Supported broker:** Coinmotion CSV (`coinmotion`). A Binance entry exists in the frontend configuration but is not implemented and must not be selected as a working broker.
- **Frontend:** React, TypeScript, and Vite, with Finnish and English UI translations.
- **Storage:** Generated ZIPs are held in process memory and removed after download. This is suitable for local development, not yet a production deployment design.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Node.js 24+ and npm

The backend targets `net10.0`; install a matching SDK before running backend commands. The frontend is independently buildable with Node/npm.

## Setup and validation

From the repository root:

```bash
cd backend
dotnet restore
dotnet build
dotnet test

cd ../frontend
npm ci
npm run lint
npm run build
```

The same backend test and frontend lint/build checks run in `.github/workflows/ci.yml` on pull requests targeting `main` and pushes to `main`.

`npm ci` may report vulnerabilities in development dependencies. Review `npm audit` output before upgrading dependencies; do not apply automatic fixes without checking the resulting lockfile and build.

## Local development

Start the API and frontend in separate terminals. Set the API URL explicitly because the frontend defaults to port 8000.

```bash
# Terminal 1
cd backend
ASPNETCORE_URLS=http://localhost:8000 dotnet run --project src/CryptoTaxHelper.Api

# Terminal 2
cd frontend
npm run dev -- --host 0.0.0.0
```

Windows PowerShell equivalent for the API URL:

```powershell
# Terminal 1 - API, reachable from other computers
cd backend
$env:ASPNETCORE_URLS = "http://0.0.0.0:8000"
dotnet run --project src/CryptoTaxHelper.Api
```

Open `http://localhost:5173` on the server or `http://<server-lan-ip>:5173` from another computer.

For LAN testing, set `frontend/.env.local` (never commit it):

```text
VITE_API_URL=http://<server-lan-ip>:8000
VITE_OIDC_AUTHORITY=https://your-issuer.example.com
VITE_OIDC_CLIENT_ID=your-public-spa-client-id
VITE_OIDC_AUDIENCE=your-api-audience
VITE_OIDC_SCOPE=openid profile tax-helper.reports
```

The frontend keeps the PKCE verifier in memory/session storage. Because plain LAN HTTP is not a secure browser context, the development build includes a SHA-256 fallback for PKCE; use HTTPS for anything beyond isolated LAN testing.

### Authentication configuration

The API uses OIDC JWT bearer authentication. Set these deployment environment variables (ASP.NET's `__` separator maps to nested settings):

```text
Authentication__Authority=https://your-issuer.example.com
Authentication__Audience=your-api-audience
Authentication__RequiredScope=tax-helper.reports
Cors__AllowedOrigins__0=http://localhost:5173
Cors__AllowedOrigins__1=http://<server-lan-ip>:5173
```

The SPA uses Authorization Code with PKCE and keeps access tokens in memory. Its public OIDC settings are configured with `VITE_OIDC_AUTHORITY`, `VITE_OIDC_CLIENT_ID`, and optional `VITE_OIDC_SCOPE`; never put a client secret in `VITE_*` variables. The provider must allow the exact redirect URI `http://localhost:5173/` (or the deployed SPA origin). Both report endpoints require the configured scope; reports are owner-scoped and expire after 30 minutes by default. Retention is configurable via `ReportRetention:Ttl` and `ReportRetention:SweepInterval` (`hh:mm:ss`, e.g. env `ReportRetention__Ttl=00:10:00`); expired reports are rejected on download (404) and deleted by a background sweep.
Open the Vite URL shown in the terminal, normally <http://localhost:5173>. For another API address, create a local frontend `.env` (not committed) with `VITE_API_URL=http://localhost:<port>`.

## API

| Method | Path | Description |
| --- | --- | --- |
| `POST` | `/report/generate?year=2024` | Multipart upload with a `file` field. The file name must end in `.csv`. Returns `report_id` and pricing metrics. `year` is optional. |
| `GET` | `/report/download/{reportId}` | Returns `pdf_reports.zip` once. The in-memory report is removed after retrieval. |

### Coinmotion quantity reconciliation

The Coinmotion import preserves the CSV quantity text and source row number. Before FIFO processing, each asset is reconciled using a technical numeric tolerance of `1e-13` crypto units only. A positive deficit above that tolerance returns HTTP 422 with exact available, requested, difference, source row, and timestamp details; no balancing or zero-cost transaction is synthesized, and no report is stored. This tolerance is an implementation policy, not a tax or Vero threshold.

Before uploading, provide the complete export, including purchases, sales, transfers, and fees, and relevant activity from other wallets or exchanges. A reconciliation failure must be investigated before filing; the application does not determine whether a difference is tax-relevant.

The API currently permits the local frontend origin `http://localhost:5173` through CORS. Uploads are limited to `HttpLimits:Upload:MaxBytes` (default 10 MiB; oversize returns `413` with `code: upload_too_large`). `POST /report/generate` and `GET /report/download/{id}` are rate limited per client IP with a fixed window (`HttpLimits:RateLimits`, default 20 and 60 requests per 60 s; exceeding returns `429` with `code: rate_limited` and `Retry-After`). The rate limiter keys on the socket address; behind a reverse proxy all clients share the proxy's address until forwarded headers are configured. It has no production deployment manifest; do not expose it publicly without addressing the remaining concerns (see `DEVELOPMENT_PLAN.md`).

## Project structure

```text
backend/
├── CryptoTaxHelper.sln
├── src/
│   ├── CryptoTaxHelper.Api/             # Minimal API endpoints and host
│   ├── CryptoTaxHelper.Application/     # Report service, interfaces, models
│   ├── CryptoTaxHelper.Domain/          # FIFO and calculation rules
│   └── CryptoTaxHelper.Infrastructure/  # CSV parser, PDF generator, storage
└── tests/                               # Domain, application, integration tests

frontend/
└── src/
    ├── components/                      # React UI components
    ├── config/                          # Broker registry/configuration
    └── i18n.ts                          # Finnish and English translations
```

## Adding a broker

1. Implement `IBrokerFileParser` under `backend/src/CryptoTaxHelper.Infrastructure/Brokers/<Broker>/`.
2. Register the parser in `DependencyInjection.cs`.
3. Add the broker only when the backend endpoint and parser are ready; update `frontend/src/config/brokerConfigs.ts`.
4. Add Finnish and English translations.
5. Add parser, calculation, and endpoint tests using synthetic CSV fixtures.

## Data and privacy

Uploaded CSVs contain financial information. Do not commit real exports, include them in logs or bug reports, or send them to external services. Generated reports currently exist in server memory until downloaded; production work must define authentication, retention, isolation, HTTPS, rate/size limits, and secret handling before deployment.

See [`DEVELOPMENT_PLAN.md`](DEVELOPMENT_PLAN.md) for the inspection findings and prioritized roadmap. See [`AGENTIC_CODING_PLAN.md`](AGENTIC_CODING_PLAN.md) for the story-to-verified-code workflow and proposed home-server staging design. Repository-specific agent guidance is in [`.github/copilot-instructions.md`](.github/copilot-instructions.md).

## Feedback delivery to operator

`POST /feedback` appends to a JSONL file (`Feedback:Path`). If `Feedback:WebhookUrl` is set (configure via env `Feedback__WebhookUrl`, never commit it), each entry is also forwarded best-effort to that webhook. Only category, message, language and optional contact email are sent; forward failures are logged by exception type only and do not fail the request.
