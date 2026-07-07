# Stagewise — Dziennik projektu

## Co to jest

**Stagewise** to REST API do zarządzania projektami webowymi dla agencji WhiteSlope Studio.
Agencja zakłada projekt dla klienta, odhacza wymagania, dodaje notatki do każdego etapu,
a klient może podejrzeć postęp przez publiczny link bez logowania.

Projekt budowany jako portfolio

**Autor:** Patryk Kulesza  
**Stack:** ASP.NET Core 9 · EF Core 9 · SQLite · JWT · Swagger  
**Architektura:** Clean Architecture (3 warstwy)

---

## Architektura — 3 warstwy

```
Stagewise.Domain          ← czyste klasy danych, zero frameworków
Stagewise.Infrastructure  ← baza danych (EF Core + SQLite)
Stagewise.API             ← HTTP, kontrolery, JWT, Swagger
```

Zależności idą tylko w jedną stronę: `API → Infrastructure → Domain`.
Domain nie wie że istnieje baza danych. Infrastructure nie wie że istnieje HTTP.

**Analogia Python:** Domain = modele Pydantic, Infrastructure = SQLAlchemy, API = FastAPI routery.

---

## Mapa plików

### Stagewise.Domain
| Plik | Co robi |
|------|---------|
| `Enums/ProjectStage.cs` | Enum etapów: Briefing/Design/Implementation/Testing/Deployment/Maintenance |
| `Entities/User.cs` | Konto agencji — imię, email, hash hasła, lista projektów |
| `Entities/Project.cs` | Projekt klienta — nazwa, klient, link do strony, etap, shareToken (publiczny link) |
| `Entities/Requirement.cs` | Jedno wymaganie — opis + IsCompleted (checkbox) |
| `Entities/StageNote.cs` | Notatka przypisana do konkretnego etapu |

### Stagewise.Infrastructure
| Plik | Co robi |
|------|---------|
| `Data/AppDbContext.cs` | "Brama do bazy" — definiuje tabele, relacje, kaskadowe usuwanie. Jak SQLAlchemy Session. |

### Stagewise.API
| Plik | Co robi |
|------|---------|
| `appsettings.json` | Konfiguracja: sekret JWT, connection string do SQLite |
| `Program.cs` | Bootstrap aplikacji — rejestruje DbContext, JWT, Swagger, CORS, auto-tworzy bazę |
| `Services/JwtService.cs` | Generuje token JWT po zalogowaniu (zawiera Id i Email usera) |
| `DTOs/Dtos.cs` | Data Transfer Objects — kształty danych przyjmowanych i zwracanych przez API |
| `Controllers/AuthController.cs` | POST /api/auth/register, POST /api/auth/login |
| `Controllers/ProjectsController.cs` | CRUD projektów + PATCH /stage (zmiana etapu) |
| `Controllers/RequirementsController.cs` | Lista wymagań, dodawanie, toggle odhaczenia, usuwanie |
| `Controllers/StageNotesController.cs` | Notatki per etap — dodawanie, listowanie, usuwanie |
| `Controllers/PublicController.cs` | GET /api/public/{shareToken} — bez auth, dla klienta |

---

## Endpointy API

### Auth (bez tokena)
```
POST /api/auth/register   { name, email, password }  → { token, name, email }
POST /api/auth/login      { email, password }         → { token, name, email }
```

### Projects (wymaga Bearer token)
```
GET    /api/projects                → lista projektów zalogowanego usera
GET    /api/projects/{id}           → jeden projekt z notatkami
POST   /api/projects               → nowy projekt
PUT    /api/projects/{id}           → edycja projektu
PATCH  /api/projects/{id}/stage     → zmiana etapu { stage: 0-5 }
DELETE /api/projects/{id}           → usunięcie projektu
```

### Requirements (wymaga Bearer token)
```
GET    /api/projects/{projectId}/requirements           → lista wymagań
POST   /api/projects/{projectId}/requirements           → dodaj wymaganie
PATCH  /api/projects/{projectId}/requirements/{id}/complete  → toggle odhaczenia
DELETE /api/projects/{projectId}/requirements/{id}      → usuń wymaganie
```

