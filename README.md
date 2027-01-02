# CareNotes

CareNotes turns home care visit notes into structured care records, so the office and family can see them the same day, with risks and delays flagged.

Carers in home care still write in a paper record book kept in each client's home. Rotas and call scheduling already live in the care company's rota app, but the care record does not: the office only learns about a fall, a missed meal or a delay when someone phones. CareNotes fixes that part.

> All clients and data in this project are invented. No real personal or health data is used.

## Features (MVP)

- Sign in with roles: Carer, Coordinator, Family (Keycloak, OAuth2/OIDC)
- Care note per visit, turned by an AI service into a structured record (meds, meals, personal care, mood, risks)
- "Running late" button that tells the office and family the new arrival time
- Coordinator dashboard: risk flags, delay alerts, missing-note alerts, 30-day trends per client
- Family view with a short daily summary
- Audit log of who wrote, viewed or changed a record

## Tech stack

| Part | Technology |
| --- | --- |
| Front end | React, TypeScript, Vite, TanStack Query |
| API | ASP.NET Core 10, Entity Framework Core, SignalR |
| Database | PostgreSQL 16 |
| Login | Keycloak 26 (OAuth2 / OpenID Connect) |
| AI service | Python, FastAPI, Ollama (local LLM) |
| Tests | xUnit, Playwright |
| DevOps | Docker Compose, GitHub Actions, Nginx, Ubuntu 24.04 |

## Repository layout

```
carenotes/
  web/      React + TypeScript front end
  api/      ASP.NET Core 10 Web API
  ai/       Python FastAPI service (note -> care record)
  infra/    Deployment scripts (deploy, backup, healthcheck), Nginx config
  docker-compose.yml   Local PostgreSQL + Keycloak
```

## Run locally

1. Copy `.env.example` to `.env` and change the passwords.
2. Start the database and Keycloak: `docker compose up -d`
3. Keycloak admin: http://localhost:8080 (user and password from `.env`)
4. Front end: `cd web && npm install && npm run dev` (http://localhost:5173)
5. API: `cd api && dotnet run`
6. Sign in as `mary` (carer) or `claire` (coordinator) with the `DEMO_PASSWORD` from `.env`

## How I used GitHub Copilot

To be filled in as the project is built: where Copilot saved time, and where its suggestions had to be corrected.
