param([string]$Sql)

$ErrorActionPreference = 'Stop'
if ([string]::IsNullOrWhiteSpace($Sql)) { $Sql = [Console]::In.ReadToEnd() }
if ([string]::IsNullOrWhiteSpace($Sql)) { throw 'SQL command is required.' }

$dllPath = $env:SCRUM307_MYSQL_DATA_DLL
if ([string]::IsNullOrWhiteSpace($dllPath)) {
    $nugetRoot = Join-Path $env:USERPROFILE '.nuget\packages\mysql.data'
    if (Test-Path -LiteralPath $nugetRoot) {
        $dllPath = Get-ChildItem -LiteralPath $nugetRoot -Recurse -Filter MySql.Data.dll |
            Where-Object { $_.FullName -match '\\6\.9\.12\\lib\\net45\\' -or $_.FullName -match '\\6\.9\.12\\lib\\net40\\' -or $_.FullName -match '\\lib\\net48\\' } |
            Sort-Object FullName | Select-Object -First 1 -ExpandProperty FullName
    }
}
if (-not (Test-Path -LiteralPath $dllPath)) { throw "MySql.Data.dll not found: $dllPath" }
Add-Type -Path $dllPath -ErrorAction Stop

$connectionString = $env:SCRUM307_MYSQL_CONNECTION_STRING
if ([string]::IsNullOrWhiteSpace($connectionString)) { throw 'SCRUM307_MYSQL_CONNECTION_STRING is required.' }
$connection = [MySql.Data.MySqlClient.MySqlConnection]::new($connectionString)
$command = $connection.CreateCommand()
$command.CommandText = $Sql
$command.CommandTimeout = 120
try {
    $connection.Open()
    $affected = $command.ExecuteNonQuery()
    [Console]::Out.WriteLine("$affected`t$($command.LastInsertedId)")
}
finally {
    $command.Dispose()
    $connection.Dispose()
}
