param(
 [Parameter(Mandatory=$true)][ValidateSet('seed','inspect','zero','cleanup')][string]$Operation,
 [Parameter(Mandatory=$true)][string]$PrivateDirectory,
 [string]$IdentityPath
)
$ErrorActionPreference='Stop'
$conexion=$null;$transaccion=$null
function Leer-SqlPropio([string]$Sql,[hashtable]$Parametros=@{}) {
 $comando=$conexion.CreateCommand();$comando.CommandText=$Sql;$comando.CommandTimeout=120
 if($null -ne $transaccion){$comando.Transaction=$transaccion}
 foreach($clave in $Parametros.Keys){[void]$comando.Parameters.AddWithValue('@'+$clave,$Parametros[$clave])}
 $lector=$null
 try{
  $lector=$comando.ExecuteReader();$filas=[Collections.Generic.List[object]]::new()
  while($lector.Read()){$fila=[ordered]@{};for($i=0;$i -lt $lector.FieldCount;$i++){$fila[$lector.GetName($i)]=if($lector.IsDBNull($i)){$null}else{$lector.GetValue($i)}};$filas.Add([pscustomobject]$fila)}
  return ,($filas.ToArray())
 }finally{if($null -ne $lector){$lector.Dispose()};$comando.Dispose()}
}
function Escribir-SqlPropio([string]$Sql,[hashtable]$Parametros) {
 if($null -eq $transaccion){throw 'TRANSACCION_REQUERIDA'}
 $comando=$conexion.CreateCommand();$comando.CommandText=$Sql;$comando.CommandTimeout=120;$comando.Transaction=$transaccion
 foreach($clave in $Parametros.Keys){[void]$comando.Parameters.AddWithValue('@'+$clave,$Parametros[$clave])}
 try{if($comando.ExecuteNonQuery() -ne 1){throw 'CARDINALIDAD_ESCRITURA_INESPERADA'}}finally{$comando.Dispose()}
}
function Guardar-Diario { $diario | ConvertTo-Json -Depth 25 | Set-Content -LiteralPath (Join-Path $privado 'ownership.json') -Encoding UTF8 }
function Identificador([string]$Valor){if($Valor -notmatch '^[A-Za-z_][A-Za-z0-9_]{0,99}$'){throw 'IDENTIFICADOR_NO_PERMITIDO'};return '`'+$Valor+'`'}
function Comprobar-SinVinculos {
 foreach($tabla in @('ra_entr_relacion_radicados','ra_relacion_radicados_respuestas')){
  $filas=Leer-SqlPropio ("SELECT COUNT(*) AS Total FROM $tabla WHERE ID_RADICADO_GENERAL_PADRE=@secuencia OR ID_RADICADO_GENERAL_HIJO=@secuencia OR (ID_PLANTILLA_RADICACION_PADRE=@plantilla AND ID_RADICADO_PLANTILLA_PADRE=@documento) OR (ID_PLANTILLA_RADICACION_HIJO=@plantilla AND ID_RADICADO_PLANTILLA_HIJO=@documento)") $identidad
  if([long]$filas[0].Total -ne 0){throw 'REFERENCIA_AJENA_NO_MODIFICAR'}
 }
 $filas=Leer-SqlPropio 'SELECT COUNT(*) AS Total FROM ra_relacion_radicado_externo_expediente WHERE RadicadoExterno=@secuencia' $identidad
 if([long]$filas[0].Total -ne 0){throw 'REFERENCIA_AJENA_NO_MODIFICAR'}
 $claves=Leer-SqlPropio "SELECT TABLE_NAME,COLUMN_NAME,REFERENCED_TABLE_NAME,REFERENCED_COLUMN_NAME FROM INFORMATION_SCHEMA.KEY_COLUMN_USAGE WHERE REFERENCED_TABLE_SCHEMA=DATABASE() AND REFERENCED_TABLE_NAME IN ('rad_gestion','ra_registro_general_radicacion')"
 foreach($clave in $claves){
  if($clave.REFERENCED_COLUMN_NAME -notin @('id_Radicado','id_registro_general_radicado')){throw 'FK_NO_CONTEMPLADA'}
  $valor=if($clave.REFERENCED_TABLE_NAME -ieq 'rad_gestion'){[long]$doc.id}else{[long]$doc.indexId}
  $excluirPropio=if($clave.TABLE_NAME -ieq 'ra_registro_general_radicacion'){' AND id_registro_general_radicado<>@indice'}else{''}
  $filas=Leer-SqlPropio ('SELECT COUNT(*) AS Total FROM '+(Identificador $clave.TABLE_NAME)+' WHERE '+(Identificador $clave.COLUMN_NAME)+'=@valor'+$excluirPropio) @{valor=$valor;indice=[long]$doc.indexId}
  if([long]$filas[0].Total -ne 0){throw 'REFERENCIA_FK_AJENA_NO_MODIFICAR'}
 }
}
try{
 $raiz=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../../..'))
 $privado=[IO.Path]::GetFullPath($PrivateDirectory)
 if(-not $privado.StartsWith((Join-Path $raiz '.tmp/scrum494-fixture-'),[StringComparison]::OrdinalIgnoreCase)){throw 'DIRECTORIO_FUERA_ALCANCE'}
 if(-not(Test-Path -LiteralPath $privado)){throw 'DIRECTORIO_PROPIO_REQUERIDO'}
 $evidencias=Join-Path $raiz 'Docs/Architecture/Radicacion/Core/SCRUM-494-identidades-copiar-datos/Evidencias'
 $rutaPlan=Join-Path $evidencias 'plan-fixture-minimo.json'
 $plan=Get-Content -LiteralPath $rutaPlan -Raw | ConvertFrom-Json
 $autorizacion=Get-Content -LiteralPath (Join-Path $evidencias 'autorizacion-fixture-minimo.json') -Raw | ConvertFrom-Json
 if($autorizacion.issueKey -ne 'SCRUM-494' -or $autorizacion.status -ne 'approved_bounded_fixture_scope' -or $autorizacion.planSha256 -ne (Get-FileHash -LiteralPath $rutaPlan -Algorithm SHA256).Hash.ToLowerInvariant()){throw 'AUTORIZACION_PROPIA_REQUERIDA'}
 $doc=$plan.document
 if($plan.issueKey -ne 'SCRUM-494' -or $plan.marker -notmatch '^SCRUM494-E2E-[a-f0-9]{10}$' -or $doc.table -ne 'rad_gestion' -or $doc.templateId -ne 67 -or $doc.id -ne 5 -or $doc.indexId -ne 7 -or $doc.sequence -cne ($plan.marker+'-IN') -or $plan.newRows -ne 2){throw 'ALCANCE_NO_PERMITIDO'}
 if($plan.catalogWrites -ne 0 -or $plan.historicalWrites -ne 0 -or $plan.apiWrites -ne 0 -or @($plan.seedTransaction.inserts).Count -ne 2 -or @($plan.cleanupTransaction.deletes).Count -ne 2){throw 'ALCANCE_NO_PERMITIDO'}
 [void][Reflection.Assembly]::LoadFrom((Join-Path $env:USERPROFILE '.nuget/packages/mysql.data/6.9.12/lib/net45/MySql.Data.dll'))
 $builder=New-Object MySql.Data.MySqlClient.MySqlConnectionStringBuilder($env:SCRUM494_MYSQL_CONNECTION_STRING)
 if($builder.Server -notin @('localhost','127.0.0.1')){throw 'BASE_LOCAL_REQUERIDA'}
 $conexion=New-Object MySql.Data.MySqlClient.MySqlConnection($builder.ConnectionString);$conexion.Open()
 $identidad=@{documento=[long]$doc.id;plantilla=[long]$doc.templateId;secuencia=[string]$doc.sequence;indice=[long]$doc.indexId}
 if($Operation -ne 'inspect'){$transaccion=$conexion.BeginTransaction([Data.IsolationLevel]::Serializable)}
 $config=Leer-SqlPropio 'SELECT Nombre_Plantilla_Radicado,Estado_Plantilla,Tipo_Plantilla FROM system_plantilla_radicado WHERE id_Plantilla=67'
 if($config.Count -ne 1 -or $config[0].Nombre_Plantilla_Radicado -ine 'rad_gestion' -or $config[0].Estado_Plantilla -ne 1 -or $config[0].Tipo_Plantilla.Trim() -ine 'RADICACION ENTRANTE'){throw 'CONFIGURACION_CAMBIO'}
 $motores=Leer-SqlPropio "SELECT TABLE_NAME,ENGINE FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME IN ('rad_gestion','ra_registro_general_radicacion')"
 if($motores.Count -ne 2 -or @($motores | Where-Object {$_.ENGINE -ine 'InnoDB'}).Count){throw 'TABLAS_TRANSACCIONALES_REQUERIDAS'}
 $columnas=Leer-SqlPropio "SELECT TABLE_NAME,COLUMN_NAME,IS_NULLABLE,COLUMN_DEFAULT FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME IN ('rad_gestion','ra_registro_general_radicacion')"
 $insertables=@{rad_gestion=@('id_Radicado','Destinatario_Externo_id_Dest_Ext','Remit_Dest_Interno_id_Remit_Dest_Int','System_Plantilla_Radicado_id_Plantilla','Consecutivo_Rad','Consecutivo_CodBarra','Fecha_Radicado','Fecha_Documento','Descripcion_Documento','Numero_Folios','Flag_Flow','Estado_Radicado','Destinatario_Cor','Remitente_Cor','tipo_doc_entrante_id_tipo_doc_entrante','id_Expediente','Tipo_radicado_plantilla');ra_registro_general_radicacion=@('id_registro_general_radicado','System_Plantilla_Radicado_id_Plantilla','id_Radicado_plantilla','Nombre_plantilla_radicado','Consecutivo_Rad','Consecutivo_CodBarra','Flag_Flow')}
 foreach($tabla in $insertables.Keys){
  foreach($columna in $insertables[$tabla]){if(-not @($columnas | Where-Object {$_.TABLE_NAME -ieq $tabla -and $_.COLUMN_NAME -ieq $columna}).Count){throw 'ESQUEMA_CAMBIO'}}
  foreach($columna in @($columnas | Where-Object {$_.TABLE_NAME -ieq $tabla -and $_.IS_NULLABLE -eq 'NO' -and $null -eq $_.COLUMN_DEFAULT})){if($columna.COLUMN_NAME -notin $insertables[$tabla]){throw 'NUEVA_COLUMNA_OBLIGATORIA'}}
 }
 $externo=Leer-SqlPropio 'SELECT id_Dest_Ext,Nombre_Remitente FROM destinatario_externo WHERE id_Dest_Ext=7'
 $interno=Leer-SqlPropio 'SELECT id_Remit_Dest_Int,Nombre_Remitente,Estado_Usuario FROM remit_dest_interno WHERE id_Remit_Dest_Int=178'
 $tipo=Leer-SqlPropio 'SELECT id_Tipo_Doc_Entrante,Descripcion_Doc FROM tipo_doc_entrante WHERE id_Tipo_Doc_Entrante=1'
 if($externo.Count -ne 1 -or $interno.Count -ne 1 -or $interno[0].Estado_Usuario -ne 0 -or $tipo.Count -ne 1 -or [string]::IsNullOrWhiteSpace($externo[0].Nombre_Remitente) -or [string]::IsNullOrWhiteSpace($interno[0].Nombre_Remitente)){throw 'CATALOGOS_CAMBIARON'}
 if($Operation -eq 'seed'){
  if(Test-Path -LiteralPath (Join-Path $privado 'ownership.json')){throw 'NO_REPETIR_SEED'}
  $actor=Get-Content -LiteralPath $IdentityPath -Raw | ConvertFrom-Json
  if(-not $actor.realLogin -or [long]$actor.usuarioid -le 0 -or $actor.alias -ne 'DA'){throw 'LOGIN_REAL_REQUERIDO'}
  $filas=Leer-SqlPropio 'SELECT COUNT(*) AS Total FROM rad_gestion WHERE id_Radicado=@documento OR Consecutivo_Rad=@secuencia FOR UPDATE' $identidad
  if([long]$filas[0].Total -ne 0){throw 'COLISION_DOCUMENTO_NO_SOBRESCRIBIR'}
  $filas=Leer-SqlPropio 'SELECT COUNT(*) AS Total FROM ra_registro_general_radicacion WHERE id_registro_general_radicado=@indice OR Consecutivo_Rad=@secuencia OR (System_Plantilla_Radicado_id_Plantilla=@plantilla AND id_Radicado_plantilla=@documento) FOR UPDATE' $identidad
  if([long]$filas[0].Total -ne 0){throw 'COLISION_INDICE_NO_SOBRESCRIBIR'}
  $maxDoc=Leer-SqlPropio 'SELECT MAX(id_Radicado) AS Maximo FROM rad_gestion'
  $maxIndice=Leer-SqlPropio 'SELECT MAX(id_registro_general_radicado) AS Maximo FROM ra_registro_general_radicacion'
  if($doc.id -ge $maxDoc[0].Maximo -or $doc.indexId -ge $maxIndice[0].Maximo){throw 'NO_AVANZAR_CONTADORES'}
  Comprobar-SinVinculos
  $diario=[ordered]@{issueKey='SCRUM-494';marker=$plan.marker;document=$doc;seedCommitAttempted=$false;seedCommitConfirmed=$false;state='seeding';insertedCommands=0;zeroCommands=0;deletedCommands=0;planSha256=$autorizacion.planSha256}
  Guardar-Diario
  $parametros=@{id=[long]$doc.id;interno=178;externo=7;plantilla=67;consecutivo=[string]$doc.sequence;descripcionDocumento=[string]$tipo[0].Descripcion_Doc;nombreInterno=[string]$interno[0].Nombre_Remitente;nombreExterno=[string]$externo[0].Nombre_Remitente;tipoDocumento=1}
  Escribir-SqlPropio 'INSERT INTO rad_gestion (id_Radicado,Destinatario_Externo_id_Dest_Ext,Remit_Dest_Interno_id_Remit_Dest_Int,System_Plantilla_Radicado_id_Plantilla,Consecutivo_Rad,Consecutivo_CodBarra,Fecha_Radicado,Fecha_Documento,Descripcion_Documento,Numero_Folios,Flag_Flow,Estado_Radicado,Destinatario_Cor,Remitente_Cor,tipo_doc_entrante_id_tipo_doc_entrante,id_Expediente,Tipo_radicado_plantilla) VALUES (@id,@interno,@externo,@plantilla,@consecutivo,@consecutivo,NOW(),CURDATE(),@descripcionDocumento,0,0,0,@nombreInterno,@nombreExterno,@tipoDocumento,0,1)' $parametros
  $diario.insertedCommands=1;Guardar-Diario
  Escribir-SqlPropio 'INSERT INTO ra_registro_general_radicacion (id_registro_general_radicado,System_Plantilla_Radicado_id_Plantilla,id_Radicado_plantilla,Nombre_plantilla_radicado,Consecutivo_Rad,Consecutivo_CodBarra,Flag_Flow) VALUES (@indice,@plantilla,@documento,@tabla,@consecutivo,@consecutivo,0)' @{indice=[long]$doc.indexId;plantilla=67;documento=[long]$doc.id;tabla=[string]$config[0].Nombre_Plantilla_Radicado;consecutivo=[string]$doc.sequence}
  $diario.insertedCommands=2;$diario.seedCommitAttempted=$true;Guardar-Diario
  $transaccion.Commit();$transaccion.Dispose();$transaccion=$null;$diario.seedCommitConfirmed=$true;$diario.state='seeded';Guardar-Diario
  @{state='seeded';insertedCommands=2;documentId=$doc.id;indexId=$doc.indexId} | ConvertTo-Json -Compress;exit 0
 }
 $diario=Get-Content -LiteralPath (Join-Path $privado 'ownership.json') -Raw | ConvertFrom-Json
 if($diario.issueKey -ne 'SCRUM-494' -or $diario.marker -cne $plan.marker -or -not $diario.seedCommitConfirmed -or $diario.state -notin @('seeded','zeroed')){throw 'DIARIO_PROPIO_CONFIRMADO_REQUERIDO'}
 $fila=Leer-SqlPropio 'SELECT id_Radicado,System_Plantilla_Radicado_id_Plantilla,Consecutivo_Rad,Remit_Dest_Interno_id_Remit_Dest_Int,Destinatario_Externo_id_Dest_Ext,Remitente_Cor,Destinatario_Cor FROM rad_gestion WHERE id_Radicado=@documento AND System_Plantilla_Radicado_id_Plantilla=@plantilla AND Consecutivo_Rad=@secuencia' $identidad
 $indice=Leer-SqlPropio 'SELECT id_registro_general_radicado,System_Plantilla_Radicado_id_Plantilla,id_Radicado_plantilla,Nombre_plantilla_radicado,Consecutivo_Rad FROM ra_registro_general_radicacion WHERE id_registro_general_radicado=@indice OR Consecutivo_Rad=@secuencia OR (System_Plantilla_Radicado_id_Plantilla=@plantilla AND id_Radicado_plantilla=@documento)' $identidad
 if($fila.Count -ne 1 -or $indice.Count -ne 1 -or $indice[0].id_registro_general_radicado -ne $doc.indexId -or $indice[0].id_Radicado_plantilla -ne $doc.id -or $indice[0].System_Plantilla_Radicado_id_Plantilla -ne 67 -or $indice[0].Consecutivo_Rad -cne $doc.sequence -or $indice[0].Nombre_plantilla_radicado -cne $config[0].Nombre_Plantilla_Radicado){throw 'IDENTIDAD_PROPIA_CAMBIO'}
 $esperadoExterno=if($diario.state -eq 'zeroed'){0}else{7};$esperadoInterno=if($diario.state -eq 'zeroed'){0}else{178}
 if($fila[0].Remit_Dest_Interno_id_Remit_Dest_Int -ne $esperadoExterno -or $fila[0].Destinatario_Externo_id_Dest_Ext -ne $esperadoInterno -or $fila[0].Remitente_Cor -cne $externo[0].Nombre_Remitente -or $fila[0].Destinatario_Cor -cne $interno[0].Nombre_Remitente){throw 'ESTADO_PROPIO_CAMBIO'}
 Comprobar-SinVinculos
 if($Operation -eq 'inspect'){@{state=$diario.state;documentId=$doc.id;indexId=$doc.indexId;externalId=$esperadoExterno;internalId=$esperadoInterno;internalActive=$false;identityMatches=$true} | ConvertTo-Json -Compress;exit 0}
 if($Operation -eq 'zero'){
  if($diario.state -ne 'seeded'){throw 'TRANSICION_NO_REPETIBLE'}
  Escribir-SqlPropio 'UPDATE rad_gestion SET Remit_Dest_Interno_id_Remit_Dest_Int=0,Destinatario_Externo_id_Dest_Ext=0 WHERE id_Radicado=@documento AND System_Plantilla_Radicado_id_Plantilla=@plantilla AND Consecutivo_Rad=@secuencia AND Remit_Dest_Interno_id_Remit_Dest_Int=7 AND Destinatario_Externo_id_Dest_Ext=178' $identidad
  $transaccion.Commit();$transaccion.Dispose();$transaccion=$null;$diario.state='zeroed';$diario.zeroCommands=1;Guardar-Diario
  @{state='zeroed';updatedOwnedDocuments=1} | ConvertTo-Json -Compress;exit 0
 }
 Escribir-SqlPropio 'DELETE FROM ra_registro_general_radicacion WHERE id_registro_general_radicado=@indice AND System_Plantilla_Radicado_id_Plantilla=@plantilla AND id_Radicado_plantilla=@documento AND Consecutivo_Rad=@secuencia' $identidad
 Escribir-SqlPropio 'DELETE FROM rad_gestion WHERE id_Radicado=@documento AND System_Plantilla_Radicado_id_Plantilla=@plantilla AND Consecutivo_Rad=@secuencia' $identidad
 $transaccion.Commit();$transaccion.Dispose();$transaccion=$null;$diario.state='cleaned';$diario.deletedCommands=2;Guardar-Diario
 @{state='cleaned';ownedRowsDeleted=2} | ConvertTo-Json -Compress
}catch{
 $fallo=$_.Exception;$secundarios=@();if($null -ne $transaccion){try{$transaccion.Rollback()}catch{$secundarios+=@($_.Exception.GetType().Name)}}
 $codigo=if($fallo.Message -match '^[A-Z_]+$'){$fallo.Message}else{'FIXTURE_HELPER_FAILED'}
 $numero=$null;$causa=$fallo;for($i=0;$null -ne $causa -and $i -lt 8;$i++){if($causa.GetType().FullName -eq 'MySql.Data.MySqlClient.MySqlException'){$numero=$causa.Number;break};$causa=$causa.InnerException}
 [Console]::Error.WriteLine((@{state='failed';reason=$codigo;type=$fallo.GetType().Name;providerNumber=$numero;line=$_.InvocationInfo.ScriptLineNumber;secondaryTypes=$secundarios} | ConvertTo-Json -Compress));exit 1
}finally{if($null -ne $transaccion){$transaccion.Dispose()};if($null -ne $conexion){$conexion.Dispose()}}
