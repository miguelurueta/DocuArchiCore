param(
    [string]$Sql,
    [ValidateSet('Tsv', 'JsonHex')]
    [string]$OutputFormat = 'Tsv'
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

try {
    Add-Type -Path $dllPath -ErrorAction Stop
}
catch [System.Reflection.ReflectionTypeLoadException] {
    # Windows PowerShell puede no cargar MySql.Data netstandard desde el SDK .NET.
    # En ese caso reutiliza el cliente MySQL instalado, sin cambiar el contrato del runner.
    if ($OutputFormat -eq 'JsonHex') {
        throw 'JsonHex requires a compatible MySql.Data.dll; CLI fallback cannot preserve typed values.'
    }
    $mysql = $env:MYSQL_CLI_PATH
    if ([string]::IsNullOrWhiteSpace($mysql)) {
        $mysqlCommand = Get-Command mysql.exe -ErrorAction SilentlyContinue
        if ($mysqlCommand) { $mysql = $mysqlCommand.Source }
    }
    if ([string]::IsNullOrWhiteSpace($mysql)) {
        throw "MySql.Data.dll no pudo cargarse y mysql.exe no esta disponible."
    }
    $oldMysqlPwd = $env:MYSQL_PWD
    try {
        $env:MYSQL_PWD = $env:SCRUM307_MYSQL_PASSWORD
        & $mysql --batch --raw --skip-column-names --host=$env:SCRUM307_MYSQL_HOST --user=$env:SCRUM307_MYSQL_USER --database=$env:SCRUM307_MYSQL_DATABASE --execute=$Sql
        if ($LASTEXITCODE -ne 0) { throw "mysql.exe devolvio codigo $LASTEXITCODE." }
    }
    finally {
        $env:MYSQL_PWD = $oldMysqlPwd
    }
    exit 0
}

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
        if ($OutputFormat -eq 'JsonHex') {
            # Serialize on the client: legacy MySQL 5.1 has no JSON_OBJECT.
            # Preserve DBNull, empty strings, control characters and column names.
            $row = [ordered]@{}
            for ($i = 0; $i -lt $reader.FieldCount; $i++) {
                $value = $null
                if (-not $reader.IsDBNull($i)) {
                    $value = $reader.GetValue($i)
                    if ($value -is [DateTime]) {
                        $format = 'yyyy-MM-dd HH:mm:ss.ffffff'
                        if ($reader.GetDataTypeName($i) -eq 'DATE') { $format = 'yyyy-MM-dd' }
                        $value = $value.ToString($format, [Globalization.CultureInfo]::InvariantCulture)
                    }
                }
                $row[$reader.GetName($i)] = $value
            }
            $json = ConvertTo-Json -InputObject $row -Compress -Depth 8
            $hex = [BitConverter]::ToString([Text.Encoding]::UTF8.GetBytes($json)).Replace('-', '')
            [Console]::Out.WriteLine($hex)
            continue
        }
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
