# GarageManagerApi

A backend with CarBrands and CarModels lookup models and versioned EF Core migrations.
Authenticated read endpoints expose car brands and models. Identity registration
and login issue application-signed JWTs. Account-owned customer data is not implemented yet.

## Catalog endpoints

All catalog endpoints require a token meeting the `ReadOnly` access policy.

- `GET /api/CarBrands` returns a page of brands ordered by name. Use `search` for
  a partial name match, and `pageNumber` and `pageSize` to select a page.
- `GET /api/CarBrands/{id}`: one brand, or `404` when it does not exist.
- `GET /api/CarModels` returns a page of models ordered by name across all brands.
  Pass `brandId` to limit the results to one brand, or use `GET /api/CarModels/brand/{brandId}`.
  Use `search` for a partial name match, and `pageNumber` and `pageSize` to select a page.
  Returns `404` for an unknown brand; an existing brand with no models returns
  `200` with an empty `result` array. Entries contain `carModelId`, `carModelName`,
  and `carBrandId` inside the standard API response wrapper.

# Project setup

For the short, step-by-step fresh-clone setup, see [QUICKSTART.md](QUICKSTART.md).

The solution lives at the repository root. Application code is in
`src/GarageManagerApi`, and tests are in `tests/GarageManagerApi.Tests`.

From the repository root, build and run tests with:

```powershell
dotnet build GarageManager.sln
dotnet test GarageManager.sln --no-build
```

## Local configuration and secrets

### Account storage and access levels

`AddAccountsAndAccessLevels` creates `dbo.Accounts`, `dbo.AccessLevels`, and
Identity's supporting user claims, logins, and tokens tables. The context uses
`IdentityUserContext<Account, Guid>`; roles are not used for access levels.

The SQL primary key is `AccountId` (`uniqueidentifier`), exposed as `Account.Id`
in C# to follow Identity conventions. New accounts generate their UUID on the
server. Email and normalized email are required; normalized email has a unique
index. Registration uses `UserManager<Account>` (with email as the
username) to normalize emails and securely hash passwords, never direct password
assignment. Identity password hashing and EF stores are registered with
`AddIdentityCore`; no accounts or passwords are seeded.

Each account has a required `AccessLevelId` foreign key. Its initial default is
ReadOnly in both C# and SQL. Seed IDs are permanent:

| AccessLevelId | AccessLevelName |
| --- | --- |
| 1 | ReadOnly |
| 2 | CanWrite |
| 3 | CanDelete |

Access level names match the existing `access_level` policy claims. Referenced
levels cannot be deleted. Login reads the current level to issue the `access_level`
claim. JWT validation checks the current account on every authenticated request;
changed permissions invalidate old tokens. See authentication setup below.

### Database migrations

From the repository root, restore the pinned EF Core tool and apply migrations:

```powershell
dotnet tool restore
dotnet ef database update --project src/GarageManagerApi -- --environment Development
```

The initial migration creates `dbo.CarBrands` and inserts 134 current and legacy
brand names. `CarBrandId` is an identity primary key; `CarBrandName` is required,
unique, limited to 100 characters, and cannot be blank. The catalog is a broad
starter list, not an exhaustive worldwide registry.

The `AddCarModels` migration creates an empty `dbo.CarModels` table with an
identity `CarModelId`, a required nonblank `CarModelName` (up to 100 characters),
and a required `CarBrandId` foreign key. Model names are unique within each brand.
A brand cannot be deleted while models reference it.

The `SeedArgentinaCarModels` migration inserts 463 curated model entries for the
first twenty agreed brands plus BYD, BAIC, and Alfa Romeo.
BAIC models use BAIC (ID 10); Beijing is not seeded as a separate brand.
See the [batch inventory and naming rules](docs/argentina-model-seed-batch-1.md).

The agreed Argentina brand selection, recent-arrival research, and model seed
coverage tracker are in [Argentina vehicle catalog coverage](docs/argentina-vehicle-catalog.md).

Brand seed IDs are permanent. Append new entries with unused IDs rather than
renumbering existing entries. Create a migration after changing the model or seed:

```powershell
dotnet ef migrations add YourChangeName --project src/GarageManagerApi -- --environment Development
```

Commit the model, configuration, migrations, and model snapshot together. For
deployment, generate a reviewable script and apply it to the target database:

```powershell
dotnet ef migrations script --idempotent --project src/GarageManagerApi --output deployment.sql -- --environment Development
```

The application does not apply migrations automatically at startup. Development
uses the configured connection string, including any local User Secrets override.

Run the configuration commands below from the API project directory:

```powershell
cd src/GarageManagerApi
```

The default connection string in `appsettings.json` uses SQL Server LocalDB and
Windows authentication. It contains no credentials and can remain in source control.
You do not need to configure secrets to use that default.

### Configure a private development connection

