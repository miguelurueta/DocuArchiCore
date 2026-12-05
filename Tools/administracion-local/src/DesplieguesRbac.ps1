Set-StrictMode -Version 2.0

function Obtener-CapacidadAsignacionPrueba {
    <# .SYNOPSIS Deriva la capacidad de prueba de configuracion confiable y aislamiento, nunca del body HTTP. #>
    param($Conexion)
    return ($Conexion.Contains('purpose') -and $Conexion.purpose -ceq 'test' -and $Conexion.server -cin @('localhost','127.0.0.1','::1') -and $Conexion.organizationIsolation -ceq 'dedicated-database' -and -not [string]::IsNullOrWhiteSpace($Conexion.isolationReference) -and $Conexion.isolationReference -notmatch 'REEMPLAZAR')
}

function Comprobar-AsignacionPruebaRbac {
    <# .SYNOPSIS Rechaza asignaciones fuera de la base de prueba aprobada, tambien al exportar planes anteriores. #>
    param($Estado, [string]$ConexionId, $Asignacion)
    if ($null -eq $Asignacion) { return }
    $conexion = Obtener-ConexionConfigurada $Estado $ConexionId
    if (-not (Obtener-CapacidadAsignacionPrueba $conexion)) { Lanzar-FalloAsistente 'ACCESS_DENIED' 'asignacion' 'exigir-destino-prueba' }
}

function Ordenar-NodosDespliegueRbac {
    <# .SYNOPSIS Ordena padres antes de hijos para resolver sus referencias al ejecutar el SQL. #>
    param([object[]]$Nodos)
    $porCodigo = @{}; foreach ($nodo in $Nodos) { $porCodigo[$nodo.fields.ValueNode] = $nodo }
    $vistos = @{}; $ordenados = New-Object Collections.ArrayList
    while ($ordenados.Count -lt $Nodos.Count) {
        $previos = $ordenados.Count
        foreach ($nodo in $Nodos) {
            $codigo = $nodo.fields.ValueNode
            if (-not $vistos.ContainsKey($codigo) -and (-not $porCodigo.ContainsKey($nodo.parentCode) -or $vistos.ContainsKey($nodo.parentCode))) { [void]$ordenados.Add($nodo); $vistos[$codigo] = $true }
        }
        if ($ordenados.Count -eq $previos) { Lanzar-FalloAsistente 'CONFLICT' 'planificacion' 'ordenar-dependencias-menu' }
    }
    return ,@($ordenados)
}

