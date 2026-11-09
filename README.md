# GarageManagerApi

A backend with CarBrands and CarModels lookup models and versioned EF Core migrations.
Authenticated read endpoints expose car brands and models. There is no user system
or tenant implementation yet.

## Catalog endpoints

All catalog endpoints require a token meeting the `ReadOnly` access policy.

- `GET /api/CarBrands`: all brands, ordered by name.
- `GET /api/CarBrands/{id}`: one brand, or `404` when it does not exist.
- `GET /api/CarModels/brand/{brandId}`: models for a brand, ordered by name.
  Returns `404` for an unknown brand; an existing brand with no models returns
  `200` with an empty `result` array. Entries contain `carModelId`, `carModelName`,
  and `carBrandId` inside the standard API response wrapper.

# Project setup

The solution lives at the repository root. Application code is in
`src/GarageManagerApi`, and tests are in `tests/GarageManagerApi.Tests`.

From the repository root, build and run tests with:

```powershell
dotnet build GarageManager.sln
dotnet test GarageManager.sln --no-build
```

## Local configuration and secrets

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

## Development JWT authentication

API endpoints require an authenticated caller by default. Use `[AllowAnonymous]`
only for endpoints intentionally made public. Development uses signed tokens from
the .NET `user-jwts` tool; it does not require a user database or login endpoint.

### Generate or renew a token

Run this command in your own terminal (for example, Visual Studio's terminal), from
the repository root, including when setting up a fresh clone. Use the same Windows
account and environment that runs the API so that it can load the generated key:

```powershell
dotnet user-jwts create --project src/GarageManagerApi --name developer --audience GarageManagerApi --claim "access_level=ReadOnly" --valid-for 30d --output token
```

Copy the printed token. It is valid for 30 days from generation and can be reused
across application restarts. An expired token returns `401 Unauthorized`; run the
same command again and replace the token used by your client or Swagger.
Generating a replacement does not revoke an older token that is still valid.

The tool stores the signing key in User Secrets outside the repository. Each
developer generates their own tokens locally. Never commit tokens or signing keys.

An optional `.development-token.txt` can hold a local convenience copy and is ignored by Git.
The command above prints the new token but does not update that file automatically.
If you use the file, replace its contents with the newly printed token only (no
quotes or `Bearer` prefix). Restart the API after first generating its signing key.

### Access policies

The shared policies use the `access_level` claim and have cumulative access:

| Claim value | GET | POST / PUT | DELETE |
| --- | --- | --- | --- |
| `ReadOnly` | Allowed | Forbidden | Forbidden |
| `CanWrite` | Allowed | Allowed | Forbidden |
| `CanDelete` | Allowed | Allowed | Allowed |

Use one of these commands from your own terminal at the repository root to issue
a token for each access level:

```powershell
dotnet user-jwts create --project src/GarageManagerApi --name reader --audience GarageManagerApi --claim "access_level=ReadOnly" --valid-for 30d --output token
dotnet user-jwts create --project src/GarageManagerApi --name writer --audience GarageManagerApi --claim "access_level=CanWrite" --valid-for 30d --output token
dotnet user-jwts create --project src/GarageManagerApi --name manager --audience GarageManagerApi --claim "access_level=CanDelete" --valid-for 30d --output token
```

Claim values are case-sensitive. Existing tokens without `access_level`, or with
an unrecognized value, receive `403 Forbidden` on the policy-protected endpoints.
Replace the token in Swagger when switching access levels. Allowed requests still
undergo normal validation and business rules; authorization does not guarantee a
successful operation.

Apply these policies explicitly to new endpoints using
`[Authorize(Policy = AccessPolicies.ReadOnly)]`, `CanWrite`, or `CanDelete`.
The fallback policy requires authentication only; it does not automatically infer
access requirements from the HTTP method. Policy definitions are independent of
the resource domain, and must be applied explicitly when endpoints are added.

### Use a token in Swagger or a client

Start the API from the repository root:

```powershell
dotnet run --project src/GarageManagerApi --launch-profile https
```

Open `https://localhost:7327/swagger`, click **Authorize**, and paste the token
without a `Bearer` prefix. Other clients send it in the request header:

```http
Authorization: Bearer <access-token>
```

Missing, invalid, or expired tokens produce `401 Unauthorized`. An authenticated
caller who does not meet an endpoint's authorization policy receives `403 Forbidden`.

Development tokens are not a production login system. Outside Development, startup
requires an HTTPS `Authentication:Schemes:Bearer:Authority` and an
`Authentication:Schemes:Bearer:Audience` configured for a real identity provider.
Clients then obtain replacement tokens through that provider's authentication flow.
