# Appointment Booking API

An ASP.NET Core Web API for a medical center. Patients can browse doctors (specialty, clinic, fee, available slots and number of patients), book an available time slot and cancel their own appointments. Admins manage doctors, specialties, time slots and patients, and can view a report of appointments per specialty.

Built as the individual diploma project (Instant Back ASP.NET Core).

## Tech stack

- ASP.NET Core Web API (.NET 10), C#
- Entity Framework Core + SQL Server (LocalDB), code-first migrations
- JWT bearer authentication, role-based and policy-based authorization
- Swagger UI (Swashbuckle) with token authorization

## Architecture

Layered architecture, each layer has one responsibility:

```
Controllers  ->  Services  ->  Repositories  ->  SQL Server
   (HTTP)      (business       (EF Core
               rules)          queries)
```

| Folder | Purpose |
|---|---|
| `Controllers` | Receive requests, return HTTP status codes |
| `Services` | Business rules (booking, ownership, auth) |
| `Data` | Generic repository and specific repositories, each behind an interface |
| `Context` | `DbContext` with Fluent API configuration |
| `Models` | Entities |
| `Contract` | Request/response models (DTOs) with validation |
| `Middleware` | Timing and error-handling middleware |
| `Filters` | Audit filter |
| `Migrations` | EF Core migrations |

OOP and SOLID in this project:

- **Encapsulation**: entity state changes only through methods (`MarkAsBooked`, `Release`, `Cancel`).
- **Abstraction / Dependency Inversion**: services depend on repository interfaces, injected by the built-in dependency injection.
- **Inheritance / Open-Closed**: `Repository<T>` is extended by `DoctorRepository`, `PatientRepository`, etc.
- **Single Responsibility**: controllers, services, repositories and DTOs each do one job.

## ERD

```mermaid
erDiagram
    SPECIALTY ||--o{ DOCTOR : has
    DOCTOR ||--o{ TIMESLOT : offers
    DOCTOR ||--o{ APPOINTMENT : receives
    PATIENT ||--o{ APPOINTMENT : makes
    TIMESLOT ||--o| APPOINTMENT : "booked by"
    PATIENT ||--o| USER : "has account"

    SPECIALTY {
        int Id PK
        string Name UK
    }
    DOCTOR {
        int Id PK
        string FullName
        string ClinicName
        decimal ConsultationFee
        int YearsOfExperience
        bool IsActive
        int SpecialtyId FK
    }
    TIMESLOT {
        int Id PK
        datetime StartTime
        datetime EndTime
        bool IsBooked
        int DoctorId FK
    }
    PATIENT {
        int Id PK
        string FullName
        string Phone UK
        string Email
    }
    APPOINTMENT {
        int Id PK
        string Status
        datetime CreatedAt
        int PatientId FK
        int DoctorId FK
        int TimeSlotId FK
    }
    USER {
        int Id PK
        string Email UK
        string PasswordHash
        string Role
        int PatientId FK
    }
```

Keys, constraints and relationships:

- One-to-many: Specialty -> Doctors, Doctor -> TimeSlots, Doctor -> Appointments, Patient -> Appointments.
- One-to-one: TimeSlot <-> Appointment, Patient <-> User.
- Unique: specialty name, patient phone, user email, `(DoctorId, StartTime)` on time slots.
- Check constraints: `ConsultationFee >= 0` and `EndTime > StartTime`.
- Double booking is prevented twice: in code (`IsBooked` check) and in the database by a unique index on `Appointments.TimeSlotId` that ignores cancelled appointments (filtered index).
- Delete behavior: `Restrict` on appointments, so a doctor or patient with appointments cannot be deleted.

## Setup and run

Requirements: .NET 10 SDK, SQL Server LocalDB (installed with Visual Studio), Visual Studio 2022+ or the `dotnet` CLI.

1. Clone the repository and open the solution.
2. Check the connection string in `appsettings.json` (`ConnectionStrings:DefaultConnection`). The default uses LocalDB with Windows authentication, so it contains no password. `Jwt:Issuer` and `Jwt:Audience` are also in `appsettings.json` (they are not secrets).
3. Add the JWT signing key to **User Secrets** (it is intentionally not committed). Right-click the project, **Manage User Secrets**, and add a random key of at least 32 characters:

   ```json
   {
     "Jwt": {
       "Key": "put-a-long-random-string-of-at-least-32-characters-here"
     }
   }
   ```

   Or from the project folder:

   ```
   dotnet user-secrets init
   dotnet user-secrets set "Jwt:Key" "put-a-long-random-string-of-at-least-32-characters-here"
   ```