function Crear-ModeloDespliegueRbac {
    <# .SYNOPSIS Compone navegacion y perfiles por datos contra el destino, con asignacion independiente opcional. #>
    param($Solicitud, $Plantilla, $Snapshot)
    $operadorId = Obtener-NumeroAsistente $Solicitud.operadorGestionId
    $operador = @($Snapshot.tables.remit_dest_interno | Where-Object { $_.id_Remit_Dest_Int -eq $operadorId })
    if ($operador.Count -ne 1) { Lanzar-FalloAsistente 'CONFLICT' 'identidad' 'validar-responsable-destino' }
    $motivo = Obtener-TextoAsistente $Solicitud.motivo 250
    $modelo = @{ recorrido = 'plantilla'; actor = @{ usuarioGestionId = $null; operadorGestionId = $operadorId; motivo = $motivo; reactivar = $false }; user = $null; assignment = $null; nodes = (New-Object Collections.ArrayList); permissions = (New-Object Collections.ArrayList); profiles = (New-Object Collections.ArrayList); profile = $null; menuPairs = (New-Object Collections.ArrayList); profilePairs = (New-Object Collections.ArrayList); orderChanges = (New-Object Collections.ArrayList); warnings = (New-Object Collections.ArrayList); applicable = $true; sharedImpact = @{ total = 0; sample = @(); addedPermissions = @(); additionalPermissions = @(); profiles = @() }; plantillaHash = (Obtener-HuellaAsistente $Plantilla); modulo = $Plantilla.modulo }
    [void](Comprobar-PadreAdministrativo @($Snapshot.tables.ra_menu_principal) 'ADM-PR-00')
    $raiz = Buscar-RegistroCodigo @($Snapshot.tables.ra_menu_principal) 'ValueNode' 'ADM-PR-00'
    $permisoRaiz = Buscar-RegistroCodigo @($Snapshot.tables.adm_permiso) 'codigo' 'ADM_MENU_VER'
    $relacionesRaiz = @($Snapshot.tables.adm_menu_permiso | Where-Object { $_.id_menu_principal -eq $raiz.IdMenuPrincipal })
    if ($null -eq $permisoRaiz -or $permisoRaiz.activo -ne 1 -or $relacionesRaiz.Count -ne 1 -or $relacionesRaiz[0].id_permiso -ne $permisoRaiz.id_permiso -or $relacionesRaiz[0].activo -ne 1) { Lanzar-FalloAsistente 'CONFLICT' 'planificacion' 'comprobar-menu-base' }
    if (-not $Snapshot.metadata.readOnly) { [void]$modelo.warnings.Add('Se utiliza root local por autorizacion expresa. La cuenta tiene permisos de escritura; el asistente ejecuta exclusivamente consultas SELECT y genera archivos para el DBA.') }
    if ($Solicitud.Contains('reservas') -and ($Solicitud.reservas -isnot [array] -or $Solicitud.reservas.Count -ne 0)) { Lanzar-FalloAsistente 'INVALID_REQUEST' 'planificacion' 'rechazar-reservas-manuales' }
    $porCodigo = @{}
    foreach ($def in $Plantilla.menus) {
        $actual = Buscar-RegistroCodigo @($Snapshot.tables.ra_menu_principal) 'ValueNode' $def.valueNode
        $solicitudNodo = @{ nombre = $def.nombre; valueNode = $def.valueNode; tipo = $def.tipo; padreValueNode = $def.padreValueNode; ruta = $def.ruta; icono = $def.icono; orden = $def.orden }
        $nodo = Crear-NodoMenuPropuesto $solicitudNodo $Snapshot
        $nodo.fields.ToltipNode = $def.tooltip; $nodo.fields.ValueCard = $def.valueCard
        Comprobar-TextoDestino $Snapshot 'ra_menu_principal' 'ToltipNode' $def.tooltip
        Comprobar-TextoDestino $Snapshot 'ra_menu_principal' 'ValueCard' $def.valueCard
        if ($null -ne $actual) { $nodo.fields.IdMenuPrincipal = $actual.IdMenuPrincipal; $nodo.existing = $actual; $nodo.action = 'conservar' }
        $porCodigo[$def.valueNode] = $nodo; [void]$modelo.nodes.Add($nodo)
    }
    foreach ($nodo in $modelo.nodes) {
        if ($porCodigo.ContainsKey($nodo.parentCode)) { $nodo.fields.IdPadre = $porCodigo[$nodo.parentCode].fields.IdMenuPrincipal }
        else { $padre = Comprobar-PadreAdministrativo @($Snapshot.tables.ra_menu_principal) $nodo.parentCode; $nodo.fields.IdPadre = $padre.IdMenuPrincipal }
        if ($null -ne $nodo.existing) {
            foreach ($campo in $nodo.fields.Keys) { if ([string]$nodo.existing[$campo] -cne [string]$nodo.fields[$campo]) { Lanzar-FalloAsistente 'CONFLICT' 'planificacion' 'comparar-nodo-existente' } }
        }
        if ($nodo.fields.UrlNode -ne '' -and @($Snapshot.tables.ra_menu_principal | Where-Object { $_.UrlNode -eq $nodo.fields.UrlNode -and $_.ValueNode -cne $nodo.fields.ValueNode }).Count) { Lanzar-FalloAsistente 'CONFLICT' 'planificacion' 'comparar-ruta' }
        # Una dependencia externa no puede descender de un nodo del propio plan: cerraria un ciclo mixto.
        $visitados = @{}; $codigo = $nodo.fields.ValueNode
        while ($codigo -cne 'ADM-PR-00') {
            if ($visitados.ContainsKey($codigo)) { Lanzar-FalloAsistente 'CONFLICT' 'planificacion' 'detectar-ciclo-destino' }; $visitados[$codigo] = $true
            if ($porCodigo.ContainsKey($codigo)) { $codigo = $porCodigo[$codigo].parentCode }
            else {
                $fila = Buscar-RegistroCodigo @($Snapshot.tables.ra_menu_principal) 'ValueNode' $codigo
                $padres = @($Snapshot.tables.ra_menu_principal | Where-Object { $_.IdMenuPrincipal -eq $fila.IdPadre })
                if ($padres.Count -ne 1) { Lanzar-FalloAsistente 'CONFLICT' }; $codigo = $padres[0].ValueNode
            }
        }
    }
    foreach ($def in $Plantilla.permisos) {
        $actual = Buscar-RegistroCodigo @($Snapshot.tables.adm_permiso) 'codigo' $def.codigo
        if (($null -eq $actual -and $def.modo -eq 'requerir') -or ($null -ne $actual -and $actual.activo -ne 1)) { Lanzar-FalloAsistente 'CONFLICT' 'planificacion' 'resolver-permiso' }
        if ($def.modo -eq 'requerir') { $campos = @{ codigo = $actual.codigo; nombre = $actual.nombre; descripcion = $actual.descripcion; modulo = $actual.modulo; activo = 1 } }
        else { $campos = @{ codigo = $def.codigo; nombre = $def.nombre; descripcion = $def.descripcion; modulo = $def.modulo; activo = 1 } }
        foreach ($campo in @('codigo','nombre','descripcion','modulo')) { if ($null -ne $campos[$campo]) { Comprobar-TextoDestino $Snapshot 'adm_permiso' $campo $campos[$campo] }; if ($null -ne $actual -and [string]$actual[$campo] -cne [string]$campos[$campo]) { Lanzar-FalloAsistente 'CONFLICT' 'planificacion' 'comparar-permiso' } }
        $accion = 'insertar'; if ($null -ne $actual) { $accion = 'conservar' }
        [void]$modelo.permissions.Add(@{ fields = $campos; existing = $actual; action = $accion })
    }
    $afectados = @{}
    foreach ($def in $Plantilla.perfiles) {
        $actual = Buscar-RegistroCodigo @($Snapshot.tables.adm_perfil) 'codigo' $def.codigo
        if (($null -eq $actual -and $def.modo -eq 'requerir') -or ($null -ne $actual -and $actual.activo -ne 1)) { Lanzar-FalloAsistente 'CONFLICT' 'planificacion' 'resolver-perfil' }
        if ($def.modo -eq 'requerir') { $campos = @{ codigo = $actual.codigo; nombre = $actual.nombre; descripcion = $actual.descripcion; activo = 1 } }
        else { $campos = @{ codigo = $def.codigo; nombre = $def.nombre; descripcion = $def.descripcion; activo = 1 } }
        foreach ($campo in @('codigo','nombre','descripcion')) { if ($null -ne $campos[$campo]) { Comprobar-TextoDestino $Snapshot 'adm_perfil' $campo $campos[$campo] }; if ($null -ne $actual -and [string]$actual[$campo] -cne [string]$campos[$campo]) { Lanzar-FalloAsistente 'CONFLICT' 'planificacion' 'comparar-perfil' } }
        $accion = 'insertar'; if ($null -ne $actual) { $accion = 'conservar' }
        $perfil = @{ fields = $campos; existing = $actual; action = $accion }; [void]$modelo.profiles.Add($perfil)
        $extras = @(); $agregados = @()
        if ($null -ne $actual) {
            $relaciones = @($Snapshot.tables.adm_perfil_permiso | Where-Object { $_.id_perfil -eq $actual.id_perfil -and $_.activo -eq 1 })
            $extras = @($relaciones | ForEach-Object { $rel = $_; @($Snapshot.tables.adm_permiso | Where-Object { $_.id_permiso -eq $rel.id_permiso -and $_.activo -eq 1 -and $_.codigo -cnotin $def.permisos } | ForEach-Object { $_.codigo }) })
            if ($def.modo -eq 'definir' -and $extras.Count) { Lanzar-FalloAsistente 'CONFLICT' 'planificacion' 'comparar-permisos-perfil' }
        }
        foreach ($codigo in $def.permisos) {
            $permiso = @($modelo.permissions | Where-Object { $_.fields.codigo -ceq $codigo })[0]
            $relaciones = @()
            if ($null -ne $actual -and $null -ne $permiso.existing) { $relaciones = @($Snapshot.tables.adm_perfil_permiso | Where-Object { $_.id_perfil -eq $actual.id_perfil -and $_.id_permiso -eq $permiso.existing.id_permiso }) }
            if ($relaciones.Count -gt 1 -or ($relaciones.Count -eq 1 -and $relaciones[0].activo -ne 1)) { Lanzar-FalloAsistente 'CONFLICT' 'planificacion' 'resolver-perfil-permiso' }
            $previa = $null; $accionPar = 'insertar'
            if ($relaciones.Count) { $previa = $relaciones[0]; $accionPar = 'conservar' } else { $agregados += $codigo }
            [void]$modelo.profilePairs.Add(@{ profileCode = $def.codigo; permissionCode = $codigo; existing = $previa; action = $accionPar })
        }
        $miembros = @()
        if ($null -ne $actual) { $miembros = @($Snapshot.tables.adm_usuario_perfil | Where-Object { $_.id_perfil -eq $actual.id_perfil -and $_.activo -eq 1 }) }
        if ($agregados.Count -and $null -ne $actual) { foreach ($miembro in $miembros) { $afectados[[string]$miembro.id_Remit_Dest_Int] = $miembro.id_Remit_Dest_Int } }
        $modelo.sharedImpact.profiles += @{ codigo = $def.codigo; total = $miembros.Count; addedPermissions = $agregados; additionalPermissions = $extras }
        $modelo.sharedImpact.addedPermissions += $agregados; $modelo.sharedImpact.additionalPermissions += $extras
    }
    $modelo.sharedImpact.total = $afectados.Count; $modelo.sharedImpact.sample = @($afectados.Values | Sort-Object | Select-Object -First 200)
    if ($modelo.profiles.Count) { $modelo.profile = $modelo.profiles[0] }
    foreach ($def in $Plantilla.enlacesMenu) {
        $nodo = $porCodigo[$def.valueNode]; $permiso = @($modelo.permissions | Where-Object { $_.fields.codigo -ceq $def.permisoCodigo })[0]
        $relaciones = @()
        if ($null -ne $nodo.existing -and $null -ne $permiso.existing) { $relaciones = @($Snapshot.tables.adm_menu_permiso | Where-Object { $_.id_menu_principal -eq $nodo.existing.IdMenuPrincipal -and $_.id_permiso -eq $permiso.existing.id_permiso }) }
        if ($relaciones.Count -gt 1 -or ($relaciones.Count -eq 1 -and $relaciones[0].activo -ne 1)) { Lanzar-FalloAsistente 'CONFLICT' 'planificacion' 'comparar-menu-permiso' }
        $previa = $null; $accion = 'insertar'; if ($relaciones.Count) { $previa = $relaciones[0]; $accion = 'conservar' }
        [void]$modelo.menuPairs.Add(@{ nodeCode = $def.valueNode; permissionCode = $def.permisoCodigo; existing = $previa; action = $accion })
    }
    foreach ($nodo in $modelo.nodes) {
        if ($null -eq $nodo.existing) { continue }
        foreach ($rel in @($Snapshot.tables.adm_menu_permiso | Where-Object { $_.id_menu_principal -eq $nodo.existing.IdMenuPrincipal })) {
            $per = @($Snapshot.tables.adm_permiso | Where-Object { $_.id_permiso -eq $rel.id_permiso })
            if ($per.Count -ne 1 -or $rel.activo -ne 1 -or @($modelo.menuPairs | Where-Object { $_.nodeCode -ceq $nodo.fields.ValueNode -and $_.permissionCode -ceq $per[0].codigo }).Count -ne 1) { Lanzar-FalloAsistente 'CONFLICT' 'planificacion' 'comparar-relaciones-menu' }
        }
    }
    foreach ($def in $Plantilla.ordenExistente) {
        $actual = Buscar-RegistroCodigo @($Snapshot.tables.ra_menu_principal) 'ValueNode' $def.valueNode
        if ($null -eq $actual -or $actual.VisibleNode -ne 1 -or $actual.TIpoModulo -cne 'ADM') { Lanzar-FalloAsistente 'CONFLICT' 'planificacion' 'resolver-orden' }
        $padres = @($Snapshot.tables.ra_menu_principal | Where-Object { $_.IdMenuPrincipal -eq $actual.IdPadre })
        if ($padres.Count -ne 1) { Lanzar-FalloAsistente 'CONFLICT' }; [void](Comprobar-PadreAdministrativo @($Snapshot.tables.ra_menu_principal) $padres[0].ValueNode)
        if ($actual.Orden -ne $def.orden) { [void]$modelo.orderChanges.Add(@{ existing = $actual; newOrder = $def.orden; action = 'reordenar' }) }
    }
    if ($null -ne $Solicitud.asignacion) {
        $asig = $Solicitud.asignacion
        Comprobar-ClavesAsistente $asig @('perfilCodigo','usuarioGestionId','reactivar') @('perfilCodigo','usuarioGestionId','reactivar')
        if ($asig.reactivar -isnot [bool]) { Lanzar-FalloAsistente 'INVALID_REQUEST' }
        $codigo = Comprobar-CodigoRbac $asig.perfilCodigo 'perfil'; $usuarioId = Obtener-NumeroAsistente $asig.usuarioGestionId
        $perfilesAsignados = @($modelo.profiles | Where-Object { $_.fields.codigo -ceq $codigo })
        $usuarios = @($Snapshot.tables.remit_dest_interno | Where-Object { $_.id_Remit_Dest_Int -eq $usuarioId })
        if ($perfilesAsignados.Count -ne 1 -or $usuarios.Count -ne 1) { Lanzar-FalloAsistente 'CONFLICT' 'identidad' 'validar-destinatario-prueba' }
        Comprobar-TextoDestino $Snapshot 'adm_usuario_perfil' 'motivo' $motivo
        $previas = @(); $perfil = $perfilesAsignados[0]
        if ($null -ne $perfil.existing) { $previas = @($Snapshot.tables.adm_usuario_perfil | Where-Object { $_.id_Remit_Dest_Int -eq $usuarioId -and $_.id_perfil -eq $perfil.existing.id_perfil }) }
        if ($previas.Count -gt 1) { Lanzar-FalloAsistente 'CONFLICT' }
        $previa = $null; $accion = 'insertar'
        if ($previas.Count) { $previa = $previas[0]; $accion = 'conservar'; if ($previa.activo -ne 1) { $accion = 'mantener-revocada'; if ($asig.reactivar) { $accion = 'reactivar' } } }
        $modelo.assignment = @{ existing = $previa; action = $accion; profileCode = $codigo; userId = $usuarioId }
        $modelo.actor.usuarioGestionId = $usuarioId; $modelo.actor.reactivar = $asig.reactivar; $modelo.user = $usuarios[0]
    }
    [void]$modelo.warnings.Add('Preparar navegacion no concede autorizacion de APIs ni comprueba login. La asignacion productiva se implementara en otro ticket.')
    $modelo.nodes = Ordenar-NodosDespliegueRbac @($modelo.nodes)
    return $modelo
}

