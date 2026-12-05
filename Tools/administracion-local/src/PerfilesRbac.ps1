Set-StrictMode -Version 2.0

function Obtener-ColumnasAuditoriaPerfil {
    <# .SYNOPSIS Describe el contrato existente propuesto de eventos sin instalarlo ni alterar las siete tablas base. #>
    return [ordered]@{ id_evento=@('bigint',0,'unsigned','auto_increment'); clave_idempotencia=@('char',36,'ascii',''); huella_solicitud=@('char',64,'ascii',''); id_perfil=@('int',0,'unsigned',''); id_permiso=@('int',0,'unsigned',''); perfil_codigo=@('varchar',80,'',''); permiso_codigo=@('varchar',120,'',''); id_actor=@('int',0,'unsigned',''); operacion=@('varchar',12,'ascii',''); estado_anterior=@('varchar',8,'ascii',''); estado_actual=@('varchar',8,'ascii',''); cambio_aplicado=@('tinyint',0,'',''); motivo=@('varchar',250,'',''); usuarios_afectados=@('int',0,'unsigned',''); request_id=@('varchar',64,'',''); fecha_utc=@('datetime',0,'','') }
}

function Leer-AuditoriaPerfil {
    <# .SYNOPSIS Lee metadatos y solo eventos identificados por el plan; nunca descarga historia global ni ejecuta DDL. #>
    param($Estado,[string]$ConexionId,[string[]]$Claves=@())
    $perfil=Obtener-ConexionConfigurada $Estado $ConexionId; $conexion=Abrir-ConexionLectura $Estado $perfil; $principal=$null
    try {
        $tablas=@(Leer-FilasCatalogo $conexion "SELECT TABLE_NAME,ENGINE FROM information_schema.TABLES WHERE TABLE_SCHEMA=@base AND TABLE_NAME='adm_rbac_evento'" @{base=$perfil.database})
        $columnas=@(Leer-FilasCatalogo $conexion "SELECT TABLE_NAME,COLUMN_NAME,DATA_TYPE,COLUMN_TYPE,IS_NULLABLE,CHARACTER_MAXIMUM_LENGTH,CHARACTER_SET_NAME,EXTRA FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=@base AND TABLE_NAME='adm_rbac_evento' ORDER BY ORDINAL_POSITION" @{base=$perfil.database})
        $indices=@(Leer-FilasCatalogo $conexion "SELECT TABLE_NAME,INDEX_NAME,COLUMN_NAME,SEQ_IN_INDEX FROM information_schema.STATISTICS WHERE TABLE_SCHEMA=@base AND TABLE_NAME='adm_rbac_evento' AND NON_UNIQUE=0 AND SUB_PART IS NULL ORDER BY INDEX_NAME,SEQ_IN_INDEX" @{base=$perfil.database})
        $referencias=@(Leer-FilasCatalogo $conexion "SELECT TABLE_NAME,COLUMN_NAME,CONSTRAINT_NAME,REFERENCED_TABLE_NAME,REFERENCED_COLUMN_NAME FROM information_schema.KEY_COLUMN_USAGE WHERE TABLE_SCHEMA=@base AND TABLE_NAME='adm_rbac_evento' ORDER BY CONSTRAINT_NAME,ORDINAL_POSITION" @{base=$perfil.database})
        $datos=@(); $esquema=@{tablas=$tablas;columnas=$columnas;indices=$indices;claves=$referencias}
        $compatible=Comprobar-EsquemaAuditoriaPerfil $esquema
        if($compatible -and $Claves.Count){
            $parametros=@{};$nombres=@();$i=0
            foreach($clave in $Claves){if($clave -cnotmatch '^[a-f0-9-]{36}$'){Lanzar-FalloAsistente 'INVALID_REQUEST'};$parametros['clave'+$i]=$clave;$nombres+='@clave'+$i;$i++}
            $datos=@(Leer-FilasCatalogo $conexion ('SELECT '+((Obtener-ColumnasAuditoriaPerfil).Keys -join ',')+' FROM adm_rbac_evento WHERE clave_idempotencia IN ('+($nombres -join ',')+') ORDER BY clave_idempotencia') $parametros)
        }
        return @{compatible=$compatible;schema=$esquema;events=$datos}
    }catch{$principal=$_.Exception;Convertir-FalloProveedor $principal 'consultar-auditoria-perfil'}
    finally{try{$conexion.Dispose()}catch{if($null -ne $principal){Agregar-FalloSecundario $principal $_.Exception}else{Lanzar-FalloAsistente 'QUERY_FAILED' 'consulta-rbac' 'liberar-auditoria-perfil' $_.Exception}}}
}

