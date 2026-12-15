$ErrorActionPreference = 'Stop'
$request = ConvertFrom-Json -InputObject ([Console]::In.ReadToEnd())
$ownedDatabase = [string]$request.database
if ($ownedDatabase -cnotmatch '^scrum509_sql_[a-f0-9]{32}$') { throw 'SCRUM509_OWNED_DATABASE_REQUIRED' }
$dll = Join-Path $env:USERPROFILE '.nuget/packages/mysql.data/6.9.12/lib/net45/MySql.Data.dll'
if (-not (Test-Path -LiteralPath $dll)) { throw 'SCRUM509_MYSQL_NET45_REQUIRED' }
Add-Type -Path $dll
$builder = New-Object MySql.Data.MySqlClient.MySqlConnectionStringBuilder($env:SCRUM509_MYSQL_ADMIN_CONNECTION)
if ($builder.Server -notin @('localhost', '127.0.0.1')) { throw 'SCRUM509_LOCAL_SERVER_REQUIRED' }
if ($builder.Database -ceq $ownedDatabase) { throw 'SCRUM509_SOURCE_AND_FIXTURE_MUST_DIFFER' }
$builder.Database = ''
$builder.Pooling = $false
$builder.AllowUserVariables = $true
$connection = New-Object MySql.Data.MySqlClient.MySqlConnection($builder.ConnectionString)
$results = New-Object 'System.Collections.Generic.List[object]'
$report = [ordered]@{ database = $ownedDatabase; mode = $request.mode; success = $false; statements = $results }
try {
    $connection.Open()
    if ($request.mode -eq 'create' -or $request.mode -eq 'drop') {
        $command = $connection.CreateCommand()
        try {
            # The identifier is validated above; creation refuses an existing schema.
            if ($request.mode -eq 'create') { $command.CommandText = "CREATE DATABASE ``$ownedDatabase`` CHARACTER SET latin1 COLLATE latin1_swedish_ci" }
            else { $command.CommandText = "DROP DATABASE ``$ownedDatabase``" }
            [void]$command.ExecuteNonQuery()
        } finally { $command.Dispose() }
    } elseif ($request.mode -eq 'batch') {
        $connection.ChangeDatabase($ownedDatabase)
        $index = 0
        foreach ($sql in $request.statements) {
            $command = $connection.CreateCommand()
            try {
                $command.CommandTimeout = 60
                $command.CommandText = [string]$sql
                $reader = $command.ExecuteReader()
                $rows = New-Object 'System.Collections.Generic.List[object]'
                try {
                    do {
                        while ($reader.Read()) {
                            $row = [ordered]@{}
                            for ($column = 0; $column -lt $reader.FieldCount; $column++) {
                                $value = $reader.GetValue($column)
                                if ($value -is [DBNull]) { $value = $null }
                                elseif ($value -is [DateTime]) { $value = $value.ToString('yyyy-MM-dd HH:mm:ss') }
                                $row[$reader.GetName($column)] = $value
                            }
                            $rows.Add($row)
                        }
                    } while ($reader.NextResult())
                    $affected = $reader.RecordsAffected
                } finally { $reader.Dispose() }
                $results.Add([ordered]@{ index = $index; affected = $affected; rows = $rows })
            } catch {
                # Do not expose provider messages, connection strings or SQL from exceptions.
                $cause = $_.Exception
                while ($cause.InnerException) { $cause = $cause.InnerException }
                $report.failedIndex = $index
                $report.errorNumber = if ($cause -is [MySql.Data.MySqlClient.MySqlException]) { $cause.Number } else { $null }
                $rollback = $connection.CreateCommand()
                try { $rollback.CommandText = 'ROLLBACK'; [void]$rollback.ExecuteNonQuery(); $report.rollbackExecuted = $true }
                finally { $rollback.Dispose() }
                break
            } finally { $command.Dispose() }
            $index++
        }
        if ($report.Contains('failedIndex')) { [Console]::Out.WriteLine(($report | ConvertTo-Json -Depth 20 -Compress)); exit 0 }
    } else { throw 'SCRUM509_INVALID_MODE' }
    $report.success = $true
    [Console]::Out.WriteLine(($report | ConvertTo-Json -Depth 20 -Compress))
} finally { $connection.Dispose() }
