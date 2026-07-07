# Stagewise

REST API for managing client projects at web agencies. Built to solve a real problem at **WhiteSlope Studio** — replacing messy Messenger threads with a structured project portal.

## What it does

- Agency creates a project for a client (e.g. "Restaurant website for Bella")
- Tracks project stages: **Briefing → Design → Implementation → Testing → Deployment**
- Manages a **requirements checklist** — list of agreed features, each checkable when done
- Adds **stage notes** — updates tied to specific stages (e.g. "Sent mockup for approval" under Design)
- Generates a **public share link** — client views project progress without logging in

## Tech Stack

- **ASP.NET Core 9** — Web API
- **Entity Framework Core 9** — ORM with SQLite
- **JWT Bearer** — authentication
- **Clean Architecture** — Domain / Infrastructure / API layers
- **Swagger UI** — interactive API docs

## Architecture

```
Stagewise.Domain          ← pure C# entities, no framework dependencies
Stagewise.Infrastructure  ← EF Core DbContext, SQLite
Stagewise.API             ← controllers, JWT auth, Swagger, DTOs
```

Dependencies flow one way: `API → Infrastructure → Domain`

## Endpoints

| Method | Route | Auth | Description |
|--------|-------|------|-------------|
| POST | `/api/auth/register` | ❌ | Register agency account |
| POST | `/api/auth/login` | ❌ | Login, get JWT token |
| GET | `/api/projects` | ✅ | List all projects |
| POST | `/api/projects` | ✅ | Create project |
| PATCH | `/api/projects/{id}/stage` | ✅ | Advance project stage |
| POST | `/api/projects/{id}/requirements` | ✅ | Add requirement |
| PATCH | `/api/projects/{id}/requirements/{id}/complete` | ✅ | Toggle requirement done |
| POST | `/api/projects/{id}/notes` | ✅ | Add stage note |
| GET | `/api/public/{shareToken}` | ❌ | Client view (no login needed) |

## Run locally

```bash
cd Stagewise.API
dotnet run
```

Open **http://localhost:5159/swagger** — database is created automatically on first run.

**To test authenticated endpoints:**
1. `POST /api/auth/register` → copy the `token`
2. Click **Authorize** → enter `Bearer {token}`
3. All locked endpoints are now accessible

## Background

Built as a portfolio project while preparing for a Microsoft Dynamics 365 Developer internship at Fellowmind. The domain (client management, project lifecycle, checklists) mirrors what Dynamics 365 handles at enterprise scale.

**Author:** Patryk Kulesza — [LinkedIn](https://www.linkedin.com/in/patryk-kulesza-788397354) · [GitHub](https://github.com/PatrykKul)
