# EventEase - Venue Booking System
## CLDV7111 ICE Task 1 - Part 2

---

## Project Structure

```
EventEase/
├── Controllers/
│   ├── HomeController.cs       # Dashboard
│   ├── VenueController.cs      # Venue CRUD
│   ├── EventController.cs      # Event CRUD
│   └── BookingController.cs    # Booking CRUD + double-booking prevention
├── Models/
│   ├── Venue.cs
│   ├── Event.cs
│   └── Booking.cs
├── Data/
│   └── ApplicationDbContext.cs # EF Core DbContext + seed data
├── Views/
│   ├── Home/Index.cshtml       # Dashboard with stats
│   ├── Venue/                  # Index, Create, Edit, Details, Delete
│   ├── Event/                  # Index, Create, Edit, Details, Delete
│   ├── Booking/                # Index, Create, Edit, Details, Delete
│   └── Shared/_Layout.cshtml   # Main layout with sidebar nav
├── Program.cs
├── appsettings.json
└── EventEase.csproj
```

---

## Setup Instructions

### Prerequisites
- .NET 8 SDK
- SQL Server (LocalDB is fine for development)
- Visual Studio 2022 or VS Code

### Steps

1. **Clone / open the project** in Visual Studio or VS Code.

2. **Update the connection string** in `appsettings.json` if needed:
   ```json
   "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=EventEaseDb;Trusted_Connection=True;"
   ```

3. **Apply database migrations** (run in Package Manager Console or terminal):
   ```bash
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```

4. **Run the application**:
   ```bash
   dotnet run
   ```

5. Navigate to `https://localhost:xxxx` — you will see the Dashboard.

---

## Key Features Implemented

| Feature | Details |
|---|---|
| Venues CRUD | Create, Read, Update, Delete with image URL support |
| Events CRUD | Events can be created without a venue (assigned later) |
| Bookings CRUD | Links events to venues with a booking date |
| Double Booking Prevention | Same venue cannot be booked twice on the same date |
| Delete Protection | Venues and Events with existing bookings cannot be deleted |
| Placeholder Images | Auto-generated via placehold.co if no image URL is provided |
| Search & Filter | All Index pages support search/filter |
| Seed Data | 3 venues and 2 events seeded automatically |

---

## Image Handling (Phase 1)
As per the task requirements, this phase uses **placeholder image URLs**.
- If no image URL is entered, the system auto-generates one: `https://placehold.co/600x400?text=VenueName`
- A live preview is shown when creating/editing venues and events
- In a future phase, this will be replaced with Azure Blob Storage uploads
