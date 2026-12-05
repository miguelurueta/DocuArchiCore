Set-StrictMode -Version 2.0

. (Join-Path $PSScriptRoot 'AlcancePlanRbac.ps1')
. (Join-Path $PSScriptRoot 'PerfilesRbac.ps1')

function Crear-ReferenciaRbac {
    <# .SYNOPSIS Representa una FK por codigo estable para resolver IDs autogenerados dentro del SQL. #>
    param([ValidateSet('adm_perfil','adm_permiso','ra_menu_principal')][string]$Tabla, [string]$Codigo)
    return @{ referencia = $Tabla; codigo = $Codigo }
}

function Obtener-RegistrosPlan {
    <# .SYNOPSIS Compone todas las filas y relaciones del plan sin usar sustituciones de scripts anteriores. #>
    param($Plan)
    $m = $Plan.model; $registros = New-Object Collections.ArrayList
    if ($m.recorrido -eq 'verificar') { return @() }
    foreach ($p in $m.permissions) {
        $campos = [ordered]@{}; foreach ($clave in $p.fields.Keys) { $campos[$clave] = $p.fields[$clave] }
        if ($p.action -eq 'insertar') { $campos['creado_en'] = @{ expresion = 'ahora' }; $campos['creado_por'] = $m.actor.operadorGestionId }
        [void]$registros.Add(@{ table = 'adm_permiso'; key = @{ codigo = $p.fields.codigo }; fields = $campos; action = $p.action; existing = $p.existing })
    }
    $perfiles = @(); if ($m.Contains('profiles')) { $perfiles = @($m.profiles) } elseif ($null -ne $m.profile) { $perfiles = @($m.profile) }
    foreach ($p in $perfiles) {
    $campos = [ordered]@{}; foreach ($clave in $p.fields.Keys) { $campos[$clave] = $p.fields[$clave] }
    if ($p.action -eq 'insertar') { $campos['creado_en'] = @{ expresion = 'ahora' }; $campos['creado_por'] = $m.actor.operadorGestionId }
    [void]$registros.Add(@{ table = 'adm_perfil'; key = @{ codigo = $p.fields.codigo }; fields = $campos; action = $p.action; existing = $p.existing })
    }
    foreach ($nodo in $m.nodes) {
        $campos = [ordered]@{}; foreach ($clave in $nodo.fields.Keys) { $campos[$clave] = $nodo.fields[$clave] }
        if ($nodo.action -eq 'insertar') { $campos.Remove('IdMenuPrincipal') }
        $campos.IdPadre = Crear-ReferenciaRbac 'ra_menu_principal' $nodo.parentCode
        [void]$registros.Add(@{ table = 'ra_menu_principal'; key = @{ ValueNode = $nodo.fields.ValueNode }; fields = $campos; action = $nodo.action; existing = $nodo.existing })
    }
    foreach ($par in $m.menuPairs) {
        $clave = @{ id_menu_principal = (Crear-ReferenciaRbac 'ra_menu_principal' $par.nodeCode); id_permiso = (Crear-ReferenciaRbac 'adm_permiso' $par.permissionCode) }
        $campos = [ordered]@{ id_menu_principal = $clave.id_menu_principal; id_permiso = $clave.id_permiso; activo = 1 }
        if ($par.action -eq 'insertar') { $campos['creado_en'] = @{ expresion = 'ahora' }; $campos['creado_por'] = $m.actor.operadorGestionId }
        [void]$registros.Add(@{ table = 'adm_menu_permiso'; key = $clave; fields = $campos; action = $par.action; existing = $par.existing })
    }
    foreach ($par in $m.profilePairs) {
        $clave = @{ id_perfil = (Crear-ReferenciaRbac 'adm_perfil' $par.profileCode); id_permiso = (Crear-ReferenciaRbac 'adm_permiso' $par.permissionCode) }
        if($par.action -eq 'ausente'){[void]$registros.Add(@{table='adm_perfil_permiso';key=$clave;fields=@{};action='ausente';existing=$null});continue}
        $campos = [ordered]@{ id_perfil = $clave.id_perfil; id_permiso = $clave.id_permiso; activo = 1 }
        if($par.action -eq 'revocar'){$campos.activo=0}
        if ($par.action -in @('insertar','reactivar')) { $campos['asignado_en'] = @{ expresion = 'ahora' }; $campos['asignado_por'] = $m.actor.operadorGestionId }
        [void]$registros.Add(@{ table = 'adm_perfil_permiso'; key = $clave; fields = $campos; action = $par.action; existing = $par.existing })
    }
    if($m.Contains('events')){foreach($evento in $m.events){[void]$registros.Add(@{table='adm_rbac_evento';key=@{clave_idempotencia=$evento.clave_idempotencia};fields=$evento;action='insertar';existing=$null})}}
    $a = $m.assignment
    if ($null -ne $a -and $a.action -in @('insertar','reactivar')) {
        $clave = @{ id_Remit_Dest_Int = $m.actor.usuarioGestionId; id_perfil = (Crear-ReferenciaRbac 'adm_perfil' $a.profileCode) }
        $campos = [ordered]@{ id_Remit_Dest_Int = $clave.id_Remit_Dest_Int; id_perfil = $clave.id_perfil; activo = 1; asignado_en = @{ expresion = 'ahora' }; asignado_por = $m.actor.operadorGestionId; motivo = $m.actor.motivo }
        [void]$registros.Add(@{ table = 'adm_usuario_perfil'; key = $clave; fields = $campos; action = $a.action; existing = $a.existing })
    } elseif ($null -ne $a -and $null -ne $a.existing) {
        [void]$registros.Add(@{ table = 'adm_usuario_perfil'; key = @{ id_Remit_Dest_Int = $a.existing.id_Remit_Dest_Int; id_perfil = $a.existing.id_perfil }; fields = $a.existing; action = 'conservar'; existing = $a.existing })
    }
    foreach ($orden in $m.orderChanges) { [void]$registros.Add(@{ table = 'ra_menu_principal'; key = @{ IdMenuPrincipal = $orden.existing.IdMenuPrincipal }; fields = @{ Orden = $orden.newOrder }; action = 'reordenar'; existing = $orden.existing }) }
    return $registros.ToArray()
}

