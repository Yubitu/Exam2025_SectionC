# INF354 - Section C: Application Security

ASP.NET Core Web API starter scaffold for the 2025 INF354 exam Section C question.

## Project Structure

```
Exam_Section_C_Question_1/
├── Controllers/
│   └── UserManagementController.cs   ← Write your AssignRoles endpoint here
├── Data/
│   └── ApplicationDbContext.cs
├── DTOs/
│   ├── AssignRolesRequest.cs
│   ├── LoginRequest.cs
│   └── RegisterRequest.cs
├── Models/
│   └── ApplicationUser.cs
├── appsettings.json
└── Program.cs
```

## Setup

```bash
dotnet restore
dotnet build
dotnet run
```

No SQL Server required — uses an in-memory database.

## Default Seed Data

| Email | Password | Role |
|---|---|---|
| admin@inf354.ac.za | Admin@123 | Admin |

Roles seeded: `Admin`, `User`, `Manager`

## Endpoints

| Method | Route | Auth | Description |
|---|---|---|---|
| POST | `/api/usermanagement/register` | None | Register a new user |
| POST | `/api/usermanagement/login` | None | Login and get JWT token |
| POST | `/api/usermanagement/assign-roles` | Admin (JWT) | **← You implement this** |

## Question 1 - AssignRoles Endpoint (25 marks)

Implement the `AssignRoles` method in `Controllers/UserManagementController.cs`. All dependencies are already injected:

- `_userManager` — for finding users and assigning roles
- `_roleManager` — for validating that roles exist
- `_logger` — for logging success and failure
- `_configuration` — for JWT settings

### Requirements Checklist

- [ ] 1. `[Authorize(Roles = "Admin")]` + JWT bearer scheme (4 marks)
- [ ] 2. `[HttpPost]` + `[Route]` + `public async Task<IActionResult>` (3 marks)
- [ ] 3. Accept `email` + `List<string> roles` via `[FromBody]` (4 marks)
- [ ] 4. Find user by email → `NotFound` if not found (2 marks)
- [ ] 5. Verify each role exists → `BadRequest` for invalid roles (4 marks)
- [ ] 6. `AddToRolesAsync` → `Ok("Roles [...] successfully assigned.")` (5 marks)
- [ ] 7. `BadRequest(result.Errors)` on failure + `_logger` logging (2 marks)
