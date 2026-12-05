Set-StrictMode -Version 2.0

function Obtener-SnapshotAlcancePlanRbac {
    <# .SYNOPSIS Proyecta filas y conjuntos de dependencias del plan sin incluir catalogos ajenos ni auditoria de otros miembros. #>
    param($Plan, $Snapshot)
    if($Plan.model.recorrido -eq 'perfiles'){return Obtener-SnapshotAlcancePerfilesRbac $Plan $Snapshot}
    $modelo = $Plan.model
    $menus = @{}; $permisos = @{}; $perfiles = @{}; $usuarios = @{}; $rutas = @{}
    foreach ($nodo in $modelo.nodes) { $menus[$nodo.fields.ValueNode] = $true; $menus[$nodo.parentCode] = $true; if ($nodo.fields.UrlNode) { $rutas[$nodo.fields.UrlNode] = $true } }
    foreach ($orden in $modelo.orderChanges) { $menus[$orden.existing.ValueNode] = $true }
    foreach ($permiso in $modelo.permissions) { $permisos[$permiso.fields.codigo] = $true }
    $declarados = @(); if ($modelo.Contains('profiles')) { $declarados = @($modelo.profiles) } elseif ($null -ne $modelo.profile) { $declarados = @($modelo.profile) }
    foreach ($perfil in $declarados) { $perfiles[$perfil.fields.codigo] = $true }
    foreach ($id in @($modelo.actor.usuarioGestionId, $modelo.actor.operadorGestionId)) { if ($null -ne $id) { $usuarios[[string]$id] = $true } }
    $cambio = $true
    while ($cambio) {
        $cambio = $false
        foreach ($fila in $Snapshot.tables.ra_menu_principal) {
            if (-not $menus.ContainsKey($fila.ValueNode)) { continue }
            foreach ($padre in @($Snapshot.tables.ra_menu_principal | Where-Object { $_.IdMenuPrincipal -eq $fila.IdPadre })) {
                if (-not $menus.ContainsKey($padre.ValueNode)) { $menus[$padre.ValueNode] = $true; $cambio = $true }
            }
        }
    }
    $nodos = @($Snapshot.tables.ra_menu_principal | Where-Object { $menus.ContainsKey($_.ValueNode) -or ($_.UrlNode -ne '' -and $rutas.ContainsKey($_.UrlNode)) })
    $idsMenu = @($nodos | ForEach-Object { $_.IdMenuPrincipal })
    $filasPerfil = @($Snapshot.tables.adm_perfil | Where-Object { $perfiles.ContainsKey($_.codigo) })
    $idsPerfil = @($filasPerfil | ForEach-Object { $_.id_perfil })
    $enlacesMenu = @($Snapshot.tables.adm_menu_permiso | Where-Object { $_.id_menu_principal -in $idsMenu })
    $enlacesPerfil = @($Snapshot.tables.adm_perfil_permiso | Where-Object { $_.id_perfil -in $idsPerfil })
    $idsPermiso = @(@($enlacesMenu) + @($enlacesPerfil) | ForEach-Object { $_.id_permiso })
    foreach ($permiso in @($Snapshot.tables.adm_permiso | Where-Object { $_.id_permiso -in $idsPermiso })) { $permisos[$permiso.codigo] = $true }
    $asignaciones = @()
    if ($null -ne $modelo.assignment) { $asignaciones = @($Snapshot.tables.adm_usuario_perfil | Where-Object { $_.id_perfil -in $idsPerfil -and $_.id_Remit_Dest_Int -eq $modelo.actor.usuarioGestionId }) }
    $miembros = @()
    foreach ($perfil in $declarados) {
        $agregaPermisos = @($modelo.profilePairs | Where-Object { $_.profileCode -ceq $perfil.fields.codigo -and $_.action -eq 'insertar' }).Count -gt 0
        if (-not $agregaPermisos) { continue }
        $actual = @($filasPerfil | Where-Object { $_.codigo -ceq $perfil.fields.codigo })
        $ids = @(); if ($actual.Count -eq 1) { $ids = @($Snapshot.tables.adm_usuario_perfil | Where-Object { $_.id_perfil -eq $actual[0].id_perfil -and $_.activo -eq 1 } | ForEach-Object { $_.id_Remit_Dest_Int } | Sort-Object) }
        $miembros += @{ perfilCodigo = $perfil.fields.codigo; ids = $ids }
    }
    $tablas = [ordered]@{}
    $candidatas = [ordered]@{
        ra_menu_principal = $nodos
        adm_permiso = @($Snapshot.tables.adm_permiso | Where-Object { $permisos.ContainsKey($_.codigo) })
        adm_perfil = $filasPerfil
        adm_menu_permiso = $enlacesMenu
        adm_perfil_permiso = $enlacesPerfil
        adm_usuario_perfil = $asignaciones
        remit_dest_interno = @($Snapshot.tables.remit_dest_interno | Where-Object { $usuarios.ContainsKey([string]$_.id_Remit_Dest_Int) })
    }
    $registros = @(Obtener-RegistrosPlan $Plan)
    foreach ($tabla in $candidatas.Keys) {
        if (@($candidatas[$tabla]).Count -or @($registros | Where-Object { $_.table -eq $tabla }).Count -or ($tabla -eq 'remit_dest_interno' -and $usuarios.Count) -or ($tabla -eq 'adm_usuario_perfil' -and $miembros.Count)) { $tablas[$tabla] = @($candidatas[$tabla]) }
    }
    $esquema = @{ columnas = @($Snapshot.schema.columnas | Where-Object { $tablas.Contains($_.TABLE_NAME) }) }
    foreach ($campo in @('tablas','claves','indices')) { if ($Snapshot.schema.Contains($campo)) { $esquema[$campo] = @($Snapshot.schema[$campo] | Where-Object { $tablas.Contains($_.TABLE_NAME) }) } }
    return @{ metadata = $Snapshot.metadata; schema = $esquema; tables = $tablas; miembros = $miembros; menus = @($menus.Keys | Sort-Object); perfiles = @($perfiles.Keys | Sort-Object) }
}

