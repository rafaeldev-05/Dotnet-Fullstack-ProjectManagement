$ErrorActionPreference = "Stop"
Get-Content (Join-Path $PSScriptRoot "..\.env") | ForEach-Object {
    if ($_ -match "^([^#=]+)=(.*)$") { Set-Item -Path "env:$($matches[1])" -Value $matches[2] }
}
$env:ConnectionStrings__Default="Host=localhost;Port=$env:POSTGRES_PORT;Database=$env:POSTGRES_DATABASE;Username=$env:POSTGRES_USER;Password=$env:POSTGRES_PASSWORD"
$env:Jwt__Key=$env:JWT_KEY
$env:Seed__AdminPassword=$env:ADMIN_PASSWORD
$env:ASPNETCORE_URLS="http://127.0.0.1:5087"
$root=Resolve-Path (Join-Path $PSScriptRoot "..")
$process=Start-Process dotnet -ArgumentList @("run","--no-build","--no-launch-profile","--project","backend\src\ActionFlow.Api\ActionFlow.Api.csproj") -WorkingDirectory $root -PassThru -WindowStyle Hidden -RedirectStandardOutput (Join-Path $PSScriptRoot "phase2.log") -RedirectStandardError (Join-Path $PSScriptRoot "phase2-error.log")
function Json($value){$value|ConvertTo-Json -Depth 8}
function Call($method,$path,$body=$null,$token=$null){
    $headers=@{};if($token){$headers.Authorization="Bearer $token"}
    $args=@{Method=$method;Uri="http://127.0.0.1:5087$path";Headers=$headers;ContentType="application/json"}
    if($null-ne $body){$args.Body=Json $body}
    Invoke-RestMethod @args
}
try {
    for($i=0;$i-lt 40;$i++){try{Invoke-WebRequest -UseBasicParsing "http://127.0.0.1:5087/health"|Out-Null;break}catch{Start-Sleep 1}}
    $login=Call Post "/api/v1/auth/login" @{email="admin@actionflow.local";password=$env:ADMIN_PASSWORD;organizationId=$null}
    $me=Call Get "/api/v1/auth/me" $null $login.accessToken
    $rotated=Call Post "/api/v1/auth/refresh" @{refreshToken=$login.refreshToken}
    $suffix=[Guid]::NewGuid().ToString("N").Substring(0,8)
    $org=Call Post "/api/v1/organizations" @{name="Phase 2 $suffix";slug="phase-2-$suffix";version=0} $rotated.accessToken
    $switched=Call Post "/api/v1/auth/switch-organization" @{organizationId=$org.id} $rotated.accessToken
    $team=Call Post "/api/v1/teams" @{name="Delivery $suffix";leaderId=$me.id;version=0} $switched.accessToken
    $start=[DateTime]::UtcNow.Date.AddDays(1);$due=$start.AddDays(30)
    $project=Call Post "/api/v1/projects" @{code="P-$suffix";name="Project $suffix";description="Phase 2 validation";managerId=$me.id;teamId=$team.id;startDate=$start.ToString("o");dueDate=$due.ToString("o");budget=1000;version=0} $switched.accessToken
    $milestone=Call Post "/api/v1/projects/$($project.id)/milestones" @{name="Launch";dueDate=$start.AddDays(10).ToString("o");position=1;version=0} $switched.accessToken
    $first=Call Put "/api/v1/projects/$($project.id)" @{code=$project.code;name="First update";description=$project.description;managerId=$project.managerId;teamId=$project.teamId;startDate=$project.startDate;dueDate=$project.dueDate;budget=$project.budget;version=$project.version} $switched.accessToken
    $conflict=0
    try{Call Put "/api/v1/projects/$($project.id)" @{code=$project.code;name="Stale update";description=$project.description;managerId=$project.managerId;teamId=$project.teamId;startDate=$project.startDate;dueDate=$project.dueDate;budget=$project.budget;version=$project.version} $switched.accessToken|Out-Null}catch{$conflict=[int]$_.Exception.Response.StatusCode}
    $audit=Call Get "/api/v1/audit?page=1&pageSize=50" $null $switched.accessToken
    [pscustomobject]@{Health=200;Login=[bool]$login.accessToken;Refresh=[bool]$rotated.accessToken;Organization=$org.id;Team=$team.id;Project=$project.id;Milestone=$milestone.id;ConcurrencyStatus=$conflict;FirstUpdatePreserved=$first.name;AuditRecords=$audit.total}
} finally {
    if(-not $process.HasExited){Stop-Process -Id $process.Id}
}
