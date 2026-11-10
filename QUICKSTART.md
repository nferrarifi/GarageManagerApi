# Quick local setup

Prerequisites: Windows, .NET 8 SDK, SQL Server Express LocalDB, and PowerShell 7.
After cloning the repository, open PowerShell 7 in the repository root and follow
these steps.

1. Restore dependencies and the EF migration tool:

   ```powershell
   dotnet restore GarageManager.sln
   dotnet tool restore
   ```

2. Generate your local JWT signing key:

   ```powershell
   ./scripts/Initialize-JwtSecret.ps1
   ```

   The key is saved in your local .NET User Secrets, outside the repository.
   An existing key is preserved.

3. Create and populate the database:

   ```powershell
   dotnet ef database update --project src/GarageManagerApi -- --environment Development
   ```

   EF creates `GarageManagerDb` if needed and applies all migrations and seed data.
   The default SQL Server instance is `(localdb)\MSSQLLocalDB`.
   If using another instance, set its connection string **before** this step:

   ```powershell
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "YOUR_CONNECTION_STRING" --project src/GarageManagerApi
   ```

4. Trust the local HTTPS certificate:

   ```powershell
   dotnet dev-certs https --trust
   ```

5. Start the API:

   ```powershell
   dotnet run --project src/GarageManagerApi --launch-profile https
   ```

6. Open [Swagger](https://localhost:7327/swagger) and test authentication:

   - Register with `POST /api/Auth/register`, supplying an email and password.
   - Log in with `POST /api/Auth/login`. Set the `X-CSRF-Protection` header to `1`.
   - Copy `result.accessToken` into **Authorize**, without the `Bearer` prefix.
   - Call `GET /api/CarBrands` to test authenticated access.

   Login, refresh, and logout require HTTPS and `X-CSRF-Protection: 1`.
   No accounts are seeded; new registrations receive `ReadOnly` access.

For configuration details and the browser refresh flow, see [README.md](README.md).
