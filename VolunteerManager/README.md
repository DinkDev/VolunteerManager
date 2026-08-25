# VolunteerHub

A modern Blazor Server application for managing volunteers and events, built with .NET 8, Entity Framework Core, and SQLite.

---

## Features

- **Volunteers** — Manage name, email, cell phone, and free-text searchable notes
- **Event Series** — Group related events under a named series with organizer and location
- **Events** — Standalone or series-linked events with number, name, date, time, location, and volunteer capacity
- **Assignments** — Assign volunteers to events with roles, statuses (Confirmed / Pending / Declined / No-Show), and notes
- **Dashboard** — Live counts and upcoming event overview
- **Modern UI** — Sidebar navigation, card layout, modal forms, color-coded badges

---

## Tech Stack

| Layer       | Technology                              |
|-------------|-----------------------------------------|
| Framework   | .NET 8 / ASP.NET Core                   |
| UI          | Blazor Server                           |
| ORM         | Entity Framework Core 8                 |
| Database    | SQLite (file: `Data/volunteers.db`)     |
| Fonts       | DM Serif Display + DM Sans (Google)     |
| Icons       | Font Awesome 6 (CDN)                    |

---

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8) (or .NET 9)
- No other dependencies — SQLite is embedded

Verify your SDK:
```bash
dotnet --version   # should be 8.x.x or higher
```

---

## Quick Start

### 1. Clone / extract the project

```bash
cd VolunteerManager
```

### 2. Restore packages

```bash
dotnet restore
```

### 3. Run the application

```bash
dotnet run
```

The app starts at **http://localhost:5100**

The SQLite database (`Data/volunteers.db`) is created automatically on first run via `EnsureCreated()`, and is pre-populated with sample data (1 event series, 3 events, 2 volunteers).

---

## Project Structure

```
VolunteerManager/
├── Data/
│   ├── AppDbContext.cs          # EF Core DbContext + seed data
│   ├── Migrations/              # EF migration files
│   └── volunteers.db            # SQLite database (auto-created)
├── Models/
│   ├── Volunteer.cs             # Volunteer entity
│   ├── EventSeries.cs           # EventSeries entity
│   ├── Event.cs                 # Event entity
│   └── EventAssignment.cs       # Assignment join entity + status enum
├── Pages/
│   ├── Index.razor              # Dashboard
│   ├── Volunteers/Index.razor   # Volunteer CRUD
│   ├── EventSeries/Index.razor  # Series CRUD
│   ├── Events/Index.razor       # Event CRUD (filter by series)
│   └── Assignments/Index.razor  # Assignment CRUD (filter by event/status)
├── Shared/
│   └── MainLayout.razor         # Sidebar navigation layout
├── wwwroot/css/
│   └── app.css                  # Full design system (CSS variables, components)
├── _Imports.razor
├── App.razor
├── Program.cs
└── VolunteerManager.csproj
```

---

## Database Schema

```
Volunteers
  Id | FirstName | LastName | Email (unique) | CellPhone | Notes (TEXT) | CreatedAt | UpdatedAt

EventSeries
  Id | Name | Description | Location | Organizer | IsActive | CreatedAt

Events
  Id | EventSeriesId (FK, nullable) | EventNumber | Name | EventDate
     | StartTime | EndTime | Location | Description | VolunteersNeeded | CreatedAt

EventAssignments
  Id | EventId (FK) | VolunteerId (FK) | Role | Notes | Status | AssignedAt
  UNIQUE(EventId, VolunteerId)
```

### AssignmentStatus enum
| Value | Meaning                  |
|-------|--------------------------|
| 0     | Pending                  |
| 1     | Confirmed (default)      |
| 2     | Declined                 |
| 3     | NoShow                   |

---

## Adding EF Migrations (after model changes)

If you modify any model, regenerate migrations:

```bash
dotnet tool install --global dotnet-ef   # one-time install
dotnet ef migrations add YourMigrationName
dotnet ef database update
```

Or to reset the database entirely, just delete `Data/volunteers.db` and restart the app — `EnsureCreated()` will rebuild it.

---

## Customization Tips

### Change the accent color
Edit `--clr-accent` in `wwwroot/css/app.css`:
```css
--clr-accent: #4F6EF7;   /* change to any hex */
```

### Add more volunteer fields
1. Add the property to `Models/Volunteer.cs`
2. Add a migration: `dotnet ef migrations add AddVolunteerField`
3. Add the `<InputText>` to `Pages/Volunteers/Index.razor`

### Enable full-text search on volunteer notes
SQLite FTS5 can be enabled via raw SQL in a migration:
```sql
CREATE VIRTUAL TABLE Volunteers_fts USING fts5(Notes, content=Volunteers, content_rowid=Id);
```

---

## Screenshots (UI Overview)

| Page        | Features                                              |
|-------------|-------------------------------------------------------|
| Dashboard   | Stat cards, upcoming events, recent volunteers        |
| Volunteers  | Search by name/email/notes, add/edit/delete modal     |
| Event Series| CRUD, active/inactive badge, link to events           |
| Events      | Filter by series or standalone, capacity badge        |
| Assignments | Filter by event + status, role tracking               |
