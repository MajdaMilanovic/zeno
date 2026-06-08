# Zenno Project Analysis Report

Generated on: 2026-05-04  
Scope scanned:
- Backend: `/home/qsd/zenno/Zenno.Api`
- Worker: `/home/qsd/zenno/Zenno.Worker`
- Flutter app: `/home/qsd/development/zenno_admin`

## 1) Implemented Backend API Endpoints

Base backend: `Zenno.Api`

### Auth (`/api/Auth`)
- `POST /api/Auth/register`
  - Creates Identity user and assigns role `Client`.
- `POST /api/Auth/login`
  - Validates credentials and returns JWT token.

### Rooms (`/api/Rooms`)
- `GET /api/Rooms`
  - List all rooms.
- `GET /api/Rooms/{id}`
  - Get room by ID.
- `POST /api/Rooms` *(Admin only)*
  - Create room.
- `PUT /api/Rooms/{id}` *(Admin only)*
  - Update room.
- `DELETE /api/Rooms/{id}` *(Admin only)*
  - Delete room.

### Reservations (`/api/Reservations`)
- `POST /api/Reservations` *(Authenticated user)*
  - Create reservation (status starts as `Pending`).
- `GET /api/Reservations/my` *(Authenticated user)*
  - Get current user reservations.
- `PUT /api/Reservations/{id}/cancel` *(Authenticated user)*
  - Cancel own reservation.
- `GET /api/Reservations` *(Admin only)*
  - Get all reservations.
- `PUT /api/Reservations/{id}/status` *(Admin only)*
  - Update reservation status.

### Reviews (`/api/Reviews`)
- `POST /api/Reviews` *(Authenticated user)*
  - Create review for a room (with business rules).
- `GET /api/Reviews/room/{roomId}`
  - List reviews for room.

### Health/Test/Utility
- `GET /api/Health`
- `GET /api/Health/ready`
- `GET /api/Test/public`
- `GET /api/Test/protected` *(Authenticated user)*
- `GET /api/Test/admin` *(Admin only)*
- `GET /weatherforecast` *(sample endpoint in `Program.cs`)*

## 2) Implemented Flutter Screens and Models

Flutter app found: `zenno_admin`

### Screens
- `LoginScreen` (`lib/login_screen.dart`)
  - Email/password form.
  - Calls login through `AuthService`.
  - On success navigates to Home.
- `HomeScreen` (`lib/home_screen.dart`)
  - Fetches rooms from backend.
  - Shows list of rooms (`name`, `pricePerNight`, `capacity`).

### Models
- `Room` (`lib/room.dart`)
  - Fields: `name`, `pricePerNight`, `capacity`.
  - JSON mapping via `Room.fromJson(...)`.

### Service/State relevant to app behavior
- `AuthService` (`lib/auth_service.dart`)
  - Handles login HTTP request.
  - Stores JWT in memory in `String? token`.

## 3) Authentication Status (How login/token was resolved)

### Backend auth implementation
- ASP.NET Core Identity is configured (`AddIdentity<IdentityUser, IdentityRole>`).
- JWT Bearer authentication is configured (`AddAuthentication().AddJwtBearer(...)`).
- JWT generation in `AuthController` with `sub`, `jti`, `nameidentifier`, and role claims.
- Roles seeded on startup: `Admin`, `Employee`, `Client`; admin user seeded from config.
- Protected endpoints use `[Authorize]` and `[Authorize(Roles = "Admin")]`.

### Flutter auth implementation
- Login endpoint used: `POST {baseUrl}/api/auth/login` (`baseUrl` default is `http://localhost:5000`).
- On success, token is parsed from JSON key `token` and stored in `AuthService.token`.
- Rooms request sends header `Authorization: Bearer <token>`.
- Token persistence is not implemented (no secure storage / shared prefs); token is memory-only per app session.
- Logout/refresh token handling is not implemented.

## 4) Missing Key Functionalities vs Zenno Theme Scope

Theme scope: **Rooms, Reservations, Reviews, Recommendations**.

### Rooms
Backend:
- CRUD exists.

Missing:
- Filtering/search/availability queries.
- Pagination/sorting.
- Room media (images) and richer metadata (amenities, type).

Flutter gap:
- Only room listing implemented (read-only).
- No create/update/delete UI for admin.
- No room details screen.

### Reservations
Backend:
- Create, my-list, cancel, admin-list, admin-status-update are implemented.

Missing:
- Reservation detail endpoint by ID.
- Payment/status integration.
- Availability endpoint separate from create flow.
- Extended lifecycle (check-in/check-out).

Flutter gap:
- No reservation screens (create/list/cancel/admin management).

### Reviews
Backend:
- Create review + list reviews by room implemented.

Missing:
- Edit/delete reviews.
- Moderation/reporting.
- Aggregated rating endpoints/fields.

Flutter gap:
- No review screens or review model/UI flow.

### Recommendations
Backend:
- No recommendation endpoints found.
- No recommendation service/domain model found in `Zenno.Api`.

Flutter gap:
- No recommendation screens or integration.

## Notes for Trello Update
- Backend foundation is solid for Auth + Rooms + Reservations + Reviews.
- Flutter app currently covers only: login + room list.
- Reservations, reviews, recommendations are not implemented in Flutter UI.
- Recommendations are not implemented as API contracts.