function Comprobar-EsquemaAuditoriaPerfil {
    <# .SYNOPSIS Comprueba columnas, tipos, nulabilidad, unicidad y referencias del DDL de eventos esperado. #>
    param($Esquema)
    if(@($Esquema.tablas).Count -ne 1 -or $Esquema.tablas[0].ENGINE -cne 'InnoDB'){return $false}
    $esperadas=Obtener-ColumnasAuditoriaPerfil
    if(@($Esquema.columnas).Count -ne $esperadas.Count){return $false}
    foreach($nombre in $esperadas.Keys){
        $filas=@($Esquema.columnas|Where-Object{$_.COLUMN_NAME -ceq $nombre});if($filas.Count -ne 1){return $false};$c=$filas[0];$e=$esperadas[$nombre]
        if($c.DATA_TYPE -cne $e[0] -or $c.IS_NULLABLE -cne 'NO'){return $false}
        if($e[1] -gt 0 -and $c.CHARACTER_MAXIMUM_LENGTH -ne $e[1]){return $false}
        if($e[2] -eq 'unsigned' -and $c.COLUMN_TYPE -notmatch '\bunsigned\b'){return $false}
        if($e[2] -eq 'ascii' -and $c.CHARACTER_SET_NAME -cne 'ascii'){return $false}
        if($e[3] -eq 'auto_increment' -and $c.EXTRA -notmatch 'auto_increment'){return $false}
    }
    foreach($nombre in @('id_evento','clave_idempotencia')){if(@($Esquema.indices|Group-Object {$_.INDEX_NAME}|Where-Object{$_.Count -eq 1 -and $_.Group[0].COLUMN_NAME -ceq $nombre}).Count -lt 1){return $false}}
    foreach($par in @(@('id_perfil','adm_perfil','id_perfil'),@('id_permiso','adm_permiso','id_permiso'),@('id_actor','remit_dest_interno','id_Remit_Dest_Int'))){if(@($Esquema.claves|Where-Object{$_.COLUMN_NAME -ceq $par[0] -and $_.REFERENCED_TABLE_NAME -ceq $par[1] -and $_.REFERENCED_COLUMN_NAME -ceq $par[2]}).Count -ne 1){return $false}}
    return $true
}

function Obtener-SnapshotPerfilesRbac {
    <# .SYNOPSIS Reutiliza las lecturas base y agrega solo los metadatos/eventos de auditoria pertinentes. #>
    param($Estado,[string]$ConexionId,[long]$OperadorId=0,[string[]]$Claves=@())
    $ids=@();if($OperadorId -gt 0){$ids=@($OperadorId)}
    $snapshot=Obtener-SnapshotRbac $Estado $ConexionId $ids
    $snapshot.auditoria=Leer-AuditoriaPerfil $Estado $ConexionId $Claves
    $snapshot.tables['adm_rbac_evento']=@($snapshot.auditoria.events)
    return $snapshot
}

function Comprobar-CodigoPerfilAdministrable {
    <# .SYNOPSIS Mantiene fuera del formulario el perfil reservado del bootstrap de seguridad. #>
    param($Codigo)
    $codigoValidado=Comprobar-CodigoRbac $Codigo 'perfil'
    if($codigoValidado -ceq 'ADMIN_SEGURIDAD_RBAC'){Lanzar-FalloAsistente 'ACCESS_DENIED' 'perfiles' 'proteger-bootstrap'}
    return $codigoValidado
}