This project enables .NET User Secrets. To override the default connection string,
replace the placeholder below with your own connection string:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "YOUR_PRIVATE_CONNECTION_STRING"
```

The command creates or updates a `secrets.json` file outside the repository. On
Windows its location is:

```text
%APPDATA%\Microsoft\UserSecrets\<UserSecretsId>\secrets.json
```

`UserSecretsId` is defined in the project file. It is a public identifier, not a
credential. Each developer has a separate secrets file on their own computer.
No additional `.gitignore` entry is needed because this file is outside the repository.
Do not copy it into the project or commit real credentials to configuration files.
User Secrets stores plain text and is intended for development, not production.
Be aware that commands containing secrets may also be retained in shell history.

ASP.NET Core loads User Secrets automatically when the environment is
`Development`. These values override `appsettings.json` and
`appsettings.Development.json`. Environment variables and command-line arguments
can override User Secrets in turn. To run explicitly in Development:

```powershell
dotnet run -- --environment Development
```

To remove the local override and return to the default connection string:

```powershell
dotnet user-secrets remove "ConnectionStrings:DefaultConnection"
```

### Working with other developers and deployments

Each developer clones the project and configures their own values using the command
above. This README documents the required configuration key; it does not distribute
credentials. When shared development credentials are necessary, obtain them through
your team's access-controlled secret manager, not Git or ordinary chat messages.

For deployed environments, supply configuration through the deployment platform or
a managed secret store. The environment-variable name for this connection string is
`ConnectionStrings__DefaultConnection` (a double underscore replaces the colon).
Keep actual values out of committed deployment files and logs. Prefer workload
identities over stored passwords where the database and hosting platform support them.

## Application JWT authentication

The API issues its own HS256-signed access tokens after successful Identity login.
All environments use the same validation flow; an external authority and the
`dotnet user-jwts` development tokens are no longer used.

### Configure the signing key

Run the initializer once from the repository root using PowerShell 7. It creates
64 random bytes in local User Secrets without printing the key. An existing key
is preserved, and unrelated secrets are left intact:

```powershell
./scripts/Initialize-JwtSecret.ps1
```

Non-secret defaults are in `appsettings.json`: `Jwt:Issuer` = `GarageManagerApi`,
`Jwt:Audience` = `GarageManagerClient`, and `Jwt:AccessTokenMinutes` = `15`.
The lifetime must be 1-60 minutes. Startup fails if required JWT configuration is
missing or the Base64 signing key contains fewer than 32 bytes.

In deployment, provide `Jwt__SigningKey` through the hosting secret store, and
configure issuer/audience for that environment. Use a different key per environment;
all API instances in one environment need the same key. User Secrets is for local
Development only. Replacing the signing key invalidates all previously issued
tokens. Never commit or log signing keys, passwords, or tokens.

### Register, log in, and call protected endpoints

Apply the account migration if needed, then start the API:

```powershell
dotnet ef database update --project src/GarageManagerApi -- --environment Development
dotnet run --project src/GarageManagerApi --launch-profile https
```

1. In `https://localhost:7327/swagger`, call `POST /api/Auth/register` with
   `email` and `password`. Passwords require at least 12 characters, an uppercase
   letter, lowercase letter, digit, and non-alphanumeric character. Registration
   returns the new account ID and email, not a token. New accounts are always
   ReadOnly; the request cannot select an account ID or permission level.
2. Call `POST /api/Auth/login` with the same two fields. The standard API response
   contains `result.accessToken`, `expiresAtUtc`, `accountId`, `accessLevel`, and
   `tokenType` (`Bearer`). Supply the header `X-CSRF-Protection: 1` in Swagger.
   Login also sets the refresh cookie; it is never included in the JSON response.
   Responses containing tokens use `Cache-Control: no-store`.
3. Click **Authorize** and paste `result.accessToken` without a Bearer prefix.
   Other clients send `Authorization: Bearer <access-token>`.

All authentication endpoints are anonymous and share a limit of 10 requests per
minute per remote IP per API instance; excess requests return `429`. Invalid
credentials, unknown accounts, locked accounts, and unsupported two-factor accounts
return the same `401` message. Five failed password attempts lock the account for
15 minutes. There are no two-factor, password reset, or email confirmation flows yet.

Duplicate registration returns `409`; validation failures return `400`. No test
accounts or fixed passwords are seeded. There is no public permission-management
endpoint; access levels must be assigned through a trusted management process.

### Token validation and permission changes

Tokens have a 15-minute default lifetime and are not stored in the database.
Signature, HS256 algorithm, issuer, audience, and expiration are validated first.
The token subject (`sub`) is the account UUID; `sid` identifies its refresh session.
After cryptographic validation, the API reads the account, access level, and
session from the database on every authenticated request (no cache). Missing,
expired, or revoked sessions, missing or locked accounts, changed Identity security
stamps, and mismatched access levels cause `401`. Database failures are not treated as
successful validation.

When an account's permission changes in either direction, the client can call the
refresh endpoint to get a token with current permissions. Rejected tokens are not
silently replaced during a normal API request. Security-stamp changes (for example after a password
reset through Identity) invalidate existing tokens too. JWT contents are readable;
do not put secrets or sensitive customer information in claims.

