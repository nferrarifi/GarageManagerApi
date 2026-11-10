$ErrorActionPreference = 'Stop'

$apiProject = Join-Path $PSScriptRoot '../src/GarageManagerApi/GarageManagerApi.csproj'
[xml]$projectXml = Get-Content -LiteralPath $apiProject -Raw
$secretId = [string]$projectXml.Project.PropertyGroup.UserSecretsId
if ([string]::IsNullOrWhiteSpace($secretId)) { throw 'The API project needs a UserSecretsId.' }

$secretFile = Join-Path ([Environment]::GetFolderPath('ApplicationData')) "Microsoft/UserSecrets/$secretId/secrets.json"
if (Test-Path -LiteralPath $secretFile) {
    $existing = Get-Content -LiteralPath $secretFile -Raw | ConvertFrom-Json -AsHashtable
    $existingKey = $existing['Jwt:SigningKey']
    if (-not $existingKey -and $existing['Jwt']) { $existingKey = $existing['Jwt']['SigningKey'] }
    if ($existingKey) {
        if ([Convert]::FromBase64String($existingKey).Length -lt 32) {
            throw 'The existing Jwt:SigningKey must contain at least 32 bytes. It has not been changed.'
        }
        Write-Output 'Jwt:SigningKey is already configured; preserved the existing key.'
        return
    }
}

# Pipe JSON so the secret is never printed or placed in command-line arguments.
$jwtSecretValue = [Convert]::ToBase64String([Security.Cryptography.RandomNumberGenerator]::GetBytes(64))
@{ 'Jwt:SigningKey' = $jwtSecretValue } | ConvertTo-Json -Compress |
    dotnet user-secrets set --project $apiProject
if ($LASTEXITCODE -ne 0) { throw 'Could not save the JWT signing key.' }
Write-Output 'JWT signing key configured in local User Secrets.'