function Convertir-MetadatosColumnaSqlRbac {
    <# .SYNOPSIS Representa metadatos sin perdida: texto HEX, longitud decimal y marcador exclusivo para NULL. #>
    param($Columna)
    $extra = ''; if ($Columna.Contains('EXTRA')) { $extra = $Columna.EXTRA }
    $valores = @($Columna.COLUMN_TYPE,$Columna.IS_NULLABLE,$Columna.CHARACTER_MAXIMUM_LENGTH,$Columna.CHARACTER_SET_NAME,$extra)
    $partes = @()
    for ($i=0; $i -lt $valores.Count; $i++) {
        if ($null -eq $valores[$i]) { $partes += '~' }
        elseif ($i -eq 2) { $partes += [Convert]::ToString($valores[$i],[Globalization.CultureInfo]::InvariantCulture) }
        else { $partes += ([BitConverter]::ToString([Text.Encoding]::UTF8.GetBytes([string]$valores[$i]))).Replace('-','') }
    }
    return ($partes -join ':')
}

function Crear-CondicionesEsquemaAcotadoSqlRbac {
    <# .SYNOPSIS Compara todas las columnas requeridas mediante un CASE por tabla, sin hashes ni agregados truncables. #>
    param($Alcance, [string]$VersionServidor)
    $condiciones = New-Object Collections.ArrayList
    $tablas = @($Alcance.tables.Keys | Sort-Object)
    $literales = @($tablas | ForEach-Object { Convertir-ValorSqlRbac $_ $VersionServidor })
    if ($tablas.Count) { [void]$condiciones.Add("((SELECT COUNT(*) FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND ENGINE='InnoDB' AND TABLE_NAME IN (" + ($literales -join ',') + '))=' + $tablas.Count + ')') }
    foreach ($tabla in $tablas) {
        $admitidas=$script:ColumnasRbac[$tabla];if($tabla -eq 'adm_rbac_evento'){$admitidas=@((Obtener-ColumnasAuditoriaPerfil).Keys)}
        $columnas = @($Alcance.schema.columnas | Where-Object { $_.TABLE_NAME -eq $tabla -and $_.COLUMN_NAME -in $admitidas })
        if (-not $columnas.Count) { continue }
        $casos = @()
        foreach ($columna in $columnas) {
            $nombre = Convertir-ValorSqlRbac $columna.COLUMN_NAME $VersionServidor
            $esperado = Convertir-ValorSqlRbac (Convertir-MetadatosColumnaSqlRbac $columna) $VersionServidor
            $casos += ('    WHEN BINARY ' + $nombre + ' THEN ' + $esperado)
        }
        $charset = 'utf8'; if ($VersionServidor -match '^(5\.[5-9]|[6-9]\.|[1-9][0-9]\.)') { $charset = 'utf8mb4' }
        $texto = @('COLUMN_TYPE','IS_NULLABLE','CHARACTER_SET_NAME','EXTRA')
        $representaciones = @{}
        foreach ($campo in $texto) { $representaciones[$campo] = "IFNULL(BINARY HEX(CONVERT(" + $campo + ' USING ' + $charset + ")), _binary'~')" }
        $actual = "CONCAT_WS(_binary':'," + $representaciones.COLUMN_TYPE + ',' + $representaciones.IS_NULLABLE + ",IFNULL(BINARY CAST(CHARACTER_MAXIMUM_LENGTH AS CHAR),_binary'~')," + $representaciones.CHARACTER_SET_NAME + ',' + $representaciones.EXTRA + ')'
        $literalTabla = Convertir-ValorSqlRbac $tabla $VersionServidor
        [void]$condiciones.Add('((SELECT COALESCE(SUM(BINARY ' + $actual + " <=> BINARY CASE BINARY COLUMN_NAME`n" + ($casos -join "`n") + "`n    ELSE NULL END),0) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND BINARY TABLE_NAME=BINARY " + $literalTabla + ')=' + $columnas.Count + ')')
    }
    if ($tablas -contains 'ra_menu_principal') {
        [void]$condiciones.Add("((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='ra_menu_principal' AND COLUMN_NAME='IdMenuPrincipal' AND EXTRA LIKE '%auto_increment%')=1)")
    }
    foreach ($tabla in @('ra_menu_principal','adm_permiso','adm_perfil') | Where-Object { $_ -in $tablas }) {
        $campo = 'codigo'; if ($tabla -eq 'ra_menu_principal') { $campo = 'ValueNode' }
        [void]$condiciones.Add('EXISTS (SELECT 1 FROM information_schema.STATISTICS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME=' + (Convertir-ValorSqlRbac $tabla $VersionServidor) + " AND NON_UNIQUE=0 GROUP BY INDEX_NAME HAVING COUNT(*)=1 AND MIN(COLUMN_NAME)=" + (Convertir-ValorSqlRbac $campo $VersionServidor) + ')')
    }
    return $condiciones.ToArray()
}