function Consultar-PerfilesRbac {
    <# .SYNOPSIS Expone lista o detalle paginado con estado por permiso, sin mutar ni devolver miembros personales. #>
    param($Estado,$Solicitud)
    Comprobar-ClavesAsistente $Solicitud @('connectionId','perfilCodigo','page','pageSize') @('connectionId','perfilCodigo','page','pageSize')
    $id=Obtener-TextoAsistente $Solicitud.connectionId 60;$pagina=Obtener-NumeroAsistente $Solicitud.page 1 100000;$tamano=Obtener-NumeroAsistente $Solicitud.pageSize 1 200
    $codigo=Obtener-TextoAsistente $Solicitud.perfilCodigo 80 -Vacio;$snapshot=Obtener-SnapshotPerfilesRbac $Estado $id
    if($codigo -eq ''){return Seleccionar-PaginaRbac @($snapshot.tables.adm_perfil|Where-Object{$_.codigo -cne 'ADMIN_SEGURIDAD_RBAC'}) $pagina $tamano}
    $codigo=Comprobar-CodigoPerfilAdministrable $codigo;$perfil=Buscar-RegistroCodigo @($snapshot.tables.adm_perfil) 'codigo' $codigo
    if($null -eq $perfil){Lanzar-FalloAsistente 'CONFLICT' 'perfiles' 'resolver-perfil'}
    $filas=@();foreach($p in @($snapshot.tables.adm_permiso|Where-Object{$_.codigo -cmatch '^ADM_' -and $_.codigo -cnotmatch '^ADM_RBAC_'}|Sort-Object {$_.codigo})){
        $rel=@($snapshot.tables.adm_perfil_permiso|Where-Object{$_.id_perfil -eq $perfil.id_perfil -and $_.id_permiso -eq $p.id_permiso});if($rel.Count -gt 1){Lanzar-FalloAsistente 'SCHEMA_INVALID'}
        $estadoRelacion='ausente';if($rel.Count){$estadoRelacion='inactivo';if($rel[0].activo -eq 1){$estadoRelacion='activo'}}
        $filas+=@{codigo=$p.codigo;nombre=$p.nombre;modulo=$p.modulo;activo=$p.activo;estado=$estadoRelacion}
    }
    $r=Seleccionar-PaginaRbac $filas $pagina $tamano;$r.perfil=$perfil;$r.auditoriaDisponible=$snapshot.auditoria.compatible
    return $r
}

