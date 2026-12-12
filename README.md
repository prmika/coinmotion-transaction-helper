# Crypto Tax Helper

A full-stack prototype that turns cryptocurrency transaction exports into capital-gains reports. It combines a React interface with a .NET API to process Coinmotion CSV files, calculate cost basis using FIFO, and generate downloadable PDF reports.

> **Project status:** Prototype and portfolio project, not a production-ready tax service. Reports are informational, may contain errors, and are not tax advice. Verify all results against the source data and current tax guidance.

## What it does

- Imports Coinmotion transaction history and normalizes it for processing.
- Tracks purchase lots using FIFO and compares actual acquisition costs with assumed acquisition costs.
- Checks whether the transaction history contains enough inventory before producing a report.
- Generates a ZIP containing PDF reports by cryptocurrency, optionally filtered by year.
- Provides a Finnish and English interface with a guided upload workflow.

Coinmotion is the currently supported broker. Binance is a configuration placeholder, not a working integration.

## Screenshots

The interface shown below is the actual frontend. The upload view uses a mocked sign-in; no real account, transaction data, or report was used.

| Welcome page | Guided CSV upload |
| --- | --- |
| ![English welcome page showing the report workflow and supported broker](docs/images/welcome.png) | ![Coinmotion CSV upload dialog with year selection](docs/images/upload.png) |

## How it works

```text
Coinmotion CSV → validation and normalization → inventory reconciliation
               → FIFO cost-basis calculation → PDF reports → ZIP download
```

The backend follows a layered architecture:

| Layer | Responsibility |
| --- | --- |
| **Domain** | FIFO purchase lots and cost-basis calculation |
| **Application** | Report processing, models, and interfaces |
| **Infrastructure** | Coinmotion parser, QuestPDF generation, and report storage |
| **API** | ASP.NET Core endpoints and request handling |
| **Frontend** | React interface, authentication flow, and upload experience |

## Technology

- **Backend:** C#, .NET 10, ASP.NET Core Minimal APIs, QuestPDF
- **Frontend:** React, TypeScript, Vite
- **Testing:** .NET unit and integration tests, Node.js unit tests, Playwright browser tests
- **Automation:** GitHub Actions for backend and frontend checks

## Privacy and limitations

Transaction exports can contain sensitive financial information. Generated reports are stored in server memory and removed after download or expiry (30 minutes by default). Anonymous reports can be downloaded using their report ID; authenticated reports are associated with an owner. Upload limits and rate limits are implemented, but deployment, access control, retention, and other security concerns need further review before public use.

The project does not submit tax returns or replace professional advice. A complete transaction history is needed for meaningful results.

## Explore the project

- [Local setup, configuration, API, and testing](docs/DEVELOPMENT.md)
- [Cost calculation notes](COST_CALCULATION.md)
- [Backend source](backend/src/) and [frontend source](frontend/src/)
