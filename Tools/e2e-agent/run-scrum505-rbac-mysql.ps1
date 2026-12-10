param(
 [Parameter(Mandatory=$true)][string]$PrivateConfigPath,
 [switch]$NoBuild,
 [ValidateRange(116,2147483647)][int]$MinimumTests=116
)
# Fixture externo de SCRUM-505. Nunca provisionar desde API, constructor o CI automático.
$ErrorActionPreference='Stop';$root=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
Push-Location -LiteralPath $root
$docs=Join-Path $root 'Docs/Administracion/Seguridad/Core/SCRUM-504-base-segura-consultas-rbac'
$fixtureName='scrum504_fixture_'+[Guid]::NewGuid().ToString('N').Substring(0,12)
$owner=[Guid]::NewGuid().ToString('N');$created=$false;$connection=$null;$phase='prevalidar'
$report=[ordered]@{issueKey='SCRUM-505';recordedAtUtc=[DateTime]::UtcNow.ToString('o');fixtureDatabase=$fixtureName;productionDatabaseWrites=0;fixtureDeleted=$false;outcome='failed'}
function Sql51([string]$sql){$cmd=$connection.CreateCommand();try{$cmd.CommandText=$sql;$cmd.CommandTimeout=30;return $cmd.ExecuteScalar()}finally{$cmd.Dispose()}}
try{
 Add-Type -Path (Join-Path $env:USERPROFILE '.nuget/packages/mysql.data/6.9.12/lib/net45/MySql.Data.dll')
 $cfg=Get-Content -LiteralPath $PrivateConfigPath -Raw | ConvertFrom-Json
 $b=[MySql.Data.MySqlClient.MySqlConnectionStringBuilder]::new($cfg.ConnectionStrings.MySqlConnection_DA)
 if($b.Server -notin @('localhost','127.0.0.1') -or $b.Database -ne 'docuarchi' -or $b.Port -ne 3306){throw 'SCRUM505_SCOPE_REJECTED'}
 $b.Database='mysql';$b.Pooling=$false
 $connection=[MySql.Data.MySqlClient.MySqlConnection]::new($b.ConnectionString);$connection.Open()
 $report.serverVersion=Sql51 'SELECT VERSION()'
 if($report.serverVersion -ne '5.1.37-community'){throw 'SCRUM505_VERSION_MISMATCH'}
 if((Sql51 "SELECT COUNT(*) FROM information_schema.SCHEMATA WHERE SCHEMA_NAME='$fixtureName'") -ne 0){throw 'SCRUM505_FIXTURE_EXISTS'}
 $phase='crear_fixture';[void](Sql51 "CREATE DATABASE $fixtureName CHARACTER SET latin1");$created=$true
 [void](Sql51 "CREATE TABLE $fixtureName.scrum504_fixture_owner(owner_key CHAR(32) NOT NULL PRIMARY KEY) ENGINE=InnoDB")
 [void](Sql51 "INSERT INTO $fixtureName.scrum504_fixture_owner VALUES('$owner')")
 $seed=[IO.File]::ReadAllText((Join-Path $docs 'evidencias/fixture/schema-seed.sql')).Replace('scrum504_fixture',$fixtureName)
 $script=[MySql.Data.MySqlClient.MySqlScript]::new($connection,$seed)
 $state=[pscustomobject]@{Failed=$false};$handler={param($sender,$args504) $args504.Ignore=$false;$state.Failed=$true}.GetNewClosure();$script.add_Error($handler)
 [void]$script.Execute();if($state.Failed){throw 'SCRUM505_SEED_FAILED'}
 $phase='ejecutar_pruebas';$b.Database=$fixtureName
 # El fixture compartido de SCRUM-504 conserva este nombre de variable por compatibilidad.
 $env:SCRUM504_FIXTURE_CONNECTION=$b.ConnectionString -replace '(?i)(ssl\s*mode\s*=\s*)none','$1Disabled'
 $results=Join-Path $root '.tmp/scrum505-mysql51-tests';[void][IO.Directory]::CreateDirectory($results)
 $testArgs=@('test','../DocuArchi.Api/tests/DocuArchi.Api.Tests/DocuArchi.Api.Tests.csproj','--no-restore',('-p:OutDir='+(Join-Path $root '.tmp/scrum505-build/')),'--filter','FullyQualifiedName~DocuArchi.Api.Tests.Administracion','--logger','trx;LogFileName=mysql51.trx','--results-directory',$results)
 if($NoBuild){$testArgs+='--no-build'}
 & dotnet @testArgs *> (Join-Path $results 'test-private.log')
 $testExit=$LASTEXITCODE
 if(Test-Path -LiteralPath (Join-Path $results 'mysql51.trx')){
  [xml]$trx=Get-Content -LiteralPath (Join-Path $results 'mysql51.trx') -Raw
  $c=$trx.TestRun.ResultSummary.Counters
  $report.tests=@{total=[int]$c.total;passed=[int]$c.passed;failed=[int]$c.failed;notExecuted=[int]$c.notExecuted}
  $report.cases=@($trx.TestRun.Results.UnitTestResult | ForEach-Object {@{name=$_.testName;outcome=$_.outcome}})
 }
 if($testExit -ne 0 -or $report.tests.passed -ne $report.tests.total -or $report.tests.total -lt $MinimumTests -or $report.tests.notExecuted -ne 0 -or $report.tests.failed -ne 0){throw 'SCRUM505_INTEGRATION_TESTS_FAILED'}
 $report.provider='MySql.Data 9.5 / IDbConnectionFactory / DapperCrudEngine / RbacUnidadTrabajo'
 $report.outcome='passed'
}catch{
 $report.failure=@{phase=$phase;type=$_.Exception.GetType().Name}
 if($_.Exception.Message -match '^SCRUM505_[A-Z_]+$'){$report.failure.code=$_.Exception.Message}
 $cause=$_.Exception;for($i=0;$i -lt 6 -and $cause;$i++){if($cause -is [MySql.Data.MySqlClient.MySqlException]){$report.failure.mysqlNumber=$cause.Number;break};$cause=$cause.InnerException}
}finally{
 Remove-Item Env:SCRUM504_FIXTURE_CONNECTION -ErrorAction SilentlyContinue
 if($created -and $connection -and $connection.State -eq 'Open'){
  try{
   if($fixtureName -notmatch '^scrum504_fixture_[a-f0-9]{12}$'){throw 'SCRUM505_INVALID_DROP_TARGET'}
   if((Sql51 "SELECT COUNT(*) FROM $fixtureName.scrum504_fixture_owner WHERE owner_key='$owner'") -ne 1){throw 'SCRUM505_FIXTURE_OWNER_MISMATCH'}
   [void](Sql51 "DROP DATABASE $fixtureName");$report.fixtureDeleted=$true
  }catch{$report.cleanupFailed=$true;$report.outcome='failed'}
 }
 if($connection){$connection.Dispose()}
 $report | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath (Join-Path $root 'openspec/changes/scrum-505-rbac-02-gestionar-perfiles-y-asignacione/evidencias/integracion-mysql51-real.json') -Encoding UTF8
 [PSCustomObject]$report | Select-Object outcome,serverVersion,tests,fixtureDeleted,failure | ConvertTo-Json -Depth 4
}
Pop-Location
if($report.outcome -ne 'passed'){exit 1}
