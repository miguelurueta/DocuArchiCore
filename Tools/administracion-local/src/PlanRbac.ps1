Set-StrictMode -Version 2.0
. (Join-Path $PSScriptRoot 'ConfiguracionRbac.ps1')
. (Join-Path $PSScriptRoot 'DesplieguesRbac.ps1')

function Crear-ModeloPlanRbac {
    <# .SYNOPSIS Normaliza los cuatro recorridos y compara sus relaciones con el snapshot real. #>
    param($Solicitud, $Snapshot)
    Comprobar-ClavesAsistente $Solicitud @('connectionId','recorrido','actor','menu','permiso','perfil','reservas') @('connectionId','recorrido','actor')
    if ($Solicitud.recorrido -cnotin @('nuevo-menu','ocr-completo','asignar-perfil','verificar')) { Lanzar-FalloAsistente 'INVALID_REQUEST' }
    $recorrido = [string]$Solicitud.recorrido
    if ($recorrido -eq 'nuevo-menu') { Comprobar-ClavesAsistente $Solicitud @('connectionId','recorrido','actor','menu','permiso','perfil') @('connectionId','recorrido','actor','menu','permiso','perfil') }
    if ($recorrido -in @('asignar-perfil','verificar')) { Comprobar-ClavesAsistente $Solicitud @('connectionId','recorrido','actor','perfil') @('connectionId','recorrido','actor','perfil') }
    if ($recorrido -ne 'nuevo-menu' -and ($Solicitud.Contains('menu') -or $Solicitud.Contains('permiso'))) { Lanzar-FalloAsistente 'INVALID_REQUEST' }
    if ($recorrido -ne 'ocr-completo' -and $Solicitud.Contains('reservas')) { Lanzar-FalloAsistente 'INVALID_REQUEST' }
    Comprobar-ClavesAsistente $Solicitud.actor @('usuarioGestionId','operadorGestionId','motivo','reactivar') @('usuarioGestionId')
    $usuarioId = Obtener-NumeroAsistente $Solicitud.actor.usuarioGestionId
    $operadorId = $null; $motivo = $null; $reactivar = $false
    if ($recorrido -ne 'verificar') {
        Comprobar-ClavesAsistente $Solicitud.actor @('usuarioGestionId','operadorGestionId','motivo','reactivar') @('usuarioGestionId','operadorGestionId','motivo')
        $operadorId = Obtener-NumeroAsistente $Solicitud.actor.operadorGestionId
        $motivo = Obtener-TextoAsistente $Solicitud.actor.motivo 250
        Comprobar-TextoDestino $Snapshot 'adm_usuario_perfil' 'motivo' $motivo
        if ($Solicitud.actor.Contains('reactivar')) { if ($Solicitud.actor.reactivar -isnot [bool]) { Lanzar-FalloAsistente 'INVALID_REQUEST' }; $reactivar = $Solicitud.actor.reactivar }
    } elseif ($Solicitud.actor.Contains('operadorGestionId') -or $Solicitud.actor.Contains('motivo') -or $Solicitud.actor.Contains('reactivar')) { Lanzar-FalloAsistente 'INVALID_REQUEST' }
    $usuario = @($Snapshot.tables.remit_dest_interno | Where-Object { $_.id_Remit_Dest_Int -eq $usuarioId })
    $operador = @($Snapshot.tables.remit_dest_interno | Where-Object { $_.id_Remit_Dest_Int -eq $operadorId })
    if ($usuario.Count -ne 1 -or ($recorrido -ne 'verificar' -and $operador.Count -ne 1)) { Lanzar-FalloAsistente 'CONFLICT' 'identidad' 'validar-actores' }
    $modelo = @{ recorrido = $recorrido; actor = @{ usuarioGestionId = $usuarioId; operadorGestionId = $operadorId; motivo = $motivo; reactivar = $reactivar }; user = $usuario[0]; nodes = (New-Object Collections.ArrayList); permissions = (New-Object Collections.ArrayList); menuPairs = (New-Object Collections.ArrayList); profilePairs = (New-Object Collections.ArrayList); orderChanges = (New-Object Collections.ArrayList); warnings = (New-Object Collections.ArrayList); profile = $null; assignment = $null; applicable = $true; sharedImpact = @{ total = 0; sample = @(); addedPermissions = @() } }
    if (-not $Snapshot.metadata.readOnly) { [void]$modelo.warnings.Add('Se utiliza root local por autorizacion expresa. La cuenta tiene permisos de escritura; el asistente ejecuta exclusivamente consultas SELECT y genera archivos para el DBA.') }
    $tablaMenu = @($Snapshot.tables.ra_menu_principal)
    if ($recorrido -in @('nuevo-menu','ocr-completo')) {
        $raiz = Buscar-RegistroCodigo $tablaMenu 'ValueNode' 'ADM-PR-00'
        $permisoRaiz = Buscar-RegistroCodigo @($Snapshot.tables.adm_permiso) 'codigo' 'ADM_MENU_VER'
        if ($null -eq $raiz -or $null -eq $permisoRaiz -or $permisoRaiz.activo -ne 1) { Lanzar-FalloAsistente 'CONFLICT' 'planificacion' 'comprobar-menu-base' }
        $vinculosRaiz = @($Snapshot.tables.adm_menu_permiso | Where-Object { $_.id_menu_principal -eq $raiz.IdMenuPrincipal })
        if ($vinculosRaiz.Count -ne 1 -or $vinculosRaiz[0].id_permiso -ne $permisoRaiz.id_permiso -or $vinculosRaiz[0].activo -ne 1) { Lanzar-FalloAsistente 'CONFLICT' 'planificacion' 'comprobar-permiso-raiz' }
    }
    $codigosRequeridos = @()
    if ($recorrido -eq 'nuevo-menu') {
        $nodo = Crear-NodoMenuPropuesto $Solicitud.menu $Snapshot
        [void]$modelo.nodes.Add($nodo)
        Comprobar-ClavesAsistente $Solicitud.permiso @('origen','codigo') @('origen','codigo')
        if ($Solicitud.permiso.origen -cnotin @('nuevo','existente')) { Lanzar-FalloAsistente 'INVALID_REQUEST' }
        $codigoPermiso = Comprobar-CodigoRbac $Solicitud.permiso.codigo 'permiso'
        Agregar-PermisoPlan $modelo $Snapshot $codigoPermiso $Solicitud.permiso.origen ('Ver ' + $nodo.fields.NombreModulo)
        [void]$modelo.menuPairs.Add(@{ nodeCode = $nodo.fields.ValueNode; permissionCode = $codigoPermiso; existing = $null; action = 'insertar' })
        $codigosRequeridos = @('ADM_MENU_VER',$codigoPermiso) | Select-Object -Unique
        if ($codigoPermiso -ne 'ADM_MENU_VER') { Agregar-PermisoPlan $modelo $Snapshot 'ADM_MENU_VER' 'existente' 'Ver Administrador' }
    } elseif ($recorrido -eq 'ocr-completo') {
        if ($Solicitud.Contains('perfil')) { Lanzar-FalloAsistente 'INVALID_REQUEST' }
        if ($Solicitud.Contains('reservas') -and ($Solicitud.reservas -isnot [array] -or $Solicitud.reservas.Count -ne 0)) { Lanzar-FalloAsistente 'INVALID_REQUEST' 'planificacion' 'rechazar-reservas-manuales' }
        foreach ($definicion in @(@('Procesamiento documental','ADM-PDOC-01','contenedor','ADM-PR-00','','fa-solid fa-gears'),@('OCR de almacenamiento','ADM-PDOC-OCR-01','pantalla','ADM-PDOC-01','/dashboard/administrador/procesamiento-documental/ocr-almacenamiento','fa-solid fa-file-lines'))) {
            $solicitudNodo = @{ nombre = $definicion[0]; valueNode = $definicion[1]; tipo = $definicion[2]; padreValueNode = $definicion[3]; ruta = $definicion[4]; icono = $definicion[5]; orden = 10 }
            $nodoOcr = Crear-NodoMenuPropuesto $solicitudNodo $Snapshot
            $nodoOcr.fields.ToltipNode = 'Administracion del procesamiento documental'
            if ($definicion[1] -eq 'ADM-PDOC-OCR-01') { $nodoOcr.fields.ValueCard = 'ADM-PDOC-OCR-01_card_boton'; $nodoOcr.fields.ToltipNode = 'Politicas, documentos y operaciones OCR de almacenamiento' }
            [void]$modelo.nodes.Add($nodoOcr)
            [void]$modelo.menuPairs.Add(@{ nodeCode = $definicion[1]; permissionCode = 'ADM_OCR_ALMACENAMIENTO_CONSULTA'; existing = $null; action = 'insertar' })
        }
        foreach ($codigo in $script:PermisosMenuBase) {
            $origen = 'existente'; if ($codigo -eq 'ADM_OCR_ALMACENAMIENTO_CONSULTA') { $origen = 'nuevo' }
            Agregar-PermisoPlan $modelo $Snapshot $codigo $origen ('Ver menu ' + $codigo) -Preset
        }
        $codigosRequeridos = $script:PermisosMenuBase

    }
    foreach ($nodo in $modelo.nodes) {
        $padrePropuesto = @($modelo.nodes | Where-Object { $_.fields.ValueNode -ceq $nodo.parentCode })
        if ($padrePropuesto.Count) {
            if ($padrePropuesto[0].fields.UrlNode -ne '' -or $padrePropuesto[0].fields.ValueNode -ceq $nodo.fields.ValueNode) { Lanzar-FalloAsistente 'CONFLICT' }
        } else { [void](Comprobar-PadreAdministrativo $tablaMenu $nodo.parentCode) }
        $existente = Buscar-RegistroCodigo $tablaMenu 'ValueNode' $nodo.fields.ValueNode
        $padreReal = Buscar-RegistroCodigo $tablaMenu 'ValueNode' $nodo.parentCode
        if ($null -ne $padreReal) { $nodo.fields.IdPadre = $padreReal.IdMenuPrincipal }
        elseif ($padrePropuesto.Count) { $nodo.fields.IdPadre = $padrePropuesto[0].fields.IdMenuPrincipal }
        if ($null -ne $existente) {
            foreach ($campo in $nodo.fields.Keys) {
                if ($campo -eq 'IdMenuPrincipal') { continue }
                if ([string]$existente[$campo] -cne [string]$nodo.fields[$campo]) { Lanzar-FalloAsistente 'CONFLICT' 'planificacion' 'comparar-nodo-existente' }
            }
            if ($null -ne $nodo.fields.IdMenuPrincipal -and $nodo.fields.IdMenuPrincipal -ne $existente.IdMenuPrincipal) { Lanzar-FalloAsistente 'CONFLICT' }
            $nodo.fields.IdMenuPrincipal = $existente.IdMenuPrincipal; $nodo.existing = $existente; $nodo.action = 'conservar'
        } else {
            if ($nodo.fields.UrlNode -ne '' -and @($tablaMenu | Where-Object { $_.UrlNode -eq $nodo.fields.UrlNode }).Count) { Lanzar-FalloAsistente 'CONFLICT' 'planificacion' 'comparar-ruta' }
        }
    }
    $perfilSolicitud = $null
    if ($recorrido -eq 'ocr-completo') {
        $perfilSolicitud = @{ origen = 'preset'; codigo = 'ADMIN_MENU_CONSULTA'; nombre = 'Consulta del menu administrativo' }
    } else {
        Comprobar-ClavesAsistente $Solicitud.perfil @('origen','codigo','nombre') @('origen','codigo')
        if ($Solicitud.perfil.origen -eq 'existente' -and $Solicitud.perfil.Contains('nombre')) { Lanzar-FalloAsistente 'INVALID_REQUEST' }
        if ($Solicitud.perfil.origen -eq 'nuevo') { Comprobar-ClavesAsistente $Solicitud.perfil @('origen','codigo','nombre') @('origen','codigo','nombre') }
        if ($Solicitud.perfil.origen -cnotin @('nuevo','existente') -or ($recorrido -in @('asignar-perfil','verificar') -and $Solicitud.perfil.origen -ne 'existente')) { Lanzar-FalloAsistente 'INVALID_REQUEST' }
        $perfilSolicitud = $Solicitud.perfil
    }
    $codigoPerfil = Comprobar-CodigoRbac $perfilSolicitud.codigo 'perfil'
    $perfilExistente = Buscar-RegistroCodigo @($Snapshot.tables.adm_perfil) 'codigo' $codigoPerfil
    if (($null -eq $perfilExistente -and $perfilSolicitud.origen -eq 'existente') -or ($null -ne $perfilExistente -and ($perfilExistente.activo -ne 1 -or $perfilSolicitud.origen -eq 'nuevo'))) { Lanzar-FalloAsistente 'CONFLICT' 'planificacion' 'resolver-perfil' }
    $nombrePerfil = ''
    if ($null -ne $perfilExistente) { $nombrePerfil = $perfilExistente.nombre }
    else { $nombrePerfil = Obtener-TextoAsistente $perfilSolicitud.nombre 120 }
    $camposPerfil = [ordered]@{ codigo = $codigoPerfil; nombre = $nombrePerfil; descripcion = 'Perfil administrativo de navegacion. Las APIs autorizan por separado.'; activo = 1 }
    if ($null -ne $perfilExistente) { $camposPerfil.descripcion = $perfilExistente.descripcion }
    foreach ($campo in @('codigo','nombre','descripcion')) { if ($null -ne $camposPerfil[$campo]) { Comprobar-TextoDestino $Snapshot 'adm_perfil' $campo $camposPerfil[$campo] } }
    $accionPerfil = 'insertar'; if ($null -ne $perfilExistente) { $accionPerfil = 'conservar' }
    $modelo.profile = @{ fields = $camposPerfil; existing = $perfilExistente; action = $accionPerfil }
    $idPerfil = $null; if ($null -ne $perfilExistente) { $idPerfil = $perfilExistente.id_perfil }
    $agregados = @()
    foreach ($codigo in $codigosRequeridos) {
        $permiso = @($modelo.permissions | Where-Object { $_.fields.codigo -ceq $codigo })[0]
        $idPermiso = $null; if ($null -ne $permiso.existing) { $idPermiso = $permiso.existing.id_permiso }
        $actual = @($Snapshot.tables.adm_perfil_permiso | Where-Object { $_.id_perfil -eq $idPerfil -and $_.id_permiso -eq $idPermiso })
        if ($actual.Count -gt 1 -or ($actual.Count -eq 1 -and $actual[0].activo -ne 1)) { Lanzar-FalloAsistente 'CONFLICT' 'planificacion' 'resolver-perfil-permiso' }
        $existente = $null; $accion = 'insertar'
        if ($actual.Count) { $existente = $actual[0]; $accion = 'conservar' } else { $agregados += $codigo }
        [void]$modelo.profilePairs.Add(@{ profileCode = $codigoPerfil; permissionCode = $codigo; existing = $existente; action = $accion })
    }
    foreach ($par in $modelo.menuPairs) {
        $nodo = @($modelo.nodes | Where-Object { $_.fields.ValueNode -ceq $par.nodeCode })[0]
        $permiso = @($modelo.permissions | Where-Object { $_.fields.codigo -ceq $par.permissionCode })[0]
        if ($null -ne $nodo.existing) {
            $asociaciones = @($Snapshot.tables.adm_menu_permiso | Where-Object { $_.id_menu_principal -eq $nodo.existing.IdMenuPrincipal })
            foreach ($asociacion in $asociaciones) {
                if ($null -eq $permiso.existing -or $asociacion.id_permiso -ne $permiso.existing.id_permiso -or $asociacion.activo -ne 1) { Lanzar-FalloAsistente 'CONFLICT' 'planificacion' 'comparar-menu-permiso' }
                $par.existing = $asociacion; $par.action = 'conservar'
            }
        }
    }
    $asignaciones = @($Snapshot.tables.adm_usuario_perfil | Where-Object { $_.id_perfil -eq $idPerfil -and $_.id_Remit_Dest_Int -eq $usuarioId })
    if ($asignaciones.Count -gt 1) { Lanzar-FalloAsistente 'CONFLICT' }
    $asignacion = $null; $accionAsignacion = 'insertar'
    if ($asignaciones.Count) { $asignacion = $asignaciones[0]; $accionAsignacion = 'conservar'; if ($asignacion.activo -ne 1) { $accionAsignacion = 'mantener-revocada'; if ($reactivar) { $accionAsignacion = 'reactivar' } } }
    if ($recorrido -eq 'verificar') { $accionAsignacion = 'verificar' }
    $modelo.assignment = @{ existing = $asignacion; action = $accionAsignacion; profileCode = $codigoPerfil; userId = $usuarioId }
    if ($null -ne $perfilExistente -and $agregados.Count) {
        $afectados = @($Snapshot.tables.adm_usuario_perfil | Where-Object { $_.id_perfil -eq $idPerfil -and $_.activo -eq 1 })
        $modelo.sharedImpact = @{ total = $afectados.Count; sample = @($afectados | Select-Object -First 200 | ForEach-Object { $_.id_Remit_Dest_Int }); addedPermissions = $agregados }
    }
    if ($modelo.nodes.Count) { $modelo.nodes = Ordenar-NodosDespliegueRbac @($modelo.nodes) }
    [void]$modelo.warnings.Add('La navegacion no implementa pantallas ni autorizacion API. Las APIs storage mantienen gd.manager.configuracion.')
    [void]$modelo.warnings.Add('El cambio requiere nuevo login en Gestor Documental; Workflow/Contenedor pueden excluir nodos ADM. No se invalidan JWT anteriores.')
    if ($modelo.assignment.action -eq 'mantener-revocada') { [void]$modelo.warnings.Add('La asignacion del usuario permanece revocada: este plan no le concede acceso.') }
    return $modelo
}