function Consultar-CatalogoPermisosPerfil {
    <# .SYNOPSIS Explora una pagina SQL de permisos por estado/modulo/busqueda sin materializar snapshots ni membresias. #>
    param($Estado,$Solicitud)
    $campos=@('connectionId','perfilCodigo','page','pageSize','buscar','modulo','estado')
    Comprobar-ClavesAsistente $Solicitud $campos $campos
    $conexionId=Obtener-TextoAsistente $Solicitud.connectionId 60
    $codigo=Obtener-TextoAsistente $Solicitud.perfilCodigo 80 -Vacio
    if($codigo -ne ''){$codigo=Comprobar-CodigoPerfilAdministrable $codigo}
    $pagina=Obtener-NumeroAsistente $Solicitud.page 1 100000
    $tamano=Obtener-NumeroAsistente $Solicitud.pageSize 1 200
    $buscar=Obtener-TextoAsistente $Solicitud.buscar 120 -Vacio
    $modulo=Obtener-TextoAsistente $Solicitud.modulo 80 -Vacio
    if($Solicitud.estado -cnotin @('activo','ausente','inactivo')){Lanzar-FalloAsistente 'INVALID_REQUEST' 'perfiles' 'validar-filtro-catalogo'}
    $configuracion=Obtener-ConexionConfigurada $Estado $conexionId
    $conexion=Abrir-ConexionLectura $Estado $configuracion
    $transaccion=$null;$principal=$null
    try {
        $transaccion=$conexion.BeginTransaction([Data.IsolationLevel]::RepeatableRead)
        [void](Leer-MetadatosLectura $conexion $configuracion $Estado $transaccion)
        [void](Leer-EsquemaRbac $conexion $configuracion.database $transaccion)
        $perfil=$null;$perfilId=0L
        if($codigo -ne ''){
            $perfiles=@(Leer-FilasCatalogo $conexion 'SELECT codigo,nombre,descripcion,activo,id_perfil FROM adm_perfil WHERE BINARY codigo=BINARY @codigo LIMIT 2' @{codigo=$codigo} $transaccion)
            if($perfiles.Count -ne 1){Lanzar-FalloAsistente 'CONFLICT' 'perfiles' 'resolver-perfil'}
            $perfil=$perfiles[0];$perfilId=$perfil.id_perfil
        }
        $parametros=@{perfil=$perfilId;buscar=$buscar;modulo=$modulo;estado=$Solicitud.estado;tamano=$tamano;inicio=($pagina-1)*$tamano}
        $desde=" FROM adm_permiso p LEFT JOIN adm_perfil_permiso pp ON pp.id_permiso=p.id_permiso AND pp.id_perfil=@perfil"
        $administrables=" WHERE BINARY LEFT(p.codigo,4)=BINARY 'ADM_' AND BINARY LEFT(p.codigo,9)<>BINARY 'ADM_RBAC_'"
        $estadoSql="CASE WHEN pp.id_permiso IS NULL THEN 'ausente' WHEN pp.activo=1 THEN 'activo' ELSE 'inactivo' END"
        $conteos=@{activo=0;ausente=0;inactivo=0}
        $resumen=@(Leer-FilasCatalogo $conexion ('SELECT '+$estadoSql+' AS estado,COUNT(*) AS cantidad'+$desde+$administrables+' GROUP BY '+$estadoSql) $parametros $transaccion)
        foreach($fila in $resumen){$conteos[$fila.estado]=[long]$fila.cantidad}
        $modulos=@(Leer-FilasCatalogo $conexion ('SELECT DISTINCT p.modulo FROM adm_permiso p'+$administrables+' ORDER BY p.modulo') @{} $transaccion|ForEach-Object{$_.modulo})
        $filtro=$administrables+' AND ('+$estadoSql+")=@estado AND (@modulo='' OR BINARY p.modulo=BINARY @modulo)"
        $filtro+=" AND (@buscar='' OR CONVERT(CONCAT_WS(' ',p.codigo,p.nombre,p.modulo,p.descripcion) USING utf8) COLLATE utf8_general_ci LIKE CONCAT('%',CONVERT(REPLACE(REPLACE(REPLACE(@buscar,'=','=='),'%','=%'),'_','=_') USING utf8),'%') COLLATE utf8_general_ci ESCAPE '=')"
        $total=@(Leer-FilasCatalogo $conexion ('SELECT COUNT(*) AS cantidad'+$desde+$filtro) $parametros $transaccion)[0].cantidad
        $items=@(Leer-FilasCatalogo $conexion ('SELECT p.codigo,p.nombre,p.descripcion,p.modulo,p.activo,'+$estadoSql+' AS estado'+$desde+$filtro+' ORDER BY BINARY p.codigo LIMIT @tamano OFFSET @inicio') $parametros $transaccion)
        $transaccion.Commit()
        $auditoria=Leer-AuditoriaPerfil $Estado $conexionId
        return @{items=$items;total=[long]$total;page=$pagina;pageSize=$tamano;perfil=$perfil;conteos=$conteos;modulos=$modulos;auditoriaDisponible=$auditoria.compatible;limiteCambios=100}
    } catch {$principal=$_.Exception;Convertir-FalloProveedor $principal 'consultar-catalogo-perfil'}
    finally {
        foreach($recurso in @($transaccion,$conexion)){
            if($null -ne $recurso){try{$recurso.Dispose()}catch{if($null -ne $principal){Agregar-FalloSecundario $principal $_.Exception}else{Lanzar-FalloAsistente 'QUERY_FAILED' 'consulta-rbac' 'liberar-catalogo-perfil' $_.Exception}}}
        }
    }
}

