# GarageManager Docker commands

Run these PowerShell commands from the repository root with Docker Desktop running.

## Build

```powershell
docker build -t garagemanager-api:dev .
```

## Run

If this PowerShell window does not yet have a local signing key, generate one.

```powershell
if (-not $env:Jwt__SigningKey) {
    $bytes = New-Object byte[] 64
    $rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
    try {
        $rng.GetBytes($bytes)
        $env:Jwt__SigningKey = [Convert]::ToBase64String($bytes)
    }
    finally {
        $rng.Dispose()
    }
}
```

```powershell
docker run --rm -d --name garagemanager-api -p 127.0.0.1:8080:8080 -e ASPNETCORE_ENVIRONMENT=Development -e Jwt__SigningKey garagemanager-api:dev
docker logs garagemanager-api
```

Open [Swagger](http://localhost:8080/swagger) to check that the API started.

## Test login over HTTPS

Login, refresh, and logout require HTTPS. Run these commands in the same
PowerShell window as the signing-key setup above. Export and trust a localhost
development certificate on Windows, then mount it into the container at runtime.

```powershell
$certDir = Join-Path $env:LOCALAPPDATA 'GarageManager\https'
New-Item -ItemType Directory -Path $certDir -Force | Out-Null
$certPath = Join-Path $certDir 'garagemanager.pfx'
$env:ASPNETCORE_Kestrel__Certificates__Default__Password = [Guid]::NewGuid().ToString('N')
dotnet dev-certs https --export-path "$certPath" --password $env:ASPNETCORE_Kestrel__Certificates__Default__Password --trust
```

Once the certificate export succeeds, stop the HTTP container if it is running.
Then run the same image with an HTTPS listener and the mounted certificate.

```powershell
docker stop garagemanager-api
docker run --rm -d --name garagemanager-api -p 127.0.0.1:8443:8443 `
  --mount "type=bind,source=$certPath,target=/https/garagemanager.pfx,readonly" `
  -e ASPNETCORE_ENVIRONMENT=Development -e "ASPNETCORE_URLS=https://+:8443" `
  -e ASPNETCORE_Kestrel__Certificates__Default__Path=/https/garagemanager.pfx `
  -e ASPNETCORE_Kestrel__Certificates__Default__Password -e Jwt__SigningKey `
  -e ConnectionStrings__DefaultConnection garagemanager-api:dev
docker logs garagemanager-api
```

Open [HTTPS Swagger](https://localhost:8443/swagger) and confirm
`X-CSRF-Protection` is set to `1` when trying login, refresh, or logout.
Swagger on the same HTTPS address satisfies the origin check.

For login to reach the account database, set `ConnectionStrings__DefaultConnection`
in this PowerShell window before running the container. Use a SQL Server or Azure
SQL database reachable from the container with GarageManager's migrations applied.
For a full SQL Server instance on the Windows host with TCP enabled, the container
can reach it at `host.docker.internal,<port>`. The default Windows LocalDB
connection works with the API running directly on Windows.

## Stop

```powershell
docker stop garagemanager-api
```

The `--rm` flag removes the stopped container. The image stays available.

## After changing code

Build the image again, stop the old container if it is running, then repeat the
run command above. For environment variable changes, stop and run again with the
new settings using the existing image.
