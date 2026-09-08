param(
    [string]$Sql
)

$ErrorActionPreference = 'Stop'

if ([string]::IsNullOrWhiteSpace($Sql)) {
    $Sql = [Console]::In.ReadToEnd()
}

if ([string]::IsNullOrWhiteSpace($Sql)) {
    throw 'SQL query is required.'
}

$dllPath = $env:SCRUM307_MYSQL_DATA_DLL
if ([string]::IsNullOrWhiteSpace($dllPath)) {
    $nugetRoot = Join-Path $env:USERPROFILE '.nuget\packages\mysql.data'
    if (Test-Path -LiteralPath $nugetRoot) {
        $dllPath = Get-ChildItem -LiteralPath $nugetRoot -Recurse -Filter MySql.Data.dll |
            Where-Object { $_.FullName -match '\\6\.9\.12\\lib\\net45\\' -or $_.FullName -match '\\6\.9\.12\\lib\\net40\\' -or $_.FullName -match '\\lib\\net48\\' } |
            Sort-Object FullName |
            Select-Object -First 1 -ExpandProperty FullName
    }

    if ([string]::IsNullOrWhiteSpace($dllPath)) {
        $repoRoot = Resolve-Path (Join-Path $PSScriptRoot '..\..\..')
        $dllPath = Join-Path $repoRoot '..\DocuArchi.Api\bin\Debug\net10.0\MySql.Data.dll'
    }
}

if (-not (Test-Path -LiteralPath $dllPath)) {
    throw "MySql.Data.dll not found: $dllPath"
}

$connectionString = $env:SCRUM307_MYSQL_CONNECTION_STRING
if ([string]::IsNullOrWhiteSpace($connectionString)) {
    foreach ($required in @('SCRUM307_MYSQL_HOST', 'SCRUM307_MYSQL_USER', 'SCRUM307_MYSQL_PASSWORD', 'SCRUM307_MYSQL_DATABASE')) {
        if ([string]::IsNullOrWhiteSpace([Environment]::GetEnvironmentVariable($required))) {
            throw "Missing environment variable: $required"
        }
    }

    $connectionString = "server=$env:SCRUM307_MYSQL_HOST;database=$env:SCRUM307_MYSQL_DATABASE;uid=$env:SCRUM307_MYSQL_USER;pwd=$env:SCRUM307_MYSQL_PASSWORD;SslMode=none;Allow User Variables=True;"
}

Add-Type -Path $dllPath

$connection = [MySql.Data.MySqlClient.MySqlConnection]::new($connectionString)
$command = $connection.CreateCommand()
$command.CommandText = $Sql
$timeoutSeconds = 120
if (-not [string]::IsNullOrWhiteSpace($env:SCRUM307_MYSQL_COMMAND_TIMEOUT_SECONDS)) {
    $timeoutSeconds = [int]$env:SCRUM307_MYSQL_COMMAND_TIMEOUT_SECONDS
}
$command.CommandTimeout = [Math]::Max(30, $timeoutSeconds)

try {
    $connection.Open()
    $reader = $command.ExecuteReader()
    while ($reader.Read()) {
        $values = @()
        for ($i = 0; $i -lt $reader.FieldCount; $i++) {
            if ($reader.IsDBNull($i)) {
                $values += ''
            } else {
                $values += [string]$reader.GetValue($i)
            }
        }

        [Console]::Out.WriteLine(($values -join "`t"))
    }
}
finally {
    if ($reader) {
        $reader.Dispose()
    }

    $command.Dispose()
    $connection.Dispose()
}