function Obtener-ImpactoCambiosPerfil {
    <# .SYNOPSIS Distingue miembros potenciales y retencion por otros perfiles con conteos totales y muestra acotada. #>
    param($Modelo,$Snapshot,$Perfil)
    $miembros=@();if($null -ne $Perfil){$miembros=@($Snapshot.tables.adm_usuario_perfil|Where-Object{$_.id_perfil -eq $Perfil.id_perfil -and $_.activo -eq 1}|ForEach-Object{$_.id_Remit_Dest_Int}|Sort-Object -Unique)}
    $detalle=@();$cambios=@($Modelo.profilePairs|Where-Object{$_.action -in @('insertar','revocar','reactivar')})
    foreach($par in $cambios){
        $permiso=Buscar-RegistroCodigo @($Snapshot.tables.adm_permiso) 'codigo' $par.permissionCode;$conservan=@();$pierden=@()
        if($par.action -eq 'revocar'){foreach($usuario in $miembros){
            $otros=@($Snapshot.tables.adm_usuario_perfil|Where-Object{$_.id_Remit_Dest_Int -eq $usuario -and $_.activo -eq 1 -and $_.id_perfil -ne $Perfil.id_perfil}|ForEach-Object{$_.id_perfil})
            $activos=@($Snapshot.tables.adm_perfil|Where-Object{$_.id_perfil -in $otros -and $_.activo -eq 1}|ForEach-Object{$_.id_perfil})
            if(@($Snapshot.tables.adm_perfil_permiso|Where-Object{$_.id_perfil -in $activos -and $_.id_permiso -eq $permiso.id_permiso -and $_.activo -eq 1}).Count){$conservan+=$usuario}else{$pierden+=$usuario}
        }}
        $detalle+=@{permiso=$par.permissionCode;accion=$par.action;potenciales=$miembros.Count;conservanPorOtroPerfil=$conservan.Count;pierdenEnNuevaSesion=$pierden.Count;muestraConservan=@($conservan|Select-Object -First 200);muestraPierden=@($pierden|Select-Object -First 200)}
    }
    return @{total=$(if($cambios.Count){$miembros.Count}else{0});sample=@($miembros|Select-Object -First 200);addedPermissions=@($cambios|Where-Object{$_.action -eq 'insertar'}|ForEach-Object{$_.permissionCode});removedPermissions=@($cambios|Where-Object{$_.action -eq 'revocar'}|ForEach-Object{$_.permissionCode});reactivatedPermissions=@($cambios|Where-Object{$_.action -eq 'reactivar'}|ForEach-Object{$_.permissionCode});additionalPermissions=@();profiles=@();cambios=$detalle}
}