function Crear-PlanDespliegueRbac {
    <# .SYNOPSIS Liga el catalogo portable a una sesion y al snapshot real del destino, sin ejecutar escrituras. #>
    param($Estado, $Sesion, $Solicitud)
    $claves = @('connectionId','plantilla','operadorGestionId','motivo','asignacion','reservas')
    Comprobar-ClavesAsistente $Solicitud $claves @('connectionId','plantilla','operadorGestionId','motivo')
    if (-not $Solicitud.Contains('asignacion')) { Lanzar-FalloAsistente 'INVALID_REQUEST' }
    if ($Solicitud.Contains('reservas') -and ($Solicitud.reservas -isnot [array] -or $Solicitud.reservas.Count -ne 0)) { Lanzar-FalloAsistente 'INVALID_REQUEST' 'planificacion' 'rechazar-reservas-manuales' }
    $plantilla = Normalizar-PlantillaRbac $Solicitud.plantilla
    $conexionId = Obtener-TextoAsistente $Solicitud.connectionId 60
    Comprobar-AsignacionPruebaRbac $Estado $conexionId $Solicitud.asignacion
    $ids = @((Obtener-NumeroAsistente $Solicitud.operadorGestionId))
    if ($null -ne $Solicitud.asignacion) {
        Comprobar-ClavesAsistente $Solicitud.asignacion @('perfilCodigo','usuarioGestionId','reactivar') @('perfilCodigo','usuarioGestionId','reactivar')
        $ids += Obtener-NumeroAsistente $Solicitud.asignacion.usuarioGestionId
    }
    $snapshot = Obtener-SnapshotRbac $Estado $conexionId $ids
    $modelo = Crear-ModeloDespliegueRbac $Solicitud $plantilla $snapshot
    $copia = Convertir-AObjetoSimple $Solicitud; $copia.plantilla = $plantilla
    $plan = @{ id = [Guid]::NewGuid().ToString('N'); sessionId = $Sesion.id; connectionId = $conexionId; request = $copia; snapshot = $snapshot; model = $modelo; revision = 1; fingerprint = (Obtener-HuellaAsistente @{ request = $copia; snapshot = $snapshot }); expires = [DateTime]::UtcNow.AddMinutes(15); packageId = $null }
    $Estado.plans[$plan.id] = $plan
    return Obtener-PlanPublico $plan
}