4. Create the database:
   - Visual Studio: **Package Manager Console** -> `Update-Database`
   - CLI: `dotnet ef database update`
5. Run the project (`F5` or `dotnet run`) and open Swagger: `https://localhost:7059/swagger` (the port is set in `Properties/launchSettings.json` and may differ).

## Demo accounts

| Role | Email | Password |
|---|---|---|
| Admin (created automatically on first run) | `admin@demo.com` | `Admin@12345` |
| Patient | create one with `POST /api/auth/register` | your choice (min 8 characters) |

To test with Swagger: call `POST /api/auth/login`, copy the `token`, click **Authorize** and paste the token (without the word `Bearer`).

## Endpoints

| Method | Route | Access |
|---|---|---|
| POST | `/api/auth/register` | Public |
| POST | `/api/auth/login` | Public |
| GET | `/api/auth/me` | Any logged-in user |
| GET | `/api/doctor` (filters: `specialtyId`, `search`, `maxFee`, `onlyAvailable`; paging: `page`, `pageSize`) | Public |
| GET | `/api/doctor/{id}` | Public |
| POST / PUT / DELETE | `/api/doctor`, `/api/doctor/{id}` | Admin |
| GET | `/api/specialties`, `/api/specialties/{id}` | Public |
| POST | `/api/specialties` | Admin |
| GET | `/api/doctor/{doctorId}/timeslots?onlyAvailable=true` | Public |
| POST | `/api/doctor/{doctorId}/timeslots` | Admin |
| PUT / DELETE | `/api/doctor/{doctorId}/timeslots/{slotId}` | Admin |
| POST | `/api/appointment` (book a slot) | Patient |
| GET | `/api/appointment/my` | Patient |
| GET | `/api/appointment/patient/{patientId}` | Admin |
| GET | `/api/appointment/report` (LINQ `GroupBy` report per specialty) | Admin |
| DELETE | `/api/appointment/{id}` (cancel) | Owner patient or Admin |
| GET / POST / PUT / DELETE | `/api/patient` | Admin |

HTTP status codes used: `200`, `201`, `204`, `400` (validation), `401` (no or invalid token), `403` (wrong role or not the owner), `404`, `409` (conflict: overlapping slot, slot already booked, duplicate email or phone, delete blocked by existing appointments), `500` (handled by the error middleware).

## Security

- Passwords are hashed with ASP.NET Core `PasswordHasher` (PBKDF2 with a per-user salt). Plain passwords are never stored.
- JWT tokens expire after 2 hours. The signing key is stored in User Secrets, not in the repository.
- Role `Admin` and the named policy `AdminOnly` protect management endpoints.
- Ownership check: the patient id is read from the validated token. A patient can cancel only their own appointments (`403` otherwise).

## Middleware and filter

- `TimingAndErrorMiddleware`: measures every request, adds an `X-Elapsed-Ms` response header, logs the duration, and turns unhandled exceptions into a clean JSON `500` response with a trace id.
- `AuditFilter` (action filter): logs who (email and role) called which write operation (POST, PUT, DELETE), the route, and the resulting status code.

## Backlog (user stories)

- [x] As a user, I can register and log in to receive a token.
- [x] As a visitor, I can browse doctors with specialty, clinic, fee, available slots and patients count.
- [x] As a visitor, I can filter doctors by specialty, name, maximum fee and availability, with pagination.
- [x] As an admin, I can add, edit and delete doctors (deleting is blocked if they have appointments).
- [x] As an admin, I can list and add specialties.
- [x] As an admin, I can add, edit and delete time slots for a doctor, without overlaps.
- [x] As a patient, I can book an available time slot, and double booking is prevented.
- [x] As a patient, I can view my appointments and cancel only my own.
- [x] As an admin, I can view a report of appointments per specialty.
- [x] As an admin, I can manage patients and cancel any appointment.

## Optional extras (not done)

- xUnit tests
- CORS
- Stored procedure or view called through EF Core