function Crear-ModeloPerfilIndependiente {
    <# .SYNOPSIS Compone perfil y pares explicitos, conserva equivalentes y no utiliza nodos de menu. #>
    param($Solicitud,$Snapshot,[string]$PlanId)
    Comprobar-ClavesAsistente $Solicitud @('connectionId','operacion','perfil','operadorGestionId','motivo','cambios') @('connectionId','operacion','perfil','operadorGestionId','motivo','cambios')
    if($Solicitud.operacion -cnotin @('crear','mantener')){Lanzar-FalloAsistente 'INVALID_REQUEST'}
    $camposPerfil=@('codigo');if($Solicitud.operacion -ceq 'crear'){$camposPerfil=@('codigo','nombre','descripcion')}
    Comprobar-ClavesAsistente $Solicitud.perfil $camposPerfil $camposPerfil
    $codigo=Comprobar-CodigoPerfilAdministrable $Solicitud.perfil.codigo;$operador=Obtener-NumeroAsistente $Solicitud.operadorGestionId;$motivo=Obtener-TextoAsistente $Solicitud.motivo 250
    if(@($Snapshot.tables.remit_dest_interno|Where-Object{$_.id_Remit_Dest_Int -eq $operador}).Count -ne 1){Lanzar-FalloAsistente 'CONFLICT' 'identidad' 'validar-responsable-destino'}
    if($Solicitud.cambios -isnot [array] -or $Solicitud.cambios.Count -gt 100){Lanzar-FalloAsistente 'INVALID_REQUEST'}
    $actual=Buscar-RegistroCodigo @($Snapshot.tables.adm_perfil) 'codigo' $codigo
    if(($null -eq $actual -and $Solicitud.operacion -eq 'mantener') -or ($null -ne $actual -and $actual.activo -ne 1)){Lanzar-FalloAsistente 'CONFLICT' 'perfiles' 'resolver-perfil'}
    if($Solicitud.operacion -eq 'crear'){$campos=@{codigo=$codigo;nombre=(Obtener-TextoAsistente $Solicitud.perfil.nombre 120);descripcion=(Obtener-TextoAsistente $Solicitud.perfil.descripcion 250 -Vacio);activo=1}}else{$campos=@{codigo=$actual.codigo;nombre=$actual.nombre;descripcion=$actual.descripcion;activo=1}}
    foreach($campo in @('codigo','nombre','descripcion')){if($null -ne $campos[$campo]){Comprobar-TextoDestino $Snapshot 'adm_perfil' $campo $campos[$campo]};if($null -ne $actual -and [string]$actual[$campo] -cne [string]$campos[$campo]){Lanzar-FalloAsistente 'CONFLICT' 'perfiles' 'comparar-perfil'}}
    $accionPerfil='insertar';if($null -ne $actual){$accionPerfil='conservar'}
    $perfil=@{fields=$campos;existing=$actual;action=$accionPerfil}
    $m=@{recorrido='perfiles';actor=@{usuarioGestionId=$null;operadorGestionId=$operador;motivo=$motivo;reactivar=$false};user=$null;assignment=$null;nodes=@();permissions=(New-Object Collections.ArrayList);profiles=@($perfil);profile=$perfil;menuPairs=@();profilePairs=(New-Object Collections.ArrayList);orderChanges=@();warnings=@('Los cambios de perfil afectan a sus miembros. Otros perfiles pueden conservar un permiso. Los JWT emitidos no se invalidan; renovar sesion.','El asistente solo consulta y genera archivos: el DBA revisa y aplica SQL en el destino. Elegir responsable no lo autentica como usuario de producto.');applicable=$true;events=@();plantillaHash=(Obtener-HuellaAsistente $Solicitud);modulo=@{codigo='ADMIN_PERFILES';version='1.0.0'}}
    $vistos=@{};foreach($cambio in $Solicitud.cambios){
        Comprobar-ClavesAsistente $cambio @('permisoCodigo','accion','estadoEsperado') @('permisoCodigo','accion','estadoEsperado')
        $cp=Comprobar-CodigoRbac $cambio.permisoCodigo 'permiso';if($cp.StartsWith('ADM_RBAC_')){Lanzar-FalloAsistente 'ACCESS_DENIED' 'perfiles' 'proteger-bootstrap'}
        if($vistos.ContainsKey($cp) -or $cambio.accion -cnotin @('agregar','quitar','reactivar') -or $cambio.estadoEsperado -cnotin @('ausente','activo','inactivo')){Lanzar-FalloAsistente 'INVALID_REQUEST'};$vistos[$cp]=$true
        if($Solicitud.operacion -eq 'crear' -and $cambio.accion -cne 'agregar'){Lanzar-FalloAsistente 'INVALID_REQUEST'}
        $p=Buscar-RegistroCodigo @($Snapshot.tables.adm_permiso) 'codigo' $cp;if($null -eq $p -or $p.activo -ne 1){Lanzar-FalloAsistente 'CONFLICT' 'perfiles' 'resolver-permiso'}
        $rel=@();if($null -ne $actual){$rel=@($Snapshot.tables.adm_perfil_permiso|Where-Object{$_.id_perfil -eq $actual.id_perfil -and $_.id_permiso -eq $p.id_permiso})};if($rel.Count -gt 1){Lanzar-FalloAsistente 'SCHEMA_INVALID'}
        $estado='ausente';$previa=$null;if($rel.Count){$previa=$rel[0];$estado='inactivo';if($previa.activo -eq 1){$estado='activo'}}
        if($estado -cne $cambio.estadoEsperado){Lanzar-FalloAsistente 'CONFLICT' 'perfiles' 'comparar-estado-esperado'}
        $accion='conservar';$final=$estado
        switch($cambio.accion){
            'agregar'{if($estado -eq 'inactivo'){Lanzar-FalloAsistente 'CONFLICT' 'perfiles' 'exigir-reactivacion-explicita'};if($estado -eq 'ausente'){$accion='insertar';$final='activo'}}
            'quitar'{if($estado -eq 'activo'){$accion='revocar';$final='inactivo'}}
            'reactivar'{if($estado -eq 'ausente'){Lanzar-FalloAsistente 'CONFLICT' 'perfiles' 'exigir-relacion-previa'};if($estado -eq 'inactivo'){$accion='reactivar';$final='activo'}}
        }
        if($estado -eq 'ausente' -and $accion -eq 'conservar'){$accion='ausente'}
        [void]$m.permissions.Add(@{fields=@{codigo=$p.codigo;nombre=$p.nombre;descripcion=$p.descripcion;modulo=$p.modulo;activo=1};existing=$p;action='conservar'})
        [void]$m.profilePairs.Add(@{profileCode=$codigo;permissionCode=$cp;existing=$previa;action=$accion;before=$estado;after=$final})
    }
    $m.sharedImpact=Obtener-ImpactoCambiosPerfil $m $Snapshot $actual
    foreach($par in @($m.profilePairs|Where-Object{$_.action -in @('insertar','revocar','reactivar')})){
        if(-not $Snapshot.auditoria.compatible){$m.applicable=$false;$m.warnings+= 'Falta auditoria compatible adm_rbac_evento. Solicite al DBA revisar y aplicar su DDL separado antes de exportar este mantenimiento.'}
        $operacion='asignar';if($par.action -eq 'revocar'){$operacion='revocar'};if($par.action -eq 'reactivar'){$operacion='reactivar'}
        $m.events+=@{clave_idempotencia=[Guid]::NewGuid().ToString();huella_solicitud=(Obtener-HuellaAsistente @{perfil=$codigo;permiso=$par.permissionCode;accion=$operacion;antes=$par.before;despues=$par.after;actor=$operador;motivo=$motivo});id_perfil=(Crear-ReferenciaRbac 'adm_perfil' $codigo);id_permiso=(Crear-ReferenciaRbac 'adm_permiso' $par.permissionCode);perfil_codigo=$codigo;permiso_codigo=$par.permissionCode;id_actor=$operador;operacion=$operacion;estado_anterior=$par.before.ToUpperInvariant();estado_actual=$par.after.ToUpperInvariant();cambio_aplicado=1;motivo=$motivo;usuarios_afectados=$m.sharedImpact.total;request_id=$PlanId;fecha_utc=@{expresion='utc'}}
    }
    if($Snapshot.auditoria.compatible){foreach($evento in $m.events){foreach($campo in $evento.Keys){if($evento[$campo] -is [string]){Comprobar-TextoDestino @{schema=$Snapshot.auditoria.schema} 'adm_rbac_evento' $campo $evento[$campo]}}}}
    return $m
}