function Crear-PlanRbac {
    <# .SYNOPSIS Liga una propuesta validada a snapshot, sesion y vencimiento, sin escribir en la base. #>
    param($Estado, $Sesion, $Solicitud)
    Comprobar-ClavesAsistente $Solicitud @('connectionId','recorrido','actor','menu','permiso','perfil','reservas') @('connectionId','recorrido','actor')
    Comprobar-ClavesAsistente $Solicitud.actor @('usuarioGestionId','operadorGestionId','motivo','reactivar') @('usuarioGestionId')
    foreach ($campo in @('menu','permiso','perfil')) {
        if ($Solicitud.Contains($campo)) {
            $permitidas = switch ($campo) { 'menu' { @('nombre','valueNode','tipo','padreValueNode','ruta','icono','orden','idReservado','referenciaReserva') }; 'permiso' { @('origen','codigo') }; 'perfil' { @('origen','codigo','nombre') } }
            Comprobar-ClavesAsistente $Solicitud[$campo] @($permitidas)
        }
    }
    if ($Solicitud.Contains('reservas')) {
        if ($Solicitud.reservas -isnot [array] -or $Solicitud.reservas.Count -ne 0) { Lanzar-FalloAsistente 'INVALID_REQUEST' 'planificacion' 'rechazar-reservas-manuales' }
    }
    $ids = @((Obtener-NumeroAsistente $Solicitud.actor.usuarioGestionId))
    if ($Solicitud.actor.Contains('operadorGestionId')) { $ids += Obtener-NumeroAsistente $Solicitud.actor.operadorGestionId }
    $conexionId = Obtener-TextoAsistente $Solicitud.connectionId 60
    if ($Solicitud.recorrido -ne 'verificar') { Comprobar-AsignacionPruebaRbac $Estado $conexionId $Solicitud.actor }
    $snapshot = Obtener-SnapshotRbac $Estado $conexionId $ids
    $modelo = Crear-ModeloPlanRbac $Solicitud $snapshot
    $id = [Guid]::NewGuid().ToString('N')
    $copia = Convertir-AObjetoSimple (ConvertFrom-Json -InputObject (Convertir-AJsonAsistente $Solicitud))
    $plan = @{ id = $id; sessionId = $Sesion.id; connectionId = $conexionId; request = $copia; snapshot = $snapshot; model = $modelo; revision = 1; fingerprint = (Obtener-HuellaAsistente @{ request = $copia; snapshot = $snapshot }); expires = [DateTime]::UtcNow.AddMinutes(15); packageId = $null }
    $Estado.plans[$id] = $plan
    return Obtener-PlanPublico $plan
}