function Crear-CondicionesRelacionesSqlRbac {
    <# .SYNOPSIS Cierra relaciones de menus/perfiles y membresias revisadas sin imponer conteos globales ni copiar personas ajenas. #>
    param($Plan, $Alcance, [object[]]$Registros)
    $version = $Plan.snapshot.metadata.version; $condiciones = New-Object Collections.ArrayList
    foreach ($config in @(@('menus','ra_menu_principal','IdMenuPrincipal','adm_menu_permiso','id_menu_principal'),@('perfiles','adm_perfil','id_perfil','adm_perfil_permiso','id_perfil'))) {
        foreach ($codigo in $Alcance[$config[0]]) {
            $referencia = Crear-ReferenciaRbac $config[1] $codigo
            $dueno = Convertir-ValorSqlRbac $referencia $version
            $columnaCodigo = 'codigo'; if ($config[1] -eq 'ra_menu_principal') { $columnaCodigo = 'ValueNode' }
            $fila = @($Plan.snapshot.tables[$config[1]] | Where-Object { $_[$columnaCodigo] -ceq $codigo })
            $previas = @(); if ($fila.Count -eq 1) { $id = $fila[0][$config[2]]; $previas = @($Plan.snapshot.tables[$config[3]] | Where-Object { $_[$config[4]] -eq $id }) }
            $nuevas = @($Registros | Where-Object { $_.table -eq $config[3] -and $_.action -eq 'insertar' -and $_.key[$config[4]].codigo -ceq $codigo })
            $adicionales = @($nuevas | ForEach-Object { '(SELECT COUNT(*) FROM ' + $config[3] + ' WHERE ' + (Crear-PredicadoFilaRbac $_.key $version) + ')' })
            $suma = '0'; if ($adicionales.Count) { $suma = $adicionales -join '+' }
            [void]$condiciones.Add('((SELECT COUNT(*) FROM ' + $config[3] + ' WHERE ' + $config[4] + '=' + $dueno + ')=' + $previas.Count + '+' + $suma + ')')
        }
    }
    foreach ($grupo in $Alcance.miembros) {
        $idPerfil = Convertir-ValorSqlRbac (Crear-ReferenciaRbac 'adm_perfil' $grupo.perfilCodigo) $version
        $anteriores = @($grupo.ids); $permitidos = @($anteriores)
        if ($null -ne $Plan.model.assignment -and $Plan.model.assignment.profileCode -ceq $grupo.perfilCodigo -and $Plan.model.assignment.action -in @('insertar','reactivar')) { $permitidos += @{ variableSql = 'usuario_destinatario_id' } }
        $filtro = ''; if ($permitidos.Count) { $filtro = ' AND id_Remit_Dest_Int NOT IN (' + (($permitidos | ForEach-Object { Convertir-ValorSqlRbac $_ $version }) -join ',') + ')' }
        [void]$condiciones.Add('((SELECT COUNT(*) FROM adm_usuario_perfil WHERE id_perfil=' + $idPerfil + ' AND activo=1' + $filtro + ')=0)')
        if ($anteriores.Count) { [void]$condiciones.Add('((SELECT COUNT(*) FROM adm_usuario_perfil WHERE id_perfil=' + $idPerfil + ' AND activo=1 AND id_Remit_Dest_Int IN (' + (($anteriores | ForEach-Object { Convertir-ValorSqlRbac $_ $version }) -join ',') + '))=' + $anteriores.Count + ')') }
    }
    foreach ($nodo in $Plan.model.nodes | Where-Object { $_.fields.UrlNode -ne '' }) {
        [void]$condiciones.Add('((SELECT COUNT(*) FROM ra_menu_principal WHERE BINARY UrlNode=BINARY ' + (Convertir-ValorSqlRbac $nodo.fields.UrlNode $version) + ' AND NOT (BINARY ValueNode=BINARY ' + (Convertir-ValorSqlRbac $nodo.fields.ValueNode $version) + '))=0)')
    }
    return $condiciones.ToArray()
}
