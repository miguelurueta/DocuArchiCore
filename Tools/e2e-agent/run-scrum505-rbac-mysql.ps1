param(
 [Parameter(Mandatory=$true)][string]$PrivateConfigPath,
 [switch]$NoBuild,
 [ValidateRange(206,2147483647)][int]$MinimumTests=206,
 [string]$RealLoginConfigPath,
 [string]$HostPrivateConfigPath
)
# Fixture externo de SCRUM-505. Nunca provisionar desde API, constructor o CI automático.
$ErrorActionPreference='Stop';$root=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
Push-Location -LiteralPath $root
$docs=Join-Path $root 'Docs/Administracion/Seguridad/Core/SCRUM-504-base-segura-consultas-rbac'
$fixtureName='scrum504_fixture_'+[Guid]::NewGuid().ToString('N').Substring(0,12)
$owner=[Guid]::NewGuid().ToString('N');$created=$false;$connection=$null;$phase='prevalidar'
$report=[ordered]@{issueKey='SCRUM-505';recordedAtUtc=[DateTime]::UtcNow.ToString('o');fixtureDatabase=$fixtureName;productionDatabaseWrites=0;fixtureDeleted=$false;outcome='failed'}
$httpReport=$null;$fixturePrivatePath=$null;$httpPrivateResult=$null
function Sql51([string]$sql){$cmd=$connection.CreateCommand();try{$cmd.CommandText=$sql;$cmd.CommandTimeout=30;return $cmd.ExecuteScalar()}finally{$cmd.Dispose()}}
try{
 if([string]::IsNullOrWhiteSpace($RealLoginConfigPath) -ne [string]::IsNullOrWhiteSpace($HostPrivateConfigPath)){throw 'SCRUM505_HTTP_CONFIGURATION_PAIR_REQUIRED'}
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
 $previousNativePreference=$ErrorActionPreference
 try {
  # stderr de xUnit no debe abortar antes de recoger el TRX y el exit code.
  $ErrorActionPreference='Continue'
  & dotnet @testArgs *> (Join-Path $results 'test-private.log')
  $testExit=$LASTEXITCODE
 } finally { $ErrorActionPreference=$previousNativePreference }
 if(Test-Path -LiteralPath (Join-Path $results 'mysql51.trx')){
  [xml]$trx=Get-Content -LiteralPath (Join-Path $results 'mysql51.trx') -Raw
  $c=$trx.TestRun.ResultSummary.Counters
  $report.tests=@{total=[int]$c.total;passed=[int]$c.passed;failed=[int]$c.failed;notExecuted=[int]$c.notExecuted}
  $report.cases=@($trx.TestRun.Results.UnitTestResult | ForEach-Object {@{name=$_.testName;outcome=$_.outcome}})
 }
 if($testExit -ne 0 -or $report.tests.passed -ne $report.tests.total -or $report.tests.total -lt $MinimumTests -or $report.tests.notExecuted -ne 0 -or $report.tests.failed -ne 0){throw 'SCRUM505_INTEGRATION_TESTS_FAILED'}
 if(-not [string]::IsNullOrWhiteSpace($RealLoginConfigPath)){
  $phase='http_tcp_login_real'
  # El programa HTTP solo recibe una conexión al fixture marcado. Todas las conexiones
  # del host aislado se sustituyen; los únicos logins salen al host real configurado.
  $runtime=Join-Path $results ('http-'+$owner);[void][IO.Directory]::CreateDirectory($runtime)
  $fixturePrivatePath=Join-Path $runtime 'fixture-private.json';$httpPrivateResult=Join-Path $runtime 'http-result-private.json'
  [PSCustomObject]@{database=$fixtureName;owner=$owner;connection=$env:SCRUM504_FIXTURE_CONNECTION} | ConvertTo-Json | Set-Content -LiteralPath $fixturePrivatePath -Encoding UTF8
  & node Tools/e2e-agent/run-scrum505-rbac-http.cjs $fixturePrivatePath ([IO.Path]::GetFullPath($RealLoginConfigPath)) ([IO.Path]::GetFullPath($HostPrivateConfigPath)) *> (Join-Path $runtime 'runner-private.log')
  $httpExit=$LASTEXITCODE
  if(Test-Path -LiteralPath $httpPrivateResult){$httpReport=Get-Content -LiteralPath $httpPrivateResult -Raw | ConvertFrom-Json}
  if($httpExit -ne 0 -or $null -eq $httpReport -or $httpReport.outcome -ne 'passed' -or @($httpReport.apis).Count -ne 16 -or -not $httpReport.hostStopped){throw 'SCRUM505_HTTP_REAL_FAILED'}
  $phase='verificar_persistencia_http'
  $profileCode=[string]$httpReport.profileCode
  if($profileCode -notmatch '^E2E505_[A-F0-9]{12}$'){throw 'SCRUM505_HTTP_PROFILE_INVALID'}
  $databaseAssertions=New-Object System.Collections.Generic.List[object]
  foreach($expected in @($httpReport.durableExpectations)){
   $key=[string]$expected.key
   if($key -notmatch '^[a-f0-9]{8}-[a-f0-9]{4}-[a-f0-9]{4}-[a-f0-9]{4}-[a-f0-9]{12}$' -or $expected.operation -notin @('crear','editar','activar','asignar','revocar','desactivar')){throw 'SCRUM505_HTTP_EXPECTATION_INVALID'}
   $count=Sql51 "SELECT COUNT(*) FROM $fixtureName.adm_rbac_gestion_evento WHERE clave_idempotencia='$key' AND perfil_codigo='$profileCode' AND id_actor=141 AND operacion='$($expected.operation)' AND cambio_aplicado=1 AND estado_anterior='$($expected.before)' AND estado_actual='$($expected.after)' AND estado_http=$([int]$expected.httpStatus)"
   if($count -ne 1){throw 'SCRUM505_HTTP_DURABLE_EVENT_MISMATCH'}
   $stored=Sql51 "SELECT resultado_json FROM $fixtureName.adm_rbac_gestion_evento WHERE clave_idempotencia='$key'"
   $durable=$stored | ConvertFrom-Json
   if(-not $durable.CambioAplicado -or $durable.EstadoAnterior -ne $expected.before -or $durable.EstadoActual -ne $expected.after -or $durable.UsuariosAfectados -ne 0 -or $durable.RequiereNuevoLogin){throw 'SCRUM505_HTTP_DURABLE_RESULT_MISMATCH'}
   $databaseAssertions.Add([PSCustomObject]@{api=$expected.api;eventCount=1;actorVerified=141;statesVerified=$true;originalHttpVerified=$true;effectiveImpactVerified=0})
  }
  if((Sql51 "SELECT COUNT(*) FROM $fixtureName.adm_perfil WHERE codigo='$profileCode' AND nombre='Perfil E2E editado' AND descripcion='Actualizacion verificada' AND activo=0 AND creado_por=141 AND actualizado_por=141") -ne 1){throw 'SCRUM505_HTTP_PROFILE_STATE_MISMATCH'}
  if((Sql51 "SELECT COUNT(*) FROM $fixtureName.adm_usuario_perfil up JOIN $fixtureName.adm_perfil p ON p.id_perfil=up.id_perfil WHERE p.codigo='$profileCode' AND up.id_Remit_Dest_Int=142 AND up.activo=0 AND up.asignado_por=141 AND up.revocado_por=141 AND up.asignado_en IS NOT NULL AND up.revocado_en IS NOT NULL") -ne 1){throw 'SCRUM505_HTTP_MEMBERSHIP_STATE_MISMATCH'}
  if((Sql51 "SELECT COUNT(*) FROM $fixtureName.adm_rbac_gestion_evento WHERE perfil_codigo='$profileCode'") -ne 6){throw 'SCRUM505_HTTP_EVENT_COUNT_MISMATCH'}
  if((Sql51 "SELECT COUNT(DISTINCT pe.codigo) FROM $fixtureName.adm_usuario_perfil up JOIN $fixtureName.adm_perfil p ON p.id_perfil=up.id_perfil JOIN $fixtureName.adm_perfil_permiso pp ON pp.id_perfil=p.id_perfil JOIN $fixtureName.adm_permiso pe ON pe.id_permiso=pp.id_permiso WHERE up.id_Remit_Dest_Int=142 AND up.activo=1 AND p.activo=1 AND pp.activo=1 AND pe.activo=1 AND pe.codigo='ADM_MENU_VER'") -ne 1){throw 'SCRUM505_HTTP_OTHER_PROFILES_CHANGED'}
  $httpReport | Add-Member -NotePropertyName databaseAssertions -NotePropertyValue @($databaseAssertions.ToArray())
  $httpReport | Add-Member -NotePropertyName finalProfileAndMembershipVerified -NotePropertyValue $true
  $httpReport | Add-Member -NotePropertyName otherProfilesPreserved -NotePropertyValue $true
  # El informe versionable no incluye claves de idempotencia ni código aleatorio del recurso.
  $httpReport.PSObject.Properties.Remove('durableExpectations');$httpReport.PSObject.Properties.Remove('profileCode')
  $report.httpReal=@{outcome='passed';apis=16;commands=6;queries=10;requests=@($httpReport.steps).Count;authentication='login-real';mocks=$false}
 }
 $report.provider='MySql.Data 9.5 / IDbConnectionFactory / DapperCrudEngine / RbacUnidadTrabajo'
 $report.outcome='passed'
}catch{
 $report.failure=@{phase=$phase;type=$_.Exception.GetType().Name}
 if($_.Exception.Message -match '^SCRUM505_[A-Z_]+$'){$report.failure.code=$_.Exception.Message}
 $cause=$_.Exception;for($i=0;$i -lt 6 -and $cause;$i++){if($cause -is [MySql.Data.MySqlClient.MySqlException]){$report.failure.mysqlNumber=$cause.Number;break};$cause=$cause.InnerException}
}finally{
 if($fixturePrivatePath -and (Test-Path -LiteralPath $fixturePrivatePath)){Remove-Item -LiteralPath $fixturePrivatePath -Force}
 if($httpPrivateResult -and (Test-Path -LiteralPath $httpPrivateResult)){Remove-Item -LiteralPath $httpPrivateResult -Force}
 Remove-Item Env:SCRUM504_FIXTURE_CONNECTION -ErrorAction SilentlyContinue
 if($created -and $connection -and $connection.State -eq 'Open'){
  try{
   if($fixtureName -notmatch '^scrum504_fixture_[a-f0-9]{12}$'){throw 'SCRUM505_INVALID_DROP_TARGET'}
   if((Sql51 "SELECT COUNT(*) FROM $fixtureName.scrum504_fixture_owner WHERE owner_key='$owner'") -ne 1){throw 'SCRUM505_FIXTURE_OWNER_MISMATCH'}
   [void](Sql51 "DROP DATABASE $fixtureName");$report.fixtureDeleted=$true
  }catch{$report.cleanupFailed=$true;$report.outcome='failed'}
 }
 if($connection){$connection.Dispose()}
 if($null -ne $httpReport){
  if($httpReport.PSObject.Properties.Name -contains 'durableExpectations'){$httpReport.PSObject.Properties.Remove('durableExpectations')}
  if($httpReport.PSObject.Properties.Name -contains 'profileCode'){$httpReport.PSObject.Properties.Remove('profileCode')}
  if($report.outcome -ne 'passed'){$httpReport.outcome='failed'}
  $httpReport | Add-Member -NotePropertyName fixtureDeleted -NotePropertyValue ([bool]$report.fixtureDeleted) -Force
  $httpReport | ConvertTo-Json -Depth 10 | Set-Content -LiteralPath (Join-Path $root 'Docs/Administracion/Seguridad/Core/SCRUM-505-gestion-perfiles-usuarios-rbac/evidencias/e2e-http-por-api.json') -Encoding UTF8
 }
 $report | ConvertTo-Json -Depth 8 | Set-Content -LiteralPath (Join-Path $root 'openspec/changes/scrum-505-rbac-02-gestionar-perfiles-y-asignacione/evidencias/integracion-mysql51-real.json') -Encoding UTF8
 [PSCustomObject]$report | Select-Object outcome,serverVersion,tests,httpReal,fixtureDeleted,failure | ConvertTo-Json -Depth 4
}
Pop-Location
if($report.outcome -ne 'passed'){exit 1}
