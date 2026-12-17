$ErrorActionPreference='Stop'
$workspace=Split-Path $PSScriptRoot -Parent
$pointer=Get-Content -LiteralPath (Join-Path $PSScriptRoot 'scrum509-aplicacion-actual.json') -Raw | ConvertFrom-Json
$request=Get-Content -LiteralPath $pointer.request -Raw | ConvertFrom-Json
if($request.database -cne 'docuarchi' -or $request.port -ne 3306 -or $request.actor -ne 141 -or $request.mode -notin @('catalogo','concesiones')){throw 'Destino no autorizado'}
if((Get-FileHash -LiteralPath $request.source -Algorithm SHA256).Hash -ne $request.sourceSha256 -or (Get-FileHash -LiteralPath $request.configuredFile -Algorithm SHA256).Hash -ne $request.configuredSha256){throw 'Cambiaron los SQL revisados'}
Add-Type -Path (Join-Path $env:USERPROFILE '.nuget/packages/mysql.data/6.9.12/lib/net45/MySql.Data.dll')
$builder=New-Object MySql.Data.MySqlClient.MySqlConnectionStringBuilder($env:SCRUM509_MYSQL_ADMIN_CONNECTION)
if($builder.Server -notin @('localhost','127.0.0.1') -or $builder.Database -cne 'docuarchi' -or $builder.Port -ne 3306){throw 'Se requiere conexion local docuarchi:3306'}
$builder.Pooling=$false
$builder.AllowUserVariables=$true
$builder.ConnectionTimeout=15
$script:connection=New-Object MySql.Data.MySqlClient.MySqlConnection($builder.ConnectionString)
$results=New-Object 'System.Collections.Generic.List[object]'
$codes=@('ADM_PROCESAMIENTO_ALMACENAMIENTO_CONSULTAR','ADM_PROCESAMIENTO_ALMACENAMIENTO_CONFIGURAR','ADM_PROCESAMIENTO_ALMACENAMIENTO_OPERAR')
$report=[ordered]@{issue='SCRUM-509';mode=$request.mode;database='docuarchi';port=3306;actor=141;startedAtUtc=[DateTime]::UtcNow.ToString('o');success=$false;commitExecuted=$false;inputs=$pointer.request;configuredSha256=$request.configuredSha256;outputs=$results}

