param([Parameter(Mandatory=$true)][string]$RunDirectory,[Parameter(Mandatory=$true)][ValidatePattern('^[a-z0-9-]+$')][string]$Step)
$ErrorActionPreference='Stop'
$taskCore='D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore';$taskConnection=$null;$taskTransaction=$null
function Leer-Filas506([string]$Sql){
 if($Sql -notmatch '^SELECT '){throw 'REAL506_SOLO_SELECT'}
 $command506=$taskConnection.CreateCommand();$command506.CommandText=$Sql;$command506.CommandTimeout=25;$command506.Transaction=$taskTransaction
 try{
  $reader506=$command506.ExecuteReader();$rows506=@()
  try{while($reader506.Read()){$row506=[ordered]@{};for($i506=0;$i506 -lt $reader506.FieldCount;$i506++){
   $value506=if($reader506.IsDBNull($i506)){$null}else{$reader506.GetValue($i506)}
   if($value506 -is [DateTime]){$value506=$value506.ToString('yyyy-MM-ddTHH:mm:ss')}
   $row506[$reader506.GetName($i506)]=$value506
  };$rows506+=[pscustomobject]$row506}}finally{$reader506.Dispose()}
  return $rows506
 }finally{$command506.Dispose()}
}
function Huella-Filas506($Rows){
 $bytes506=[Text.Encoding]::UTF8.GetBytes((ConvertTo-Json -InputObject @($Rows) -Depth 12 -Compress));$algorithm506=[Security.Cryptography.SHA256]::Create()
 try{return [BitConverter]::ToString($algorithm506.ComputeHash($bytes506)).Replace('-','').ToLowerInvariant()}finally{$algorithm506.Dispose()}
}
try{
 $allowed506=[IO.Path]::GetFullPath((Join-Path $taskCore '.tmp/scrum506-real')).TrimEnd('\','/')+'\'
 $target506=[IO.Path]::GetFullPath($RunDirectory)
 if(-not $target506.StartsWith($allowed506,[StringComparison]::OrdinalIgnoreCase)){throw 'REAL506_DIRECTORIO_RECHAZADO'}
 [void][IO.Directory]::CreateDirectory($target506)
 Add-Type -Path (Join-Path $env:USERPROFILE '.nuget/packages/mysql.data/6.9.12/lib/net45/MySql.Data.dll')
 $config506=Get-Content -LiteralPath (Join-Path $taskCore '.tmp/scrum495-host-bases.local.json') -Raw | ConvertFrom-Json
 $builder506=[MySql.Data.MySqlClient.MySqlConnectionStringBuilder]::new($config506.ConnectionStrings.MySqlConnection_DA)
 if($builder506.Server -notin @('localhost','127.0.0.1') -or $builder506.Database -ne 'docuarchi' -or $builder506.Port -ne 3306){throw 'REAL506_BASE_RECHAZADA'}
 $builder506.Pooling=$false;$builder506.ConnectionTimeout=5
 $taskConnection=[MySql.Data.MySqlClient.MySqlConnection]::new($builder506.ConnectionString);$taskConnection.Open()
 $taskTransaction=$taskConnection.BeginTransaction([Data.IsolationLevel]::RepeatableRead)
 $identity506=@(Leer-Filas506 'SELECT DATABASE() AS base,VERSION() AS version,@@port AS puerto')
 if($identity506[0].base -ne 'docuarchi' -or $identity506[0].puerto -ne 3306){throw 'REAL506_BASE_RECHAZADA'}
 $queries506=[ordered]@{
  perfil="SELECT id_perfil,codigo,activo FROM adm_perfil WHERE id_perfil=6 AND BINARY codigo=BINARY 'E2E_RBAC_CONSULTA_A'"
  permiso="SELECT id_permiso,codigo,activo FROM adm_permiso WHERE id_permiso=1 AND BINARY codigo=BINARY 'ADM_MENU_VER'"
  relacion='SELECT id_perfil,id_permiso,activo,asignado_por,asignado_en FROM adm_perfil_permiso WHERE id_perfil=6 AND id_permiso=1'
  impacto='SELECT COUNT(*) AS miembros_activos,SUM(CASE WHEN id_Remit_Dest_Int=141 THEN 1 ELSE 0 END) AS pertenece_actor FROM adm_usuario_perfil WHERE id_perfil=6 AND activo=1'
  autoridad="SELECT pe.codigo,COUNT(*) AS vias_activas FROM adm_usuario_perfil up JOIN adm_perfil p ON p.id_perfil=up.id_perfil AND p.activo=1 JOIN adm_perfil_permiso pp ON pp.id_perfil=p.id_perfil AND pp.activo=1 JOIN adm_permiso pe ON pe.id_permiso=pp.id_permiso AND pe.activo=1 WHERE up.id_Remit_Dest_Int=141 AND up.activo=1 AND pe.codigo IN ('ADM_RBAC_CONSULTAR','ADM_RBAC_ASIGNAR','ADM_RBAC_REVOCAR') GROUP BY pe.codigo ORDER BY pe.codigo"
  eventos="SELECT id_evento,SHA1(clave_idempotencia) AS huella_clave,familia,operacion,perfil_codigo,permiso_codigo,id_actor,estado_anterior,estado_actual,cambio_aplicado,estado_http,request_id,fecha_utc FROM adm_rbac_gestion_evento WHERE id_perfil=6 AND BINARY permiso_codigo=BINARY 'ADM_MENU_VER' ORDER BY id_evento"
 }
 $observed506=[ordered]@{};foreach($name506 in $queries506.Keys){$observed506[$name506]=@(Leer-Filas506 $queries506[$name506])}
 $protectedQueries506=[ordered]@{
  perfiles='SELECT * FROM adm_perfil ORDER BY id_perfil'
  permisos='SELECT * FROM adm_permiso ORDER BY id_permiso'
  membresias='SELECT * FROM adm_usuario_perfil ORDER BY id_Remit_Dest_Int,id_perfil'
  otras_concesiones='SELECT * FROM adm_perfil_permiso WHERE NOT(id_perfil=6 AND id_permiso=1) ORDER BY id_perfil,id_permiso'
  otros_eventos="SELECT * FROM adm_rbac_gestion_evento WHERE NOT(id_perfil=6 AND permiso_codigo IS NOT NULL AND BINARY permiso_codigo=BINARY 'ADM_MENU_VER') ORDER BY id_evento"
  auditoria_historica='SELECT * FROM adm_rbac_evento ORDER BY id_evento'
 }
 $protected506=[ordered]@{};foreach($name506 in $protectedQueries506.Keys){$rows506=@(Leer-Filas506 $protectedQueries506[$name506]);$protected506[$name506]=[pscustomobject]@{count=$rows506.Count;sha256=(Huella-Filas506 $rows506)}}
 $result506=[pscustomobject]@{issue='SCRUM-506';recordedAtUtc=[DateTime]::UtcNow.ToString('o');readOnly=$true;identity=$identity506[0];step=$Step;observed=$observed506;protected=$protected506;queries=$queries506}
 $taskTransaction.Rollback();$taskTransaction.Dispose();$taskTransaction=$null
 [IO.File]::WriteAllText((Join-Path $target506 ($Step+'-sql.json')),($result506 | ConvertTo-Json -Depth 15),(New-Object Text.UTF8Encoding($false)))
 [pscustomobject]@{status='passed';step=$Step;readOnly=$true} | ConvertTo-Json -Compress
}catch{
 Write-Output '{"status":"failed","code":"REAL506_SQL_READ_FAILED"}'
 exit 1
}finally{
 if($taskTransaction){try{$taskTransaction.Rollback()}catch{};$taskTransaction.Dispose()}
 if($taskConnection){$taskConnection.Dispose()}
}
