$ErrorActionPreference='Stop'
$dll=Join-Path $env:USERPROFILE '.nuget/packages/mysql.data/6.9.12/lib/net45/MySql.Data.dll'
if(-not(Test-Path -LiteralPath $dll)){throw 'SCRUM452_MYSQL_NET45_REQUIRED'}
Add-Type -Path $dll
$builder=New-Object MySql.Data.MySqlClient.MySqlConnectionStringBuilder($env:SCRUM307_MYSQL_CONNECTION_STRING)
if($builder.Server -notin @('localhost','127.0.0.1') -or $builder.Database -notmatch '^scrum452_e2e_[a-f0-9]{32}$'){throw 'SCRUM452_OWNED_LOCAL_DATABASE_REQUIRED'}
$statements=ConvertFrom-Json -InputObject ([Console]::In.ReadToEnd())
$connection=New-Object MySql.Data.MySqlClient.MySqlConnection($builder.ConnectionString)
try{
    $connection.Open()
    $index=0
    foreach($sql in $statements){
        $command=$connection.CreateCommand()
        try{$command.CommandTimeout=120;$command.CommandText=[string]$sql;[void]$command.ExecuteNonQuery()}
        catch{throw ('SCRUM452_BATCH_STATEMENT_FAILED_'+$index)}
        finally{$command.Dispose()}
        $index++
    }
    'SCRUM452_BATCH_OK'
}
finally{$connection.Dispose()}