function Obtener-RegistrosSqlPlanRbac {
    <# .SYNOPSIS Proyecta personas variables solo para SQL; conserva modelo y auditorias historicas. #>
    param($Plan)
    foreach ($original in @(Obtener-RegistrosPlan $Plan)) {
        $registro = @{}; foreach ($campo in $original.Keys) { $registro[$campo] = $original[$campo] }
        foreach ($nombre in @('key','fields')) {
            $copia = [ordered]@{}; foreach ($campo in $original[$nombre].Keys) { $copia[$campo] = $original[$nombre][$campo] }; $registro[$nombre] = $copia
        }
        if ($registro.action -eq 'insertar' -and $registro.table -in @('adm_permiso','adm_perfil','adm_menu_permiso')) { $registro.fields.creado_por = @{ variableSql = 'responsable_id' } }
        if ($registro.action -in @('insertar','reactivar') -and $registro.table -in @('adm_perfil_permiso','adm_usuario_perfil')) { $registro.fields.asignado_por = @{ variableSql = 'responsable_id' } }
        if ($registro.table -eq 'adm_usuario_perfil') {
            $registro.key.id_Remit_Dest_Int = @{ variableSql = 'usuario_destinatario_id' }
            $registro.fields.id_Remit_Dest_Int = @{ variableSql = 'usuario_destinatario_id' }
        }
        if ($registro.table -eq 'adm_rbac_evento') { $registro.fields.id_actor = @{ variableSql = 'responsable_id' } }
        $registro
    }
}