function Obtener-PlanPublico {
    <# .SYNOPSIS Proyecta perfiles opcionales, orden final e impacto sin revelar el snapshot completo. #>
    param($Plan)
    $modelo = $Plan.model; $diff = @()
    $perfiles = @(); if ($modelo.Contains('profiles')) { $perfiles = @($modelo.profiles) } elseif ($null -ne $modelo.profile) { $perfiles = @($modelo.profile) }
    $asignaciones = @(); if ($null -ne $modelo.assignment) { $asignaciones = @($modelo.assignment) }
    foreach ($par in @(@('adm_permiso',$modelo.permissions),@('adm_perfil',$perfiles),@('ra_menu_principal',$modelo.nodes),@('adm_menu_permiso',$modelo.menuPairs),@('adm_perfil_permiso',$modelo.profilePairs),@('adm_usuario_perfil',$asignaciones),@('ra_menu_principal',$modelo.orderChanges))) {
        foreach ($item in $par[1]) { $diff += @{ table = $par[0]; action = $item.action; details = $item } }
    }
    $menu = @($Plan.snapshot.tables.ra_menu_principal | Where-Object { $_.TIpoModulo -ceq 'ADM' })
    $arbol = @($menu | ForEach-Object { @{ id = $_.IdMenuPrincipal; parentId = $_.IdPadre; code = $_.ValueNode; name = $_.NombreModulo; route = $_.UrlNode; order = $_.Orden; proposed = $false } })
    foreach ($nodo in $modelo.nodes) { $arbol = @($arbol | Where-Object { $_.code -cne $nodo.fields.ValueNode }); $arbol += @{ id = $nodo.fields.IdMenuPrincipal; parentId = $nodo.fields.IdPadre; parentCode = $nodo.parentCode; code = $nodo.fields.ValueNode; name = $nodo.fields.NombreModulo; route = $nodo.fields.UrlNode; order = $nodo.fields.Orden; proposed = ($nodo.action -eq 'insertar') } }
    foreach ($orden in $modelo.orderChanges) { foreach ($nodo in $arbol) { if ($nodo.code -ceq $orden.existing.ValueNode) { $nodo.order = $orden.newOrder } } }
    $extras = $false; if ($modelo.sharedImpact.Contains('additionalPermissions')) { $extras = @($modelo.sharedImpact.additionalPermissions).Count -gt 0 }
    $requeridas = @{ revisionRevisada = $true; impactoCompartido = ($modelo.sharedImpact.total -gt 0 -or $extras); reactivacion = (($null -ne $modelo.assignment -and $modelo.assignment.action -eq 'reactivar') -or @($modelo.profilePairs|Where-Object{$_.action -eq 'reactivar'}).Count -gt 0) }
    $estado = 'revisable'; if (-not $modelo.applicable) { $estado = 'borrador' }
    $existentes = @($diff | Where-Object { $_.details.Contains('existing') -and $null -ne $_.details.existing } | ForEach-Object { @{ table = $_.table; row = $_.details.existing } })
    $propuestos = @($diff | Where-Object { $_.action -in @('insertar','reactivar','reordenar','revocar') })
    $perfil = $null; if ($null -ne $modelo.profile) { $perfil = $modelo.profile.fields }
    $publico = @{ planId = $Plan.id; revision = $Plan.revision; fingerprint = $Plan.fingerprint; expiresAtUtc = $Plan.expires.ToString('o'); connectionId = $Plan.connectionId; metadata = $Plan.snapshot.metadata; estado = $estado; aplicable = $modelo.applicable; recorrido = $modelo.recorrido; actor = $modelo.actor; usuario = $modelo.user; perfil = $perfil; diff = $diff; existentes = $existentes; propuestos = $propuestos; validaciones = @{ esquema = $true; cuentaLectura = $Plan.snapshot.metadata.readOnly; consultasSoloLectura = $true; aislamiento = 'dedicated-database' }; advertencias = @($modelo.warnings); impactoPerfil = $modelo.sharedImpact; arbol = $arbol; confirmacionesRequeridas = $requeridas }
    if ($modelo.Contains('plantillaHash')) {
        $publico.plantillaHash = $modelo.plantillaHash; $publico.modulo = $modelo.modulo
        $publico.perfiles = @($perfiles | ForEach-Object { $_.fields })
        $publico.alcance = 'configuracion'; $publico.asignacion = 'no-solicitada'
        if ($null -ne $modelo.assignment) { $publico.alcance = 'configuracion-y-asignacion'; $publico.asignacion = $modelo.assignment.action }
    }
    if($modelo.recorrido -eq 'perfiles'){$publico.arbol=@();$publico.alcance='perfiles';$publico.auditoriaRequerida=$modelo.events.Count -gt 0}
    return $publico
}