### StageNotes (wymaga Bearer token)
```
GET    /api/projects/{projectId}/notes      → lista notatek
POST   /api/projects/{projectId}/notes      → dodaj notatkę { content, stage: 0-5 }
DELETE /api/projects/{projectId}/notes/{id} → usuń notatkę
```

### Public (bez tokena)
```
GET /api/public/{shareToken}  → widok projektu dla klienta (bez danych wrażliwych)
```

### Stage enum
```
0 = Briefing
1 = Design
2 = Implementation
3 = Testing
4 = Deployment
5 = Maintenance
```

---

## Kluczowe koncepty C# — wyjaśnienia dla Patryka

### Dependency Injection
```csharp
public class ProjectsController : ControllerBase
{
    private readonly AppDbContext _db;
    public ProjectsController(AppDbContext db) => _db = db;
}
```
ASP.NET Core sam tworzy i wstrzykuje `AppDbContext` do kontrolera.
Jak `@Depends()` w FastAPI. Nigdy nie piszesz `new AppDbContext()`.

### [Authorize] i JWT
```csharp
[Authorize]  // wymaga nagłówka: Authorization: Bearer eyJhbGc...
public class ProjectsController : ControllerBase
{
    private int UserId => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
}
```
Token JWT zawiera zakodowane dane usera. `User.FindFirst()` wyciąga je bez zapytania do bazy.

### async/await + EF Core
```csharp
var projects = await _db.Projects
    .Include(p => p.Requirements)   // JOIN z Requirements
    .Where(p => p.UserId == UserId) // WHERE UserId = ?
    .ToListAsync();                 // SELECT i zwróć listę
```
Każde `.Include()` to JOIN, `.Where()` to WHERE, `.ToListAsync()` wykonuje zapytanie.

### DTOs vs Encje
Nigdy nie zwracamy encji bezpośrednio — bo `User` ma `PasswordHash`.
DTO to "widok publiczny" — tylko te pola które klient powinien zobaczyć.

### record (C# 9+)
```csharp
public record LoginRequest(string Email, string Password);
// zamiast:
public class LoginRequest { public string Email { get; set; } public string Password { get; set; } }
```
Skrót do prostych klas przechowujących dane.

---

## Co zrobione

- [x] Struktura projektu (solution + 3 projekty)
- [x] Domain layer — wszystkie encje i enum
- [x] Infrastructure — AppDbContext z relacjami
- [x] API — JWT auth (register/login)
- [x] API — CRUD projektów
- [x] API — wymagania z togglem
- [x] API — notatki per etap
- [x] API — publiczny endpoint dla klienta
- [x] Swagger UI działa na localhost:5159/swagger
- [x] Baza SQLite tworzy się automatycznie przy starcie

## Co do zrobienia

- [ ] Testy jednostkowe (xUnit) — przynajmniej dla AuthController i ProjectsController
- [ ] Dockerfile + docker-compose
- [ ] README.md w root projektu (dla GitHub)
- [ ] Deploy na Render.com
- [ ] Wrzucić na GitHub jako publiczne repo

---

## Jak uruchomić

```bash
cd Stagewise.API
dotnet run
# → http://localhost:5159/swagger
```

Baza SQLite tworzy się automatycznie w pliku `stagewise.db` przy pierwszym starcie.
Do testowania: zarejestruj się przez Swagger, skopiuj token, kliknij Authorize, wklej `Bearer {token}`.

---

## Kontekst osobisty

Patryk Kulesza — student informatyki UWB Białystok (licencjat → magisterium IX 2026).
Współzałożyciel WhiteSlope Studio. Buduje EasyLesson.app (Next.js/FastAPI/PostgreSQL).
Złożył aplikację do Fellowmind na Dynamics 365 Intern Developer.
Ten projekt jest przygotowaniem pod rozmowę kwalifikacyjną i portfolio na GitHub.

Patryk zna: C# (Unity), Python/FastAPI, TypeScript/Next.js, PostgreSQL, Docker.
Stagewise to jego pierwszy projekt w ASP.NET Core.