The existing policies remain cumulative:

| Claim value | ReadOnly policy | CanWrite policy | CanDelete policy |
| --- | --- | --- | --- |
| ReadOnly | Allowed | Forbidden | Forbidden |
| CanWrite | Allowed | Allowed | Forbidden |
| CanDelete | Allowed | Allowed | Allowed |

Apply `[Authorize(Policy = AccessPolicies.ReadOnly)]`, `CanWrite`, or `CanDelete`
explicitly. The fallback policy requires authentication but does not infer
permissions from the HTTP method. Valid tokens lacking the required policy receive
`403`; missing, expired, invalid, or account-mismatched tokens receive `401`.

### Refresh sessions and logout

Apply the `AddRefreshSessions` migration before running the new authentication
flow. It creates `RefreshSessions` and `RefreshTokens`, without seed data. Existing
access tokens without a session ID require a new login after this upgrade.

- `POST /api/Auth/login` creates a separate session per login and sends a random
  64-byte refresh credential in the `__Secure-GarageManager.Refresh` cookie.
- `POST /api/Auth/refresh` reads that cookie, rotates the refresh credential, and
  returns a new access token in the same JSON shape as login. A valid access token
  is not required; expired or stale access tokens do not block this endpoint.
- `POST /api/Auth/logout` revokes the session identified by the cookie and clears
  it. It returns `204`, including when no cookie exists. Other sessions remain
  active. Discard the access token on the frontend too.

The database stores only SHA-256 refresh-token hashes. A session stores its account,
Identity security stamp, creation/last-use time, expiry, and revocation time. The
default session lifetime is an **absolute seven days from login**: rotation does
not extend it. Each used token is marked consumed and retained for replay detection.
Refresh checks current permissions; password/security-stamp changes and lockout
invalidate the session. A missing, malformed, unknown, expired, revoked, or reused
refresh credential returns `401`. Refresh failures clear the browser cookie.

Rotation uses a transaction and a database session-row write lock to serialize
rotations across API instances. Reusing a consumed token revokes the entire
session, including its replacement and issued access tokens. Logout also revokes
issued access tokens through the per-request session check. A failed database
transaction rolls back consumption of the original token. Database failures are
server errors, not successful refreshes.

Client requests must use **HTTPS**. Login, refresh, and logout require
`X-CSRF-Protection: 1`; requests with an Origin must come from the API's own origin
or an explicitly configured trusted frontend origin. Other requests return `403`.
The custom header plus origin allowlist protects these cookie-based operations
from cross-site request forgery. Do not add untrusted origins to the allowlist.

Cookie defaults: `Secure`, `HttpOnly`, host-only, `SameSite=Strict`, and path
`/api/Auth` (including any application PathBase). JavaScript should not read the
refresh token. Angular must use `withCredentials: true` for login, refresh, and
logout; fetch uses `credentials: 'include'`. Keep the access token in memory.

The default allowed frontend is `https://localhost:4200`; run Angular with HTTPS
to match the HTTPS API's scheme and allow same-site Strict cookies. Configure
`RefreshTokens:AllowedOrigins` for your real frontend. Credentialed CORS is enabled
only for those explicit origins. `RefreshTokens:SessionDays` accepts 1-30 days.
`RefreshTokens:CookieSameSite` defaults to Strict; genuinely cross-site deployments
may require None and remain subject to browser third-party-cookie restrictions.
Secure cookies and request-origin/header checks remain required in every mode.
Configure trusted forwarded headers when deploying behind a reverse proxy so
the application recognizes the original HTTPS scheme and host.

Example refresh request from a trusted browser frontend:

```javascript
const response = await fetch(`${apiUrl}/api/Auth/refresh`, {
  method: 'POST',
  credentials: 'include',
  headers: { 'X-CSRF-Protection': '1' }
});
```

The frontend interceptor should share one refresh operation across concurrent
`401` responses, then retry each original request once. Exclude login/refresh/logout
from automatic refresh retries; `403` is not a signal to refresh. If refresh returns
`401`, clear the access token and request login. Do not clear the session just
because a temporary network error or `429` occurred. With strict replay detection,
retrying an already consumed refresh credential (including after losing its
successful response) requires a new login; no reuse grace window is provided.

Consumed hashes must remain until their session expires so replay can be detected.
Expired sessions and their token history can be purged together through the
cascading session/token relationship. Automatic cleanup and all-device logout
are not implemented yet. Identity's `AspNetUserTokens` table is separate from
this refresh-session lifecycle.

References: [refresh-token replay protection](https://www.rfc-editor.org/rfc/rfc9700.html#section-4.14),
[custom-header CSRF protection](https://cheatsheetseries.owasp.org/cheatsheets/Cross-Site_Request_Forgery_Prevention_Cheat_Sheet.html#employing-custom-request-headers-for-ajaxapi),
and [credentialed CORS](https://learn.microsoft.com/en-us/aspnet/core/security/cors).