function Crear-PlanPerfilIndependiente {
    <# .SYNOPSIS Integra el mantenimiento al ciclo vigente de planes privados sin ejecutar escrituras. #>
    param($Estado,$Sesion,$Solicitud,[string]$RequestId='')
    Comprobar-ClavesAsistente $Solicitud @('connectionId','operacion','perfil','operadorGestionId','motivo','cambios') @('connectionId','operacion','perfil','operadorGestionId','motivo','cambios')
    $conexionId=Obtener-TextoAsistente $Solicitud.connectionId 60;$operador=Obtener-NumeroAsistente $Solicitud.operadorGestionId
    $snapshot=Obtener-SnapshotPerfilesRbac $Estado $conexionId $operador;$id=[Guid]::NewGuid().ToString('N')
    $correlacion=$id;if($RequestId -ne ''){$correlacion=$RequestId}
    $modelo=Crear-ModeloPerfilIndependiente $Solicitud $snapshot $correlacion;$copia=Convertir-AObjetoSimple $Solicitud
    $plan=@{id=$id;sessionId=$Sesion.id;connectionId=$conexionId;request=$copia;snapshot=$snapshot;model=$modelo;revision=1;fingerprint='';expires=[DateTime]::UtcNow.AddMinutes(15);packageId=$null}
    $plan.fingerprint=Obtener-HuellaAsistente @{request=$copia;snapshot=(Obtener-SnapshotAlcancePerfilesRbac $plan $snapshot)}
    $Estado.plans[$id]=$plan;return Obtener-PlanPublico $plan
}

