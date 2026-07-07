using Stagewise.Domain.Enums;

namespace Stagewise.API.DTOs;

// ── AUTH ──────────────────────────────────────────────────────────────
// Co uzytkownik wysyla przy rejestracji
public record RegisterRequest(string Name, string Email, string Password);

// Co uzytkownik wysyla przy logowaniu
public record LoginRequest(string Email, string Password);

// Co API zwraca po zalogowaniu/rejestracji — token + podstawowe dane
public record AuthResponse(string Token, string Name, string Email);

// ── PROJECTS ──────────────────────────────────────────────────────────
// Tworzenie nowego projektu
public record CreateProjectRequest(string Name, string ClientName, string ClientEmail, string? SiteUrl);

// Edycja istniejacego projektu
public record UpdateProjectRequest(string Name, string ClientName, string ClientEmail, string? SiteUrl);

// Zmiana etapu (np. z Design na Implementation)
public record UpdateStageRequest(ProjectStage Stage);

// Co API zwraca gdy pobierasz projekt
// RequirementsTotal / RequirementsCompleted — liczniki zeby frontend mogl pokazac "3/7 wymagan"
public record ProjectResponse(
    int Id,
    string Name,
    string ClientName,
    string ClientEmail,
    string? SiteUrl,
    string CurrentStage,       // zwracamy stringa "Design", nie liczbe 1
    string ShareToken,         // unikalny token do publicznego linku
    DateTime CreatedAt,
    DateTime UpdatedAt,
    int RequirementsTotal,
    int RequirementsCompleted
);

// ── REQUIREMENTS ──────────────────────────────────────────────────────
// Dodanie nowego wymagania do listy
public record CreateRequirementRequest(string Description);

// Co API zwraca dla jednego wymagania
public record RequirementResponse(int Id, string Description, bool IsCompleted, DateTime CreatedAt);

// ── STAGE NOTES ───────────────────────────────────────────────────────
// Dodanie notatki do konkretnego etapu
public record CreateStageNoteRequest(string Content, ProjectStage Stage);

// Co API zwraca dla jednej notatki
public record StageNoteResponse(int Id, string Content, string Stage, DateTime CreatedAt);

// ── PUBLIC VIEW ───────────────────────────────────────────────────────
// To widzi klient przez publiczny link — bez danych wrazliwych
public record PublicProjectResponse(
    string Name,
    string ClientName,
    string? SiteUrl,
    string CurrentStage,
    List<RequirementResponse> Requirements,
    List<StageNoteResponse> StageNotes
);
