param(
 [Parameter(Mandatory=$true)][ValidateSet('snapshot','seed','inspect','cleanup')][string]$Operation,
 [Parameter(Mandatory=$true)][string]$ManifestPath,
 [Parameter(Mandatory=$true)][string]$PrivateDirectory,
 [string]$IdentityPath
)
$ErrorActionPreference='Stop'
$conexion=$null;$transaccion=$null
function Leer-SqlPropio([string]$Sql,[hashtable]$Parametros=@{}) {
 $comando=$conexion.CreateCommand();$comando.CommandText=$Sql;$comando.CommandTimeout=120
 if($null -ne $transaccion){$comando.Transaction=$transaccion}
 foreach($clave in $Parametros.Keys){[void]$comando.Parameters.AddWithValue('@'+$clave,$(if($null -eq $Parametros[$clave]){[DBNull]::Value}else{$Parametros[$clave]}))}
 $lector=$null
 try {
  $lector=$comando.ExecuteReader();$filas=[Collections.Generic.List[object]]::new()
  while($lector.Read()){
   $fila=[ordered]@{}
   for($i=0;$i -lt $lector.FieldCount;$i++){$fila[$lector.GetName($i)]=if($lector.IsDBNull($i)){$null}else{$lector.GetValue($i)}}
   $filas.Add([pscustomobject]$fila)
  }
  return ,($filas.ToArray())
 }finally{if($null -ne $lector){$lector.Dispose()};$comando.Dispose()}
}
function Escribir-SqlPropio([string]$Sql,[hashtable]$Parametros,[int]$Esperadas=1) {
 if($null -eq $transaccion){throw 'TRANSACCION_REQUERIDA'}
 $comando=$conexion.CreateCommand();$comando.CommandText=$Sql;$comando.CommandTimeout=120;$comando.Transaction=$transaccion
 foreach($clave in $Parametros.Keys){[void]$comando.Parameters.AddWithValue('@'+$clave,$(if($null -eq $Parametros[$clave]){[DBNull]::Value}else{$Parametros[$clave]}))}
 try {$filas=$comando.ExecuteNonQuery();if($filas -ne $Esperadas){throw 'CARDINALIDAD_ESCRITURA_INESPERADA'};return $filas}
 finally{$comando.Dispose()}
}
function Guardar-Diario {
 $diario | ConvertTo-Json -Depth 30 | Set-Content -LiteralPath (Join-Path $privado 'ownership.json') -Encoding UTF8
}
function Nombre-Tabla([string]$Nombre) {
 if($Nombre -notmatch '^[A-Za-z_][A-Za-z0-9_]{0,99}$'){throw 'TABLA_NO_PERMITIDA'}
 return '`'+$Nombre+'`'
}
try {
 $raiz=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../../..'))
 $privado=[IO.Path]::GetFullPath($PrivateDirectory)
 if(-not $privado.StartsWith((Join-Path $raiz '.tmp/scrum493-'),[StringComparison]::OrdinalIgnoreCase)){throw 'DIRECTORIO_PRIVADO_FUERA_DE_ALCANCE'}
 New-Item -ItemType Directory -Path $privado -Force | Out-Null
 $plan=Get-Content -LiteralPath $ManifestPath -Raw | ConvertFrom-Json
 if($plan.issueKey -ne 'SCRUM-493' -or $plan.authorization -ne 'approved_bounded_fixture_scope' -or $plan.marker -notmatch '^SCRUM493-E2E-[a-f0-9]{10}$' -or @($plan.documents).Count -ne 6 -or @($plan.files).Count -ne 2){throw 'ALCANCE_NO_APROBADO'}
 $dll=Join-Path $env:USERPROFILE '.nuget/packages/mysql.data/6.9.12/lib/net45/MySql.Data.dll'
 [void][Reflection.Assembly]::LoadFrom($dll)
 $builder=New-Object MySql.Data.MySqlClient.MySqlConnectionStringBuilder($env:SCRUM493_MYSQL_CONNECTION_STRING)
 if($builder.Server -notin @('localhost','127.0.0.1')){throw 'BASE_LOCAL_REQUERIDA'}
 $conexion=New-Object MySql.Data.MySqlClient.MySqlConnection($builder.ConnectionString);$conexion.Open()
 $identidades=@($plan.documents);$expedientes=@($plan.files)
 foreach($doc in $identidades){if($doc.table -notin @('rad_gestion','rad_gestionsaliente') -or $doc.templateId -notin @(67,69) -or -not ([string]$doc.sequence).StartsWith($plan.marker+'-') -or ([string]$doc.sequence).Length -gt 40){throw 'IDENTIDAD_FUERA_MANIFIESTO'}}
 foreach($exp in $expedientes){if(-not ([string]$exp.code).StartsWith($plan.marker+'-EX')){throw 'EXPEDIENTE_FUERA_MANIFIESTO'}}
 $catalogo=Leer-SqlPropio "SELECT id_Plantilla,Nombre_Plantilla_Radicado FROM system_plantilla_radicado WHERE UPPER(TRIM(Tipo_Plantilla)) IN ('RADICACION ENTRANTE','RADICACION SALIENTE') ORDER BY id_Plantilla"
 if($Operation -eq 'snapshot'){
  $lecturas=[ordered]@{}
  foreach($tabla in @($catalogo.Nombre_Plantilla_Radicado | Sort-Object -Unique)){
   $segura=Nombre-Tabla $tabla
   $lecturas[$tabla]=@(Leer-SqlPropio "SELECT id_Radicado,System_Plantilla_Radicado_id_Plantilla,Consecutivo_Rad,id_Expediente,Expediente FROM $segura ORDER BY id_Radicado")
  }
  foreach($tabla in @('ra_registro_general_radicacion','ra_entr_relacion_radicados','ra_relacion_radicados_respuestas','ra_relacion_radicado_externo_expediente','system_plantilla_consecutivo_radicado')){$lecturas[$tabla]=@(Leer-SqlPropio ('SELECT * FROM '+(Nombre-Tabla $tabla)+' ORDER BY 1'))}
  $lecturas['expediente_archivo']=@(Leer-SqlPropio 'SELECT ID_EXPEDIENTE,CODIGO_UNICO FROM expediente_archivo ORDER BY ID_EXPEDIENTE,CODIGO_UNICO')
  $lecturas['system_plantilla_radicado']=@(Leer-SqlPropio 'SELECT id_Plantilla,Nombre_Plantilla_Radicado,Tipo_Plantilla,Estado_Plantilla FROM system_plantilla_radicado ORDER BY id_Plantilla')
  $lecturas | ConvertTo-Json -Depth 20 -Compress
  exit 0
 }
 if($Operation -eq 'seed'){
  if(Test-Path -LiteralPath (Join-Path $privado 'ownership.json')){throw 'NO_REPETIR_SEED_CON_DIARIO_EXISTENTE'}
  $actor=Get-Content -LiteralPath $IdentityPath -Raw | ConvertFrom-Json
  if(-not $actor.realLogin -or [long]$actor.usuarioid -le 0 -or [long]$actor.emp -le 0 -or $actor.alias -ne 'DA'){throw 'LOGIN_REAL_REQUERIDO'}
  $transaccion=$conexion.BeginTransaction([Data.IsolationLevel]::Serializable)
  $configuraciones=Leer-SqlPropio 'SELECT id_Plantilla,Nombre_Plantilla_Radicado,Tipo_Plantilla,Estado_Plantilla FROM system_plantilla_radicado WHERE id_Plantilla IN (67,69) FOR UPDATE'
  foreach($doc in $identidades){
   $configurada=@($configuraciones | Where-Object {$_.id_Plantilla -eq $doc.templateId -and $_.Nombre_Plantilla_Radicado -ieq $doc.table -and $_.Estado_Plantilla -eq 1})
   if($configurada.Count -ne 1){throw 'CONFIGURACION_DOCUMENTAL_CAMBIO'}
  }
  $motores=Leer-SqlPropio "SELECT TABLE_NAME,ENGINE FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME IN ('rad_gestion','rad_gestionsaliente','expediente_archivo','ra_registro_general_radicacion','ra_entr_relacion_radicados','ra_relacion_radicados_respuestas','ra_relacion_radicado_externo_expediente')"
  if($motores.Count -ne 7 -or @($motores | Where-Object {$_.ENGINE -ine 'InnoDB'}).Count){throw 'SEED_REQUIERE_TABLAS_INNODB'}
  foreach($doc in $identidades){
   $tabla=Nombre-Tabla $doc.table
   $fila=Leer-SqlPropio "SELECT COUNT(*) AS Total FROM $tabla WHERE id_Radicado=@id OR Consecutivo_Rad=@consecutivo FOR UPDATE" @{id=[long]$doc.id;consecutivo=[string]$doc.sequence}
   if([long]$fila[0].Total -ne 0){throw 'COLISION_DOCUMENTO_NO_SOBRESCRIBIR'}
   $fila=Leer-SqlPropio "SELECT MAX(id_Radicado) AS Maximo FROM $tabla"
   if([long]$doc.id -ge [long]$fila[0].Maximo){throw 'NO_AVANZAR_CONTADOR_DOCUMENTAL'}
   $fila=Leer-SqlPropio 'SELECT COUNT(*) AS Total FROM ra_registro_general_radicacion WHERE id_registro_general_radicado=@id OR Consecutivo_Rad=@consecutivo OR (System_Plantilla_Radicado_id_Plantilla=@plantilla AND id_Radicado_plantilla=@documento) FOR UPDATE' @{id=[long]$doc.indexId;consecutivo=[string]$doc.sequence;plantilla=[long]$doc.templateId;documento=[long]$doc.id}
   if([long]$fila[0].Total -ne 0){throw 'COLISION_INDICE_NO_SOBRESCRIBIR'}
   foreach($tablaVinculo in @('ra_entr_relacion_radicados','ra_relacion_radicados_respuestas')){
    $fila=Leer-SqlPropio "SELECT COUNT(*) AS Total FROM $tablaVinculo WHERE ID_RADICADO_GENERAL_PADRE=@consecutivo OR ID_RADICADO_GENERAL_HIJO=@consecutivo FOR UPDATE" @{consecutivo=[string]$doc.sequence}
    if([long]$fila[0].Total -ne 0){throw 'COLISION_VINCULO_NO_SOBRESCRIBIR'}
   }
   $fila=Leer-SqlPropio 'SELECT COUNT(*) AS Total FROM ra_relacion_radicado_externo_expediente WHERE RadicadoExterno=@consecutivo FOR UPDATE' @{consecutivo=[string]$doc.sequence}
   if([long]$fila[0].Total -ne 0){throw 'COLISION_VINCULO_NO_SOBRESCRIBIR'}
  }
  foreach($exp in $expedientes){
   $fila=Leer-SqlPropio 'SELECT COUNT(*) AS Total FROM expediente_archivo WHERE ID_EXPEDIENTE=@id OR CODIGO_UNICO=@codigo FOR UPDATE' @{id=[long]$exp.id;codigo=[string]$exp.code}
   if([long]$fila[0].Total -ne 0){throw 'COLISION_EXPEDIENTE_NO_SOBRESCRIBIR'}
   $maximo=Leer-SqlPropio 'SELECT MAX(ID_EXPEDIENTE) AS Maximo FROM expediente_archivo'
   if([long]$exp.id -ge [long]$maximo[0].Maximo){throw 'NO_AVANZAR_CONTADOR_EXPEDIENTE'}
  }
  $maximo=Leer-SqlPropio 'SELECT MAX(id_registro_general_radicado) AS Maximo FROM ra_registro_general_radicacion'
  if(@($identidades | Where-Object {[long]$_.indexId -ge [long]$maximo[0].Maximo}).Count){throw 'NO_AVANZAR_CONTADOR_INDICE'}
  $area=Leer-SqlPropio $plan.preflight.catalogQueries[0];$unidad=Leer-SqlPropio $plan.preflight.catalogQueries[1];$tipo=Leer-SqlPropio $plan.preflight.catalogQueries[2]
  if($area.Count -ne 1 -or $unidad.Count -ne 1 -or $tipo.Count -ne 1){throw 'CATALOGOS_NO_UNICOS'}
  $entrante=@($configuraciones | Where-Object {$_.id_Plantilla -eq 67})[0]
  $saliente=@($configuraciones | Where-Object {$_.id_Plantilla -eq 69})[0]
  $sustituciones=@{'$realJwt.usuarioid'=[long]$actor.usuarioid;'$realJwt.emp'=[long]$actor.emp;'$preflight.existingAreaId'=[long]$area[0].Codigo_Area;'$preflight.existingUnitId'=[long]$unidad[0].ID_TIPO_UNIDAD_DOCUMENTAL;'$preflight.existingDocumentTypeDescription'=[string]$tipo[0].Descripcion_Doc;'$preflight.existingDocumentTypeId'=[long]$tipo[0].id_Tipo_Doc_Entrante;'$preflight.configuredIncomingTable'=[string]$entrante.Nombre_Plantilla_Radicado;'$preflight.configuredOutgoingTable'=[string]$saliente.Nombre_Plantilla_Radicado}
  $diario=[ordered]@{issueKey='SCRUM-493';marker=$plan.marker;seedStartedUtc=[DateTime]::UtcNow.ToString('o');seedCommitAttempted=$false;seedCommitConfirmed=$false;insertedCommands=0;manifest=$plan;links=@();state='seeding'}
  Guardar-Diario
  foreach($insercion in $plan.seedTransaction.inserts){
   if($insercion.sql -notmatch '^INSERT INTO ' -or $insercion.sql -match '\b(UPDATE|DELETE|REPLACE|IGNORE|DROP|ALTER|TRUNCATE)\b' -or $insercion.sql.Contains(';')){throw 'SEED_SOLO_INSERT_PARAMETRIZADO'}
   $valores=@{}
   foreach($propiedad in $insercion.parameters.PSObject.Properties){
    $valor=$propiedad.Value
    if($valor -is [string] -and $valor.StartsWith('$')){if(-not $sustituciones.ContainsKey($valor)){throw 'PARAMETRO_NO_RESUELTO'};$valor=$sustituciones[$valor]}
    $valores[$propiedad.Name]=$valor
   }
   [void](Escribir-SqlPropio $insercion.sql $valores);$diario.insertedCommands++;Guardar-Diario
  }
  if($diario.insertedCommands -ne 14){throw 'SEED_INCOMPLETO'}
  $diario.seedCommitAttempted=$true;Guardar-Diario;$transaccion.Commit();$transaccion.Dispose();$transaccion=$null
  $diario.seedCommitConfirmed=$true;$diario.state='seeded';Guardar-Diario
  @{state='seeded';documents=6;indexRows=6;files=2;insertedCommands=14} | ConvertTo-Json -Compress
  exit 0
 }
 $rutaDiario=Join-Path $privado 'ownership.json'
 if(-not(Test-Path -LiteralPath $rutaDiario)){throw 'DIARIO_DE_PROPIEDAD_REQUERIDO'}
 $diario=Get-Content -LiteralPath $rutaDiario -Raw | ConvertFrom-Json
 if($diario.marker -ne $plan.marker -or -not $diario.seedCommitConfirmed){throw 'SEED_CONFIRMADO_REQUERIDO'}
 if($Operation -eq 'cleanup'){$transaccion=$conexion.BeginTransaction([Data.IsolationLevel]::Serializable)}
 $estado=[ordered]@{documents=@();expedienteLinks=@();relations=@()}
 foreach($doc in $identidades){
  $tabla=Nombre-Tabla $doc.table
  $filas=Leer-SqlPropio "SELECT id_Radicado,System_Plantilla_Radicado_id_Plantilla,Consecutivo_Rad,id_Expediente,Expediente FROM $tabla WHERE id_Radicado=@id AND System_Plantilla_Radicado_id_Plantilla=@plantilla AND Consecutivo_Rad=@consecutivo" @{id=[long]$doc.id;plantilla=[long]$doc.templateId;consecutivo=[string]$doc.sequence}
  if($filas.Count -ne 1){throw 'IDENTIDAD_PROPIA_CAMBIO'};$estado.documents+=@($filas)
  if($Operation -eq 'inspect'){
   $indice=Leer-SqlPropio 'SELECT Nombre_plantilla_radicado,System_Plantilla_Radicado_id_Plantilla,id_Radicado_plantilla,Consecutivo_Rad FROM ra_registro_general_radicacion WHERE id_registro_general_radicado=@id' @{id=[long]$doc.indexId}
   $configurada=@($catalogo | Where-Object {$_.id_Plantilla -eq $doc.templateId})
   if($indice.Count -ne 1 -or $configurada.Count -ne 1 -or $indice[0].Nombre_plantilla_radicado -cne $configurada[0].Nombre_Plantilla_Radicado -or $indice[0].System_Plantilla_Radicado_id_Plantilla -ne $doc.templateId -or $indice[0].id_Radicado_plantilla -ne $doc.id -or $indice[0].Consecutivo_Rad -cne $doc.sequence){throw 'INDICE_PROPIO_NO_CANONICO'}
  }
  $vinculos=Leer-SqlPropio 'SELECT id_relacion_radicado_externo_expediente AS Id,expediente_archivo_ID_EXPEDIENTE AS IdExpediente,RadicadoExterno AS Consecutivo FROM ra_relacion_radicado_externo_expediente WHERE RadicadoExterno=@consecutivo' @{consecutivo=[string]$doc.sequence}
  foreach($v in $vinculos){if([long]$v.IdExpediente -notin @($expedientes.id)){throw 'VINCULO_EXPEDIENTE_EXTERNO_NO_BORRAR'};$estado.expedienteLinks+=@($v)}
  foreach($tablaVinculo in @('ra_entr_relacion_radicados','ra_relacion_radicados_respuestas')){
   $filas=Leer-SqlPropio "SELECT * FROM $tablaVinculo WHERE ID_RADICADO_GENERAL_PADRE=@consecutivo OR ID_RADICADO_GENERAL_HIJO=@consecutivo" @{consecutivo=[string]$doc.sequence}
   foreach($f in $filas){
    $padre=@($identidades | Where-Object {$_.templateId -eq $f.ID_PLANTILLA_RADICACION_PADRE -and $_.id -eq $f.ID_RADICADO_PLANTILLA_PADRE -and $_.sequence -eq $f.ID_RADICADO_GENERAL_PADRE})
    $hijo=@($identidades | Where-Object {$_.templateId -eq $f.ID_PLANTILLA_RADICACION_HIJO -and $_.id -eq $f.ID_RADICADO_PLANTILLA_HIJO -and $_.sequence -eq $f.ID_RADICADO_GENERAL_HIJO})
    if($padre.Count -ne 1 -or $hijo.Count -ne 1){throw 'RELACION_EXTERNA_NO_BORRAR'}
    if(-not @($estado.relations | Where-Object {$_.table -eq $tablaVinculo -and $_.row.ID_RELACION -eq $f.ID_RELACION}).Count){$estado.relations+=@(@{table=$tablaVinculo;row=$f})}
   }
  }
 }
 if(@($estado.expedienteLinks).Count+@($estado.relations).Count -gt 12){throw 'LIMITE_VINCULOS_EXCEDIDO'}
 if($Operation -eq 'inspect'){$estado | ConvertTo-Json -Compress -Depth 15;exit 0}
 foreach($exp in $expedientes){
  foreach($tabla in @($catalogo.Nombre_Plantilla_Radicado | Sort-Object -Unique)){
   $segura=Nombre-Tabla $tabla;$filas=Leer-SqlPropio "SELECT id_Radicado,System_Plantilla_Radicado_id_Plantilla,Consecutivo_Rad FROM $segura WHERE id_Expediente=@id" @{id=[long]$exp.id}
   foreach($f in $filas){if(-not @($identidades | Where-Object {$_.id -eq $f.id_Radicado -and $_.templateId -eq $f.System_Plantilla_Radicado_id_Plantilla -and $_.sequence -eq $f.Consecutivo_Rad}).Count){throw 'DOCUMENTO_EXTERNO_NO_BORRAR_EXPEDIENTE'}}
  }
  $filas=Leer-SqlPropio 'SELECT RadicadoExterno FROM ra_relacion_radicado_externo_expediente WHERE expediente_archivo_ID_EXPEDIENTE=@id' @{id=[long]$exp.id}
  if(@($filas | Where-Object {$_.RadicadoExterno -notin @($identidades.sequence)}).Count){throw 'VINCULO_EXTERNO_NO_BORRAR_EXPEDIENTE'}
 }
 $diario.state='cleaning';$diario.links=$estado;Guardar-Diario
 foreach($v in $estado.expedienteLinks){[void](Escribir-SqlPropio 'DELETE FROM ra_relacion_radicado_externo_expediente WHERE id_relacion_radicado_externo_expediente=@id AND RadicadoExterno=@consecutivo AND expediente_archivo_ID_EXPEDIENTE=@expediente' @{id=[long]$v.Id;consecutivo=[string]$v.Consecutivo;expediente=[long]$v.IdExpediente})}
 foreach($v in $estado.relations){$f=$v.row;[void](Escribir-SqlPropio ("DELETE FROM "+$v.table+" WHERE ID_RELACION=@id AND ID_PLANTILLA_RADICACION_PADRE=@pp AND ID_RADICADO_PLANTILLA_PADRE=@dp AND ID_RADICADO_GENERAL_PADRE=@cp AND ID_PLANTILLA_RADICACION_HIJO=@ph AND ID_RADICADO_PLANTILLA_HIJO=@dh AND ID_RADICADO_GENERAL_HIJO=@ch") @{id=[long]$f.ID_RELACION;pp=[long]$f.ID_PLANTILLA_RADICACION_PADRE;dp=[long]$f.ID_RADICADO_PLANTILLA_PADRE;cp=[string]$f.ID_RADICADO_GENERAL_PADRE;ph=[long]$f.ID_PLANTILLA_RADICACION_HIJO;dh=[long]$f.ID_RADICADO_PLANTILLA_HIJO;ch=[string]$f.ID_RADICADO_GENERAL_HIJO})}
 foreach($fila in $plan.cleanupTransaction.rowsAfterLinks){$valores=@{};foreach($p in $fila.parameters.PSObject.Properties){$valores[$p.Name]=$p.Value};[void](Escribir-SqlPropio $fila.sql $valores)}
 $transaccion.Commit();$transaccion.Dispose();$transaccion=$null;$diario.state='cleaned'
 $diario | Add-Member -MemberType NoteProperty -Name cleanedAtUtc -Value ([DateTime]::UtcNow.ToString('o')) -Force
 Guardar-Diario
 @{state='cleaned';ownedRowsDeleted=14;ownedLinksDeleted=(@($estado.expedienteLinks).Count+@($estado.relations).Count)} | ConvertTo-Json -Compress
}catch{
 $lineaFallo=$_.InvocationInfo.ScriptLineNumber;$pilaFallo=$_.ScriptStackTrace
 $fallo=$_.Exception;$secundarios=@()
 if($null -ne $transaccion){try{$transaccion.Rollback()}catch{$secundarios+=@($_.Exception.GetType().Name)}}
 $codigo=if($fallo.Message -match '^[A-Z_]+$'){$fallo.Message}else{'FIXTURE_HELPER_FAILED'}
 $numeroProveedor=$null;$cadenaCausa=$fallo
 for($nivel=0;$null -ne $cadenaCausa -and $nivel -lt 8;$nivel++){
  if($cadenaCausa -is [MySql.Data.MySqlClient.MySqlException]){$numeroProveedor=$cadenaCausa.Number;break}
  $cadenaCausa=$cadenaCausa.InnerException
 }
 [Console]::Error.WriteLine((@{state='failed';reason=$codigo;type=$fallo.GetType().Name;providerNumber=$numeroProveedor;line=$lineaFallo;stackLines=@([regex]::Matches($pilaFallo,'(?:line|línea) (\d+)') | ForEach-Object {$_.Groups[1].Value});secondaryTypes=$secundarios} | ConvertTo-Json -Compress))
 exit 1
}finally{
 if($null -ne $transaccion){$transaccion.Dispose()}
 if($null -ne $conexion){$conexion.Dispose()}
}