function Obtener-SnapshotAlcancePerfilesRbac {
    <# .SYNOPSIS Protege relaciones y vias alternativas de miembros relevantes, excluyendo actividad ajena e historia global. #>
    param($Plan,$Snapshot)
    $m=$Plan.model;$codigo=$m.profile.fields.codigo;$perfil=Buscar-RegistroCodigo @($Snapshot.tables.adm_perfil) 'codigo' $codigo
    $asignaciones=@();if($null -ne $perfil){$asignaciones=@($Snapshot.tables.adm_usuario_perfil|Where-Object{$_.id_perfil -eq $perfil.id_perfil})}
    $usuarios=@($asignaciones|Where-Object{$_.activo -eq 1}|ForEach-Object{$_.id_Remit_Dest_Int}|Sort-Object -Unique)
    $roles=@($Snapshot.tables.adm_usuario_perfil|Where-Object{$_.id_Remit_Dest_Int -in $usuarios});$ids=@($roles|ForEach-Object{$_.id_perfil}|Sort-Object -Unique);if($null -ne $perfil){$ids+= $perfil.id_perfil}
    $perfiles=@($Snapshot.tables.adm_perfil|Where-Object{$_.id_perfil -in $ids});$relaciones=@($Snapshot.tables.adm_perfil_permiso|Where-Object{$_.id_perfil -in $ids})
    $idsPermiso=@($relaciones|ForEach-Object{$_.id_permiso});$codigos=@($m.permissions|ForEach-Object{$_.fields.codigo})
    $tablas=[ordered]@{adm_perfil=$perfiles;adm_permiso=@($Snapshot.tables.adm_permiso|Where-Object{$_.id_permiso -in $idsPermiso -or $_.codigo -cin $codigos});adm_perfil_permiso=$relaciones;remit_dest_interno=@($Snapshot.tables.remit_dest_interno|Where-Object{$_.id_Remit_Dest_Int -eq $m.actor.operadorGestionId})}
    if($null -ne $perfil -or $roles.Count){$tablas['adm_usuario_perfil']=@(@($asignaciones)+@($roles)|Sort-Object @{Expression={$_.id_Remit_Dest_Int}},@{Expression={$_.id_perfil}} -Unique)}
    if(-not $m.permissions.Count -and -not $relaciones.Count){$tablas.Remove('adm_permiso');$tablas.Remove('adm_perfil_permiso')}
    $schema=@{columnas=@($Snapshot.schema.columnas|Where-Object{$tablas.Contains($_.TABLE_NAME)})};foreach($k in @('tablas','claves','indices')){$schema[$k]=@();if($Snapshot.schema.Contains($k)){$schema[$k]=@($Snapshot.schema[$k]|Where-Object{$tablas.Contains($_.TABLE_NAME)})}}
    $audit=$null;if($m.events.Count){$audit=$Snapshot.auditoria;$tablas['adm_rbac_evento']=@($Snapshot.tables.adm_rbac_evento);foreach($k in @('columnas','tablas','claves','indices')){$schema[$k]+= @($audit.schema[$k])}}
    $miembros=@();if($null -ne $perfil){$miembros=@(@{perfilCodigo=$codigo;ids=$usuarios})}
    $codigosPerfil=@($perfiles|ForEach-Object{$_.codigo});if($codigo -cnotin $codigosPerfil){$codigosPerfil+=$codigo}
    return @{metadata=$Snapshot.metadata;schema=$schema;tables=$tablas;miembros=$miembros;menus=@();perfiles=$codigosPerfil;rolesMiembros=$usuarios;auditoriaCompatible=$(if($null -ne $audit){$audit.compatible}else{$null})}
}