function Execute-Statement([string]$sql){
 $command=$script:connection.CreateCommand()
 try{
  $command.CommandText=$sql;$command.CommandTimeout=30
  $reader=$command.ExecuteReader();$rows=New-Object 'System.Collections.Generic.List[object]'
  try{
   do{
    while($reader.Read()){
     $row=[ordered]@{}
     for($column=0;$column -lt $reader.FieldCount;$column++){
      $value=$reader.GetValue($column)
      if($value -is [DBNull]){$value=$null}elseif($value -is [DateTime]){$value=$value.ToString('yyyy-MM-dd HH:mm:ss.ffffff')}
      $row[$reader.GetName($column)]=$value
     }
     $rows.Add([pscustomobject]$row)
    }
   }while($reader.NextResult())
   $affected=$reader.RecordsAffected
  }finally{$reader.Dispose()}
  return [pscustomobject]@{affected=$affected;rows=@($rows.ToArray())}
 }finally{$command.Dispose()}
}
function Save-Json([string]$name,$value){[IO.File]::WriteAllText((Join-Path $request.evidenceDirectory $name),($value | ConvertTo-Json -Depth 35),(New-Object Text.UTF8Encoding($false)))}
function Snapshot {
 $state=[ordered]@{}
 foreach($entry in @(
  @('adm_permiso','id_permiso'),@('adm_perfil','id_perfil'),@('adm_perfil_permiso','id_perfil,id_permiso'),
  @('adm_usuario_perfil','id_Remit_Dest_Int,id_perfil'),@('adm_menu_permiso','id_menu_principal,id_permiso')
 )){$state[$entry[0]]=@((Execute-Statement ('SELECT * FROM '+$entry[0]+' ORDER BY '+$entry[1])).rows)}
 return [pscustomobject]$state
}
function Same($left,$right){return ((ConvertTo-Json -InputObject $left -Depth 25 -Compress) -ceq (ConvertTo-Json -InputObject $right -Depth 25 -Compress))}
function Verify-Changes($before,$after){
 foreach($table in @('adm_perfil','adm_usuario_perfil','adm_menu_permiso')){
  if(-not (Same $before.$table $after.$table)){throw ('Cambio ajeno: '+$table)}
 }
 if($request.mode -eq 'catalogo'){
  if(-not (Same $before.adm_perfil_permiso $after.adm_perfil_permiso)){throw 'El registro concedio permisos'}
  $oldById=@{};foreach($row in $before.adm_permiso){$oldById[[string]$row.id_permiso]=$row}
  foreach($row in $after.adm_permiso){
   if($oldById.ContainsKey([string]$row.id_permiso)){
    if(-not (Same $oldById[[string]$row.id_permiso] $row)){throw 'Se modifico un permiso previo'}
   }elseif($row.codigo -notin $codes -or $row.creado_por -ne 141 -or -not $row.activo){throw 'Insercion fuera del alcance autorizado'}
  }
  if(@($after.adm_permiso).Count -lt @($before.adm_permiso).Count){throw 'Falta permiso anterior'}
  if(@($after.adm_permiso | Where-Object {$_.codigo -cin $codes -and $_.activo}).Count -ne 3){throw 'No quedaron los tres permisos activos'}
 }else{
  if(-not (Same $before.adm_permiso $after.adm_permiso)){throw 'La concesion modifico el catalogo'}
  $profile=([string]$request.settings.admon_perfil_codigo).Trim("'")
  if($profile -ceq 'ADMIN_SEGURIDAD_RBAC'){throw 'Perfil reservado fuera de alcance'}
  $target=@($after.adm_perfil | Where-Object {$_.codigo -ceq $profile -and $_.activo})
  if($target.Count -ne 1){throw 'Perfil destinatario inexistente o inactivo'}
  $selected=@()
  foreach($flag in @('consultar','configurar','operar')){
   $property='admon_conceder_'+$flag
   if($request.settings.$property -eq '1'){$selected+=@($after.adm_permiso | Where-Object {$_.codigo -ceq ('ADM_PROCESAMIENTO_ALMACENAMIENTO_'+$flag.ToUpperInvariant())}).id_permiso}
  }
  $oldByKey=@{};foreach($row in $before.adm_perfil_permiso){$oldByKey[([string]$row.id_perfil+':'+$row.id_permiso)]=$row}
  foreach($row in $after.adm_perfil_permiso){
   $key=[string]$row.id_perfil+':'+$row.id_permiso
   if($oldByKey.ContainsKey($key)){if(-not (Same $oldByKey[$key] $row)){throw 'Se modifico una concesion previa'}}
   elseif($row.id_perfil -ne $target[0].id_perfil -or $row.id_permiso -notin $selected -or $row.asignado_por -ne 141 -or -not $row.activo){throw 'Concesion fuera del alcance autorizado'}
  }
  if(@($after.adm_perfil_permiso).Count -lt @($before.adm_perfil_permiso).Count){throw 'Falta concesion anterior'}
  foreach($id in $selected){if(@($after.adm_perfil_permiso | Where-Object {$_.id_perfil -eq $target[0].id_perfil -and $_.id_permiso -eq $id -and $_.activo}).Count -ne 1){throw 'Falta capacidad seleccionada'}}
 }
}
try{
 $script:connection.Open()
 $identity=(Execute-Statement 'SELECT DATABASE() AS database_name,VERSION() AS version,@@port AS port').rows[0]
 if($identity.database_name -cne 'docuarchi' -or $identity.port -ne 3306){throw 'Identidad del servidor inesperada'}
 $report.server=$identity
 $before=Snapshot;Save-Json 'antes.json' $before
 $index=0
 foreach($sql in $request.statements){
  if([string]$sql -ceq 'COMMIT'){
   $pending=Snapshot;Verify-Changes $before $pending;Save-Json 'pendiente-commit.json' $pending
  }
  $result=Execute-Statement $sql
  $results.Add([pscustomobject]@{index=$index;input=$sql;affected=$result.affected;rows=$result.rows})
  if([string]$sql -ceq 'COMMIT'){$report.commitExecuted=$true}
  $index++
 }
 $after=Snapshot;Save-Json 'despues.json' $after;Verify-Changes $before $after
 $script:connection.Dispose()
 $script:connection=New-Object MySql.Data.MySqlClient.MySqlConnection($builder.ConnectionString)
 $script:connection.Open()
 $independent=Snapshot;Save-Json 'conexion-independiente.json' $independent
 if(-not (Same $after $independent)){throw 'Verificacion independiente distinta al estado confirmado'}
 $report.independentConnectionVerified=$true
 $report.insertedPermissions=@($after.adm_permiso).Count-@($before.adm_permiso).Count
 $report.insertedGrants=@($after.adm_perfil_permiso).Count-@($before.adm_perfil_permiso).Count
 $report.success=$true
}catch{
 $cause=$_.Exception;while($cause.InnerException){$cause=$cause.InnerException}
 $report.failedIndex=$index
 $report.errorNumber=if($cause -is [MySql.Data.MySqlClient.MySqlException]){$cause.Number}else{$null}
 $report.errorCode='APPLICATION_OR_VERIFICATION_FAILED_INSPECT_INPUTS_AND_OUTPUTS'
 try{[void](Execute-Statement 'ROLLBACK');$report.rollbackExecuted=$true}catch{}
}finally{
 $script:connection.Dispose()
 $report.finishedAtUtc=[DateTime]::UtcNow.ToString('o')
 Save-Json 'salida.json' $report
}
[pscustomobject]@{success=$report.success;mode=$report.mode;commit=$report.commitExecuted;independentConnectionVerified=$report.independentConnectionVerified;insertedPermissions=$report.insertedPermissions;insertedGrants=$report.insertedGrants;failedIndex=$report.failedIndex;errorNumber=$report.errorNumber;evidence=$request.evidenceDirectory} | ConvertTo-Json -Depth 4 -Compress
if(-not $report.success){exit 1}