function Obtener-PlanSesion {
    <# .SYNOPSIS Rechaza planes ajenos, vencidos o de revision diferente sin revelar su contenido. #>
    param($Estado, $Sesion, [string]$PlanId, $Revision, [switch]$PermitirVencido)
    if ($PlanId -cnotmatch '^[a-f0-9]{32}$' -or -not $Estado.plans.ContainsKey($PlanId)) { Lanzar-FalloAsistente 'NOT_FOUND' }
    $plan = $Estado.plans[$PlanId]
    if ($plan.sessionId -cne $Sesion.id) { Lanzar-FalloAsistente 'ACCESS_DENIED' }
    if ((Obtener-NumeroAsistente $Revision) -ne $plan.revision -or (-not $PermitirVencido -and [DateTime]::UtcNow -gt $plan.expires)) { Lanzar-FalloAsistente 'CONFLICT' 'planificacion' 'revisar-vigencia' }
    return $plan
}

function Releer-SnapshotPlan {
    <# .SYNOPSIS Consulta los mismos actores y catalogos para detectar cambios antes de exportar o verificar. #>
    param($Estado, $Plan)
    if($Plan.model.recorrido -eq 'perfiles'){return Obtener-SnapshotPerfilesRbac $Estado $Plan.connectionId $Plan.model.actor.operadorGestionId @($Plan.model.events|ForEach-Object{$_.clave_idempotencia})}
    $ids = @(); if ($null -ne $Plan.model.actor.usuarioGestionId) { $ids += $Plan.model.actor.usuarioGestionId }
    if ($null -ne $Plan.model.actor.operadorGestionId) { $ids += $Plan.model.actor.operadorGestionId }
    return Obtener-SnapshotRbac $Estado $Plan.connectionId $ids
}
