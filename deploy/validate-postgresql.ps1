$ErrorActionPreference = "Stop"

Get-Content (Join-Path $PSScriptRoot "..\.env") | ForEach-Object {
    if ($_ -match "^([^#=]+)=(.*)$") {
        Set-Item -Path "env:$($matches[1])" -Value $matches[2]
    }
}

$env:ConnectionStrings__Default = "Host=localhost;Port=$env:POSTGRES_PORT;Database=$env:POSTGRES_DATABASE;Username=$env:POSTGRES_USER;Password=$env:POSTGRES_PASSWORD"
$env:Jwt__Key = $env:JWT_KEY
$env:Seed__AdminPassword = $env:ADMIN_PASSWORD
$env:ASPNETCORE_URLS = "http://127.0.0.1:5086"

$stdout = Join-Path $PSScriptRoot "api-validation.log"
$stderr = Join-Path $PSScriptRoot "api-validation-error.log"
$process = Start-Process dotnet `
    -ArgumentList @("run", "--no-build", "--no-launch-profile", "--project", "backend\src\ActionFlow.Api\ActionFlow.Api.csproj") `
    -WorkingDirectory (Resolve-Path (Join-Path $PSScriptRoot "..")) `
    -PassThru `
    -WindowStyle Hidden `
    -RedirectStandardOutput $stdout `
    -RedirectStandardError $stderr

try {
    $ready = $false
    for ($attempt = 0; $attempt -lt 45; $attempt++) {
        if ($process.HasExited) { break }
        try {
            $health = Invoke-WebRequest -UseBasicParsing "http://127.0.0.1:5086/health" -TimeoutSec 2
            if ($health.StatusCode -eq 200) {
                $ready = $true
                break
            }
        } catch {
            Start-Sleep -Seconds 1
        }
    }

    if (-not $ready) {
        throw "The API did not become healthy. See deploy/api-validation*.log."
    }

    $swagger = Invoke-WebRequest -UseBasicParsing "http://127.0.0.1:5086/swagger/index.html"
    $loginBody = @{
        email = "admin@actionflow.local"
        password = $env:ADMIN_PASSWORD
        organizationId = $null
    } | ConvertTo-Json
    $login = Invoke-RestMethod `
        -Method Post `
        -Uri "http://127.0.0.1:5086/api/v1/auth/login" `
        -ContentType "application/json" `
        -Body $loginBody

    [pscustomobject]@{
        Health = $health.StatusCode
        Swagger = $swagger.StatusCode
        AccessTokenIssued = [bool]$login.accessToken
        RefreshTokenIssued = [bool]$login.refreshToken
    }
} finally {
    if (-not $process.HasExited) {
        Stop-Process -Id $process.Id
    }
}