function Convertir-ValorSqlRbac {
    <# .SYNOPSIS Codifica valores como hex UTF-8 o referencias de servidor, sin depender de escapes SQL. #>
    param($Valor, [string]$VersionServidor)
    if ($null -eq $Valor) { return 'NULL' }
    if ($Valor -is [System.Collections.IDictionary]) {
        if ($Valor.Contains('variableSql')) {
            if ($Valor.variableSql -notin @('responsable_id','usuario_destinatario_id')) { Lanzar-FalloAsistente 'INVALID_REQUEST' }
            return '@' + $Valor.variableSql
        }
        if ($Valor.Contains('expresion') -and $Valor.expresion -eq 'ahora') { return 'NOW()' }
        if ($Valor.Contains('expresion') -and $Valor.expresion -eq 'utc') { return 'UTC_TIMESTAMP()' }
        if (-not $Valor.Contains('referencia') -or $Valor.referencia -notin @('adm_perfil','adm_permiso','ra_menu_principal')) { Lanzar-FalloAsistente 'INVALID_REQUEST' }
        $id = 'id_perfil'; $campo = 'codigo'
        if ($Valor.referencia -eq 'adm_permiso') { $id = 'id_permiso' }
        if ($Valor.referencia -eq 'ra_menu_principal') { $id = 'IdMenuPrincipal'; $campo = 'ValueNode' }
        $literal = Convertir-ValorSqlRbac $Valor.codigo $VersionServidor
        return '(SELECT ' + $id + ' FROM ' + $Valor.referencia + ' WHERE BINARY ' + $campo + ' <=> BINARY ' + $literal + ')'
    }
    if ($Valor -is [bool]) { if ($Valor) { return '1' }; return '0' }
    if ($Valor -is [ValueType]) { return ([IFormattable]$Valor).ToString($null, [Globalization.CultureInfo]::InvariantCulture) }
    $texto = [string]$Valor
    if ($texto -eq '') { return "''" }
    if ($texto -cmatch '^[\x20-\x7E]+$' -and -not $texto.Contains('\')) { return "'" + $texto.Replace("'", "''") + "'" }
    $hex = ([BitConverter]::ToString([Text.Encoding]::UTF8.GetBytes($texto))).Replace('-', '')
    $charset = 'utf8'; if ($VersionServidor -match '^(5\.[5-9]|[6-9]\.|[1-9][0-9]\.)') { $charset = 'utf8mb4' }
    return 'CONVERT(0x' + $hex + ' USING ' + $charset + ')'
}

function Crear-PredicadoFilaRbac {
    <# .SYNOPSIS Compara valores exactos y null de una fila usando solo identificadores controlados. #>
    param($Campos, [string]$VersionServidor, [string[]]$Excluir = @())
    $partes = @()
    foreach ($campo in $Campos.Keys | Sort-Object) {
        if ($campo -in $Excluir) { continue }
        if ($campo -cnotmatch '^[A-Za-z_][A-Za-z0-9_]*$') { Lanzar-FalloAsistente 'INVALID_REQUEST' }
        $valor = $Campos[$campo]
        if ($null -eq $valor) { $partes += ('`' + $campo + '` IS NULL'); continue }
        if ($valor -is [System.Collections.IDictionary] -and $valor.Contains('expresion')) { $partes += ('`' + $campo + '` IS NOT NULL'); continue }
        $literal = Convertir-ValorSqlRbac $valor $VersionServidor
        if ($valor -is [string]) {
            $charset = 'utf8'; if ($VersionServidor -match '^(5\.[5-9]|[6-9]\.|[1-9][0-9]\.)') { $charset = 'utf8mb4' }
            $partes += ('BINARY CONVERT(`' + $campo + '` USING ' + $charset + ') <=> BINARY ' + $literal)
        } else { $partes += ('`' + $campo + '` <=> ' + $literal) }
    }
    if ($partes.Count -eq 0) { return '1=1' }
    $filas = @()
    for ($inicio=0; $inicio -lt $partes.Count; $inicio+=3) {
        $fin = [Math]::Min($inicio+2,$partes.Count-1)
        $filas += ($partes[$inicio..$fin] -join ' AND ')
    }
    return '(' + ($filas -join "`n    AND ") + ')'
}

function Crear-CondicionesSnapshotSql {
    <# .SYNOPSIS Protege filas y dependencias de la operacion, permite replay equivalente y tolera actividad ajena al alcance. #>
    param($Plan, [object[]]$Registros)
    $version = $Plan.snapshot.metadata.version
    $condiciones = New-Object Collections.ArrayList
    $literalBase = Convertir-ValorSqlRbac $Plan.snapshot.metadata.database $version
    [void]$condiciones.Add('(BINARY DATABASE() <=> BINARY ' + $literalBase + ')')
    [void]$condiciones.Add('(BINARY VERSION() <=> BINARY ' + (Convertir-ValorSqlRbac $version $version) + ')')
    $alcance = Obtener-SnapshotAlcancePlanRbac $Plan $Plan.snapshot
    foreach ($condicion in @(Crear-CondicionesEsquemaAcotadoSqlRbac $alcance $version)) { [void]$condiciones.Add($condicion) }
    foreach ($tabla in $alcance.tables.Keys) {
        if ($tabla -eq 'remit_dest_interno') { continue } # Las personas se validan por variable, no por el ID original.
        $filas = @($alcance.tables[$tabla])
        $nuevas = @($Registros | Where-Object { $_.table -eq $tabla -and $_.action -eq 'insertar' })
        foreach ($fila in $filas) {
            $actualizaciones = @($Registros | Where-Object { $_.table -eq $tabla -and $_.action -in @('reactivar','reordenar','revocar') -and (Convertir-AJsonAsistente $_.existing) -ceq (Convertir-AJsonAsistente $fila) })
            if ($tabla -eq 'adm_usuario_perfil' -and $null -ne $Plan.model.assignment -and $null -ne $Plan.model.assignment.existing -and (Convertir-AJsonAsistente $fila) -ceq (Convertir-AJsonAsistente $Plan.model.assignment.existing)) {
                $copia = @{}; foreach ($campo in $fila.Keys) { $copia[$campo] = $fila[$campo] }; $copia.id_Remit_Dest_Int = @{ variableSql = 'usuario_destinatario_id' }; $fila = $copia
            }
            $predicado = Crear-PredicadoFilaRbac $fila $version
            if ($actualizaciones.Count -eq 1) {
                $actualizacion = $actualizaciones[0]
                $alternativo = '(' + (Crear-PredicadoFilaRbac $fila $version @($actualizacion.fields.Keys)) + ' AND ' + (Crear-PredicadoFilaRbac $actualizacion.fields $version) + ')'
                $predicado = '(' + $predicado + ' OR ' + $alternativo + ')'
            }
            [void]$condiciones.Add('((SELECT COUNT(*) FROM ' + $tabla + ' WHERE ' + $predicado + ')=1)')
        }
        foreach ($registro in $nuevas) {
            $identidad = Crear-PredicadoFilaRbac $registro.key $version
            $campos = Crear-PredicadoFilaRbac $registro.fields $version
            [void]$condiciones.Add('((SELECT COUNT(*) FROM ' + $tabla + ' WHERE ' + $identidad + ')=0 OR ((SELECT COUNT(*) FROM ' + $tabla + ' WHERE ' + $identidad + ')=1 AND (SELECT COUNT(*) FROM ' + $tabla + ' WHERE ' + $identidad + ' AND ' + $campos + ')=1))')
        }
    }
    foreach ($condicion in @(Crear-CondicionesRelacionesSqlRbac $Plan $alcance $Registros)) { [void]$condiciones.Add($condicion) }
    foreach($registro in @($Registros|Where-Object{$_.action -eq 'ausente'})){[void]$condiciones.Add('((SELECT COUNT(*) FROM '+$registro.table+' WHERE '+(Crear-PredicadoFilaRbac $registro.key $version)+')=0)')}
    if($Plan.model.recorrido -eq 'perfiles'){
        foreach($usuario in $alcance.rolesMiembros){$cantidad=@($alcance.tables.adm_usuario_perfil|Where-Object{$_.id_Remit_Dest_Int -eq $usuario}).Count;[void]$condiciones.Add('((SELECT COUNT(*) FROM adm_usuario_perfil WHERE id_Remit_Dest_Int='+(Convertir-ValorSqlRbac $usuario $version)+')='+$cantidad+')')}
        foreach($evento in $Plan.model.events){
            $registroEvento=@($Registros|Where-Object{$_.table -eq 'adm_rbac_evento' -and $_.key.clave_idempotencia -ceq $evento.clave_idempotencia})[0]
            $par=@($Plan.model.profilePairs|Where-Object{$_.permissionCode -ceq $evento.permiso_codigo})[0]
            $registroPar=@($Registros|Where-Object{$_.table -eq 'adm_perfil_permiso' -and $_.key.id_permiso.codigo -ceq $par.permissionCode})[0]
            $claveEvento=Crear-PredicadoFilaRbac $registroEvento.key $version;$eventoExacto=Crear-PredicadoFilaRbac $registroEvento.fields $version
            $estadoPrevio='((SELECT COUNT(*) FROM adm_perfil_permiso WHERE '+(Crear-PredicadoFilaRbac $registroPar.key $version)+')=0)'
            if($null -ne $par.existing){$estadoPrevio='((SELECT COUNT(*) FROM adm_perfil_permiso WHERE '+(Crear-PredicadoFilaRbac $par.existing $version)+')=1)'}
            $estadoFinal='((SELECT COUNT(*) FROM adm_perfil_permiso WHERE '+(Crear-PredicadoFilaRbac $registroPar.fields $version)+')=1)'
            [void]$condiciones.Add('(((SELECT COUNT(*) FROM adm_rbac_evento WHERE '+$claveEvento+')=0 AND '+$estadoPrevio+') OR ((SELECT COUNT(*) FROM adm_rbac_evento WHERE '+$eventoExacto+')=1 AND '+$estadoFinal+'))')
        }
        if($Plan.model.events.Count){
            [void]$condiciones.Add("EXISTS (SELECT 1 FROM information_schema.STATISTICS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='adm_rbac_evento' AND NON_UNIQUE=0 GROUP BY INDEX_NAME HAVING COUNT(*)=1 AND MIN(COLUMN_NAME)='clave_idempotencia' AND MAX(SUB_PART) IS NULL)")
            foreach($ref in @(@('id_perfil','adm_perfil','id_perfil'),@('id_permiso','adm_permiso','id_permiso'),@('id_actor','remit_dest_interno','id_Remit_Dest_Int'))){[void]$condiciones.Add("((SELECT COUNT(*) FROM information_schema.KEY_COLUMN_USAGE WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='adm_rbac_evento' AND COLUMN_NAME='"+$ref[0]+"' AND REFERENCED_TABLE_NAME='"+$ref[1]+"' AND REFERENCED_COLUMN_NAME='"+$ref[2]+"')=1)")}
        }
    }
    return $condiciones.ToArray()
}

function Crear-ConfiguracionPersonasSqlRbac {
    <# .SYNOPSIS Declara las personas configurables en cada archivo, sin heredar valores de otra conexion. #>
    param($Plan)
    $version = $Plan.snapshot.metadata.version
    $destinatario = $null
    if ($null -ne $Plan.model.assignment) { $destinatario = $Plan.model.actor.usuarioGestionId }
    return @(
        '-- CONFIGURACION EDITABLE: ajustar estos dos SET antes de ejecutar ESTE archivo completo.',
        '-- Responsable: autor de nuevas auditorias; no es el usuario de conexion MySQL.',
        '-- Destinatario: solo para una asignacion ya solicitada; en otro caso conservar NULL.',
        ('SET @responsable_id := ' + (Convertir-ValorSqlRbac $Plan.model.actor.operadorGestionId $version) + ';'),
        ('SET @usuario_destinatario_id := ' + (Convertir-ValorSqlRbac $destinatario $version) + ';')
    )
}

function Crear-ComprobacionesSqlRbac {
    <# .SYNOPSIS Evalua y cuenta cada condicion; concatena diagnostico binario y exige terminar todas antes de habilitar DML. #>
    param($Plan)
    $registros = @(Obtener-RegistrosSqlPlanRbac $Plan)
    $condiciones = @(Crear-CondicionesSnapshotSql $Plan $registros)
    $personas = @('responsable_id')
    if ($null -ne $Plan.model.assignment) { $personas += 'usuario_destinatario_id' }
    else { $condiciones += '(@usuario_destinatario_id IS NULL)' }
    foreach ($persona in $personas) {
        $condiciones += ('(@' + $persona + " REGEXP '^[1-9][0-9]*$' AND @" + $persona + ' BETWEEN 1 AND 4294967295)')
        $condiciones += ('((SELECT COUNT(*) FROM remit_dest_interno WHERE id_Remit_Dest_Int=@' + $persona + ' AND Estado_Usuario=1)=1)')
    }
    $fallos = "_binary'PLAN_NO_APLICABLE'"
    if ($Plan.model.applicable) { $fallos = "_binary''" }
    'SET @asistente_aplicar := 0;'
    'SET @asistente_comprobadas := 0;'
    'SET @asistente_fallos := ' + $fallos + ';'
    $numero = 0
    foreach ($condicion in $condiciones) {
        $numero++
        $codigo = 'C' + $numero.ToString('D4')
        "SET @asistente_comprobadas := @asistente_comprobadas + IF(" + $condicion + ",1,IF((@asistente_fallos := CONCAT_WS(_binary',',NULLIF(@asistente_fallos,_binary''),_binary'" + $codigo + "')) IS NOT NULL,1,0));"
    }
    "SET @asistente_aplicar := IF(@asistente_comprobadas=" + $numero + " AND @asistente_fallos=_binary'',1,0);"
    'SELECT @asistente_aplicar AS precondiciones_ok;'
    ('SELECT @asistente_fallos AS comprobaciones_fallidas,@asistente_comprobadas AS comprobaciones_realizadas,' + $numero + ' AS comprobaciones_esperadas FROM DUAL WHERE @asistente_aplicar=0;')
}

function Formatear-ListaSqlRbac {
    <# .SYNOPSIS Agrupa expresiones ya codificadas para que el registro SQL pueda revisarse sin lineas desmesuradas. #>
    param([string[]]$Elementos, [int]$PorLinea = 4)
    $filas = @()
    for ($inicio=0; $inicio -lt $Elementos.Count; $inicio+=$PorLinea) { $fin = [Math]::Min($inicio+$PorLinea-1,$Elementos.Count-1); $filas += ('  ' + ($Elementos[$inicio..$fin] -join ', ')) }
    return ($filas -join ",`n")
}

function Crear-SqlPrevalidacionRbac {
    <# .SYNOPSIS Diagnostica el plan en una transaccion propia que siempre cierra con ROLLBACK, sin aplicar DML. #>
    param($Plan)
    $lineas = New-Object Collections.ArrayList
    foreach ($linea in @('-- DIAGNOSTICO AUTONOMO: no aplica cambios y cierra su propia transaccion.', '-- Usar una conexion dedicada sin transacciones pendientes y un cliente con parada al primer error.', '-- No habilita otro archivo: cada alternativa 02 vuelve a validar por si misma.', ('-- Plan: ' + $Plan.id + ' / revision ' + $Plan.revision))) { [void]$lineas.Add($linea) }
    foreach ($linea in @(Crear-ConfiguracionPersonasSqlRbac $Plan)) { [void]$lineas.Add($linea) }
    [void]$lineas.Add('START TRANSACTION;')
    foreach ($linea in @(Crear-ComprobacionesSqlRbac $Plan)) { [void]$lineas.Add($linea) }
    [void]$lineas.Add('SET @asistente_aplicar := 0;')
    [void]$lineas.Add('ROLLBACK;')
    return ($lineas -join "`n")
}

function Crear-SqlEnsayoRbac {
    <# .SYNOPSIS Conserva la alternativa de ensayo del DML tipado, finalizando en ROLLBACK. #>
    param($Plan)
    return Crear-SqlOperacionRbac $Plan 'ensayo'
}

function Crear-SqlAplicacionRbac {
    <# .SYNOPSIS Genera la alternativa definitiva del mismo DML tipado, finalizando en COMMIT. #>
    param($Plan)
    return Crear-SqlOperacionRbac $Plan 'aplicacion'
}

function Crear-SqlOperacionRbac {
    <# .SYNOPSIS Emite DML tipado y guardas del plan con terminacion controlada segun modo, sin sustituir SQL. #>
    param($Plan,[ValidateSet('ensayo','aplicacion')][string]$Modo)
    $registros = @(Obtener-RegistrosSqlPlanRbac $Plan)
    $version = $Plan.snapshot.metadata.version
    $lineas = New-Object Collections.ArrayList
    $descripcionModo='-- ENSAYO: termina en ROLLBACK y revierte los cambios. No los guarda.'
    $terminador='ROLLBACK;'
    if($Modo -eq 'aplicacion'){$descripcionModo='-- APLICACION DEFINITIVA: termina en COMMIT y guarda los cambios.';$terminador='COMMIT;'}
    foreach ($linea in @('-- ARCHIVO AUTONOMO: configurar y ejecutar completo, sin ejecutar 00 previamente.', $descripcionModo, '-- Usar una conexion dedicada sin transacciones pendientes y un cliente con parada al primer error.', '-- Este archivo inicia su transaccion y vuelve a comprobar personas, esquema y estado del plan.', '-- Si hay error, detenerse y ejecutar ROLLBACK; no continuar hasta COMMIT.', '-- Solo es editable el bloque de configuracion; no mezclar fragmentos de otros archivos.', ('-- Plan: ' + $Plan.id + ' / revision ' + $Plan.revision))) { [void]$lineas.Add($linea) }
    foreach ($linea in @(Crear-ConfiguracionPersonasSqlRbac $Plan)) { [void]$lineas.Add($linea) }
    [void]$lineas.Add('START TRANSACTION;')
    foreach ($linea in @(Crear-ComprobacionesSqlRbac $Plan)) { [void]$lineas.Add($linea) }
    foreach ($registro in $registros) {
        if ($registro.action -in @('conservar','ausente')) { continue }
        $identidad = Crear-PredicadoFilaRbac $registro.key $version
        if ($registro.action -eq 'insertar') {
            $nombres = @($registro.fields.Keys | ForEach-Object { '`' + $_ + '`' })
            $valores = @($registro.fields.Keys | ForEach-Object { Convertir-ValorSqlRbac $registro.fields[$_] $version })
            [void]$lineas.Add('')
            [void]$lineas.Add('INSERT INTO ' + $registro.table + ' (')
            [void]$lineas.Add((Formatear-ListaSqlRbac $nombres))
            [void]$lineas.Add(') SELECT')
            [void]$lineas.Add((Formatear-ListaSqlRbac $valores))
            [void]$lineas.Add('FROM DUAL WHERE @asistente_aplicar=1')
            [void]$lineas.Add('  AND NOT EXISTS (SELECT 1 FROM ' + $registro.table + ' WHERE ' + $identidad + ');')
        } else {
            $asignaciones = @($registro.fields.Keys | Where-Object { $_ -notin $registro.key.Keys } | ForEach-Object { '`' + $_ + '`=' + (Convertir-ValorSqlRbac $registro.fields[$_] $version) })
            $diferente = '1=1'
            if ($registro.action -eq 'reactivar') { $diferente = 'activo=0' } else { $diferente = 'NOT ' + (Crear-PredicadoFilaRbac $registro.fields $version) }
            [void]$lineas.Add('UPDATE ' + $registro.table + ' SET ' + ($asignaciones -join ',') + ' WHERE @asistente_aplicar=1 AND ' + $identidad + ' AND ' + $diferente + ';')
        }
    }
    [void]$lineas.Add('')
    [void]$lineas.Add('SET @asistente_fallos := NULL;')
    [void]$lineas.Add('SET @asistente_comprobadas := NULL;')
    [void]$lineas.Add('SET @asistente_aplicar := 0;')
    [void]$lineas.Add($terminador)
    return ($lineas -join "`n")
}

function Crear-SqlVerificacionRbac {
    <# .SYNOPSIS Verifica configuracion y solo consulta asignacion cuando el plan la solicita. #>
    param($Plan)
    $version = $Plan.snapshot.metadata.version
    $lineas = @('-- VERIFICACION AUTONOMA: puede ejecutarse en una conexion nueva; no modifica datos.', '-- Configure en ESTE archivo los mismos valores de personas usados al aplicar.', '-- No acredita login ni pantalla React. HTTP sigue comparando el plan original y puede informar divergencia.')
    $lineas += @(Crear-ConfiguracionPersonasSqlRbac $Plan)
    $lineas += 'SELECT @responsable_id AS responsable_configurado,@usuario_destinatario_id AS destinatario_configurado;'
    if($Plan.model.Contains('events')){foreach($evento in $Plan.model.events){$lineas+='SELECT clave_idempotencia,perfil_codigo,permiso_codigo,operacion,estado_anterior,estado_actual,request_id,id_actor FROM adm_rbac_evento WHERE clave_idempotencia='+(Convertir-ValorSqlRbac $evento.clave_idempotencia $version)+';'}}
    $perfiles = @(); if ($Plan.model.Contains('profiles')) { $perfiles = @($Plan.model.profiles) } elseif ($null -ne $Plan.model.profile) { $perfiles = @($Plan.model.profile) }
    foreach ($perfil in $perfiles) {
        $codigo = Convertir-ValorSqlRbac $perfil.fields.codigo $version
        $lineas += 'SELECT id_perfil,codigo,nombre,activo,creado_por FROM adm_perfil WHERE BINARY codigo <=> BINARY ' + $codigo + ';'
        $lineas += 'SELECT p.codigo AS perfil,pe.codigo AS permiso,pp.activo,pp.asignado_por FROM adm_perfil_permiso pp JOIN adm_perfil p ON p.id_perfil=pp.id_perfil JOIN adm_permiso pe ON pe.id_permiso=pp.id_permiso WHERE BINARY p.codigo <=> BINARY ' + $codigo + ';'
    }
    if ($null -ne $Plan.model.assignment) {
        $usuario = '@usuario_destinatario_id'
        $codigo = Convertir-ValorSqlRbac $Plan.model.assignment.profileCode $version
        $lineas += 'SELECT up.id_Remit_Dest_Int,p.codigo,up.activo,up.asignado_en,up.asignado_por,up.revocado_en,up.revocado_por,up.motivo FROM adm_usuario_perfil up JOIN adm_perfil p ON p.id_perfil=up.id_perfil WHERE up.id_Remit_Dest_Int=' + $usuario + ' AND BINARY p.codigo <=> BINARY ' + $codigo + ';'
    }
    foreach ($nodo in $Plan.model.nodes) { $lineas += 'SELECT IdMenuPrincipal,ValueNode,IdPadre,Orden,VisibleNode,UrlNode FROM ra_menu_principal WHERE BINARY ValueNode <=> BINARY ' + (Convertir-ValorSqlRbac $nodo.fields.ValueNode $version) + ';' }
    foreach ($permiso in $Plan.model.permissions) { $lineas += 'SELECT codigo,activo,creado_por FROM adm_permiso WHERE BINARY codigo <=> BINARY ' + (Convertir-ValorSqlRbac $permiso.fields.codigo $version) + ';' }
    return $lineas -join "`n"
}

function Resolver-ValorRegistroActual {
    <# .SYNOPSIS Resuelve referencias de un registro esperado contra el snapshot posterior. #>
    param($Valor, $Snapshot)
    if ($Valor -is [System.Collections.IDictionary] -and $Valor.Contains('referencia')) {
        $campo = 'codigo'; $id = 'id_perfil'
        if ($Valor.referencia -eq 'adm_permiso') { $id = 'id_permiso' }
        if ($Valor.referencia -eq 'ra_menu_principal') { $campo = 'ValueNode'; $id = 'IdMenuPrincipal' }
        $fila = Buscar-RegistroCodigo @($Snapshot.tables[$Valor.referencia]) $campo $Valor.codigo
        if ($null -eq $fila) { return $null }; return $fila[$id]
    }
    return $Valor
}

function Comparar-PlanAplicadoRbac {
    <# .SYNOPSIS Distingue datos pendientes/coincidentes/divergentes por lecturas reales, sin declarar funcionalidad E2E. #>
    param($Estado, $Sesion, $Solicitud)
    Comprobar-ClavesAsistente $Solicitud @('planId','revision') @('planId','revision')
    $plan = Obtener-PlanSesion $Estado $Sesion $Solicitud.planId $Solicitud.revision -PermitirVencido
    $actual = Releer-SnapshotPlan $Estado $plan
    $diferencias = @()
    foreach ($registro in @(Obtener-RegistrosPlan $plan)) {
        $encontradas = @($actual.tables[$registro.table] | Where-Object {
            $coincide = $true
            foreach ($clave in $registro.key.Keys) {
                $valor = Resolver-ValorRegistroActual $registro.key[$clave] $actual
                if ($null -eq $valor -or [string]$_['' + $clave] -cne [string]$valor) { $coincide = $false }
            }
            $coincide
        })
        if($registro.action -eq 'ausente'){if($encontradas.Count){$diferencias+=@{table=$registro.table;action='ausente';status='estado-inesperado'}};continue}
        if ($encontradas.Count -ne 1) { $diferencias += @{ table = $registro.table; action = $registro.action; status = 'ausente-o-ambiguo' }; continue }
        foreach ($clave in $registro.fields.Keys) {
            $valor = $registro.fields[$clave]
            if ($valor -is [System.Collections.IDictionary] -and $valor.Contains('expresion')) {
                if ($null -eq $encontradas[0][$clave]) { $diferencias += @{ table = $registro.table; field = $clave; status = 'auditoria-ausente' } }
            } else {
                $esperado = Resolver-ValorRegistroActual $valor $actual
                if ([string]$encontradas[0][$clave] -cne [string]$esperado) { $diferencias += @{ table = $registro.table; field = $clave; status = 'diferente' } }
            }
        }
    }
    if ($plan.model.recorrido -eq 'verificar') {
        $perfil = Buscar-RegistroCodigo @($actual.tables.adm_perfil) 'codigo' $plan.model.profile.fields.codigo
        $asignacion = @()
        if ($null -ne $perfil) { $asignacion = @($actual.tables.adm_usuario_perfil | Where-Object { $_.id_Remit_Dest_Int -eq $plan.model.actor.usuarioGestionId -and $_.id_perfil -eq $perfil.id_perfil -and $_.activo -eq 1 }) }
        if ($null -eq $perfil -or $perfil.activo -ne 1 -or $asignacion.Count -ne 1) { $diferencias += @{ table = 'adm_usuario_perfil'; status = 'sin-asignacion-activa' } }
    }
    $estadoResultado = 'coincidente'
    if ($diferencias.Count) {
        $estadoResultado = 'divergente'
        if ((Obtener-HuellaAsistente (Obtener-SnapshotAlcancePlanRbac $plan $actual)) -ceq (Obtener-HuellaAsistente (Obtener-SnapshotAlcancePlanRbac $plan $plan.snapshot))) { $estadoResultado = 'pendiente' }
    }
    $asignacionResultado = 'no-solicitada'; if ($null -ne $plan.model.assignment) { $asignacionResultado = $plan.model.assignment.action }
    return @{ asignacion = $asignacionResultado; estado = $estadoResultado; diferencias = $diferencias; planId = $plan.id; datosComprobados = $true; loginComprobado = $false; pantallaComprobada = $false; advertencias = @($plan.model.warnings) }
}

function Exportar-PaqueteRbac {
    <# .SYNOPSIS Revalida revision y dependencias del plan, y publica un paquete atomico local sin aplicar SQL. #>
    param($Estado, $Sesion, $Solicitud)
    Comprobar-ClavesAsistente $Solicitud @('planId','revision','fingerprint','confirmaciones') @('planId','revision','fingerprint','confirmaciones')
    $plan = Obtener-PlanSesion $Estado $Sesion $Solicitud.planId $Solicitud.revision
    if ($plan.model.recorrido -eq 'verificar') { Lanzar-FalloAsistente 'INVALID_REQUEST' }
    if ($plan.model.Contains('assignment') -and $null -ne $plan.model.assignment) { Comprobar-AsignacionPruebaRbac $Estado $plan.connectionId $plan.model.assignment }
    if (-not $plan.model.applicable) { Lanzar-FalloAsistente 'CONFLICT' 'exportacion' 'exigir-plan-aplicable' }
    Comprobar-ClavesAsistente $Solicitud.confirmaciones @('revisionRevisada','impactoCompartido','reactivacion') @('revisionRevisada')
    $requeridas = (Obtener-PlanPublico $plan).confirmacionesRequeridas
    foreach ($clave in $Solicitud.confirmaciones.Keys) { if ($Solicitud.confirmaciones[$clave] -isnot [bool]) { Lanzar-FalloAsistente 'INVALID_REQUEST' } }
    foreach ($clave in $requeridas.Keys) { if ($requeridas[$clave] -and (-not $Solicitud.confirmaciones.Contains($clave) -or $Solicitud.confirmaciones[$clave] -ne $true)) { Lanzar-FalloAsistente 'INVALID_REQUEST' 'exportacion' 'confirmar-impacto' } }
    if ($Solicitud.fingerprint -cne $plan.fingerprint) { Lanzar-FalloAsistente 'CONFLICT' }
    $actual = Releer-SnapshotPlan $Estado $plan
    if ((Obtener-HuellaAsistente (Obtener-SnapshotAlcancePlanRbac $plan $actual)) -cne (Obtener-HuellaAsistente (Obtener-SnapshotAlcancePlanRbac $plan $plan.snapshot))) { Lanzar-FalloAsistente 'CONFLICT' 'exportacion' 'revalidar-snapshot' }
    if ($null -ne $plan.packageId) { return $Estado.packages[$plan.packageId].public }
    $id = [Guid]::NewGuid().ToString('N')
    $raiz = [IO.Path]::GetFullPath($Estado.outputRoot)
    $staging = Join-Path $raiz ($id + '.staging'); $destino = Join-Path $raiz $id
    $publicado = $false; $principal = $null
    try {
        if ([IO.Directory]::Exists($staging) -or [IO.Directory]::Exists($destino)) { Lanzar-FalloAsistente 'EXPORT_FAILED' }
        [void][IO.Directory]::CreateDirectory($staging)
        $datos = [ordered]@{ prevalidacion = @{ nombre = '00-prevalidacion.sql'; tipo = 'text/plain'; contenido = (Crear-SqlPrevalidacionRbac $plan) }; resumen = @{ nombre = '01-resumen.html'; tipo = 'text/html'; contenido = (Crear-InformeHtmlRbac $plan) }; ensayo = @{ nombre = '02-ensayo.sql'; tipo = 'text/plain'; contenido = (Crear-SqlEnsayoRbac $plan) }; aplicacion = @{ nombre = '02-aplicacion.sql'; tipo = 'text/plain'; contenido = (Crear-SqlAplicacionRbac $plan) }; verificacion = @{ nombre = '03-verificacion.sql'; tipo = 'text/plain'; contenido = (Crear-SqlVerificacionRbac $plan) } }
        $archivos = @(); $total = 0L
        foreach ($clave in $datos.Keys) {
            $entrada = $datos[$clave]; $bytes = [Text.Encoding]::UTF8.GetBytes($entrada.contenido)
            $total += $bytes.Length
            if ($total -gt 10MB) { Lanzar-FalloAsistente 'PACKAGE_LIMIT' }
            [IO.File]::WriteAllBytes((Join-Path $staging $entrada.nombre), $bytes)
            $archivos += @{ fileId = $clave; nombre = $entrada.nombre; mediaType = $entrada.tipo; sha256 = (Obtener-HuellaAsistente $bytes -Bytes); bytes = $bytes.Length }
        }
        $estadoPaquete = 'preparado-para-revision-dba'; if (-not $plan.model.applicable) { $estadoPaquete = 'borrador-no-aplicable' }
        $manifiesto = @{ packageId = $id; planId = $plan.id; revision = $plan.revision; fingerprint = $plan.fingerprint; templateVersion = 4; generatedAtUtc = [DateTime]::UtcNow.ToString('o'); estado = $estadoPaquete; files = $archivos }
        if ($plan.model.Contains('plantillaHash')) { $manifiesto.plantillaHash = $plan.model.plantillaHash; $manifiesto.modulo = $plan.model.modulo; $manifiesto.alcance = 'configuracion'; if ($null -ne $plan.model.assignment) { $manifiesto.alcance = 'configuracion-y-asignacion' } }
        if($plan.model.recorrido -eq 'perfiles'){$manifiesto.alcance='perfiles';$manifiesto.auditoriaRequerida=$plan.model.events.Count -gt 0}
        $bytes = [Text.Encoding]::UTF8.GetBytes((Convertir-AJsonAsistente $manifiesto))
        $total += $bytes.Length
        if ($total -gt 10MB) { Lanzar-FalloAsistente 'PACKAGE_LIMIT' }
        [IO.File]::WriteAllBytes((Join-Path $staging 'manifiesto.json'), $bytes)
        $lista = @($archivos) + @(@{ fileId = 'manifiesto'; nombre = 'manifiesto.json'; mediaType = 'application/json'; sha256 = (Obtener-HuellaAsistente $bytes -Bytes); bytes = $bytes.Length })
        [IO.Directory]::Move($staging, $destino)
        $publicado = $true
        $salida = @{ packageId = $id; planId = $plan.id; revision = $plan.revision; fingerprint = $plan.fingerprint; generatedAtUtc = $manifiesto.generatedAtUtc; estado = $estadoPaquete; files = $lista }
        $Estado.packages[$id] = @{ sessionId = $Sesion.id; root = $destino; public = $salida }
        $plan.packageId = $id
        return $salida
    } catch { $principal = $_.Exception; if ($null -ne (Obtener-FalloControlado $principal)) { throw }; Lanzar-FalloAsistente 'EXPORT_FAILED' 'exportacion' 'preparar-paquete' $principal }
    finally {
        if (-not $publicado -and [IO.Directory]::Exists($staging)) {
            try {
                $resuelto = [IO.Path]::GetFullPath($staging)
                if (-not $resuelto.StartsWith($raiz + [IO.Path]::DirectorySeparatorChar, [StringComparison]::OrdinalIgnoreCase)) { throw (New-Object InvalidOperationException 'STAGING_SCOPE_INVALID') }
                [IO.Directory]::Delete($resuelto, $true)
            } catch { if ($null -ne $principal) { Agregar-FalloSecundario $principal $_.Exception } else { Lanzar-FalloAsistente 'EXPORT_FAILED' 'exportacion' 'limpiar-staging' $_.Exception } }
        }
    }
}
