Set-StrictMode -Version 2.0

function Comprobar-ClavesJsonUnicas {
    <# .SYNOPSIS Rechaza claves JSON duplicadas o ambiguas antes de que el parser las sustituya. #>
    param([string]$Texto)
    $pila = New-Object Collections.ArrayList
    for ($i = 0; $i -lt $Texto.Length; $i++) {
        $c = $Texto[$i]
        if ($c -eq '"') {
            $inicio = $i; $i++
            while ($i -lt $Texto.Length) {
                if ($Texto[$i] -eq '\') { $i += 2; continue }
                if ($Texto[$i] -eq '"') { break }; $i++
            }
            if ($i -ge $Texto.Length) { Lanzar-FalloAsistente 'INVALID_REQUEST' 'plantilla' 'validar-json' }
            if ($pila.Count -gt 0) {
                $marco = $pila[$pila.Count - 1]
                if ($marco.objeto -and $marco.clave) {
                    try { $nombre = ConvertFrom-Json -InputObject $Texto.Substring($inicio, $i - $inicio + 1) -ErrorAction Stop }
                    catch { Lanzar-FalloAsistente 'INVALID_REQUEST' 'plantilla' 'validar-json' $_.Exception }
                    if (-not $marco.vistas.Add([string]$nombre)) { Lanzar-FalloAsistente 'INVALID_REQUEST' 'plantilla' 'detectar-clave-duplicada' }
                    $marco.clave = $false
                }
            }
        } elseif ($c -eq '{' -or $c -eq '[') {
            if ($pila.Count -ge 12) { Lanzar-FalloAsistente 'INVALID_REQUEST' 'plantilla' 'limitar-profundidad' }
            [void]$pila.Add(@{ objeto = ($c -eq '{'); clave = ($c -eq '{'); vistas = (New-Object 'Collections.Generic.HashSet[string]' ([StringComparer]::OrdinalIgnoreCase)) })
        } elseif ($c -eq '}' -or $c -eq ']') {
            if ($pila.Count -eq 0) { Lanzar-FalloAsistente 'INVALID_REQUEST' 'plantilla' 'validar-json' }
            $pila.RemoveAt($pila.Count - 1)
        } elseif ($c -eq ',' -and $pila.Count -gt 0) {
            $marco = $pila[$pila.Count - 1]; if ($marco.objeto) { $marco.clave = $true }
        }
    }
}

function Leer-JsonPlantillaRbac {
    <# .SYNOPSIS Lee JSON acotado con claves unicas, conservando arrays y errores controlados. #>
    param([string]$Texto)
    if ([Text.Encoding]::UTF8.GetByteCount($Texto) -gt 60000) { Lanzar-FalloAsistente 'BODY_TOO_LARGE' 'plantilla' 'limitar-archivo' }
    Comprobar-ClavesJsonUnicas $Texto
    try { return Convertir-AObjetoSimple (ConvertFrom-Json -InputObject $Texto -ErrorAction Stop) }
    catch { if ($null -ne (Obtener-FalloControlado $_.Exception)) { throw }; Lanzar-FalloAsistente 'INVALID_REQUEST' 'plantilla' 'leer-json' $_.Exception }
}

function Comprobar-ColeccionPlantilla {
    <# .SYNOPSIS Exige arrays JSON y limita sus elementos antes de recorrer referencias. #>
    param($Valor, [int]$Maximo, [int]$Minimo = 0)
    if ($Valor -isnot [array] -or $Valor.Count -lt $Minimo -or $Valor.Count -gt $Maximo) { Lanzar-FalloAsistente 'INVALID_REQUEST' 'plantilla' 'limitar-coleccion' }
}

function Ordenar-ColeccionPlantilla {
    <# .SYNOPSIS Ordena registros por clave ordinal para que el hash no dependa de cultura ni orden de entrada. #>
    param([object[]]$Registros, [string]$Campo)
    $indice = New-Object 'Collections.Generic.SortedDictionary[string,object]' ([StringComparer]::Ordinal)
    foreach ($registro in $Registros) {
        $clave = [string]$registro[$Campo]
        if ($indice.ContainsKey($clave)) { Lanzar-FalloAsistente 'INVALID_REQUEST' 'plantilla' 'detectar-registro-duplicado' }
        $indice.Add($clave, $registro)
    }
    return ,@($indice.Values)
}

function Normalizar-PlantillaRbac {
    <# .SYNOPSIS Valida el contrato declarativo independiente del destino y calcula su representacion estable. #>
    param($Plantilla)
    if ($Plantilla -is [string]) { $Plantilla = Leer-JsonPlantillaRbac $Plantilla }
    $raiz = @('version','modulo','menus','permisos','perfiles','enlacesMenu','ordenExistente')
    Comprobar-ClavesAsistente $Plantilla $raiz $raiz
    if ((Obtener-NumeroAsistente $Plantilla.version) -ne 1) { Lanzar-FalloAsistente 'INVALID_REQUEST' 'plantilla' 'validar-version' }
    Comprobar-ClavesAsistente $Plantilla.modulo @('codigo','version','nombre') @('codigo','version','nombre')
    $modulo = @{ codigo = (Comprobar-CodigoRbac $Plantilla.modulo.codigo 'perfil'); version = (Obtener-TextoAsistente $Plantilla.modulo.version 40); nombre = (Obtener-TextoAsistente $Plantilla.modulo.nombre 120) }
    if ($modulo.version -cnotmatch '^(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)$') { Lanzar-FalloAsistente 'INVALID_REQUEST' 'plantilla' 'validar-version-modulo' }
    Comprobar-ColeccionPlantilla $Plantilla.menus 100 1
    Comprobar-ColeccionPlantilla $Plantilla.permisos 100
    Comprobar-ColeccionPlantilla $Plantilla.perfiles 20
    Comprobar-ColeccionPlantilla $Plantilla.enlacesMenu 200
    Comprobar-ColeccionPlantilla $Plantilla.ordenExistente 100
    $menus = @(); $permisos = @(); $perfiles = @(); $enlaces = @(); $ordenes = @()
    $nodos = @{}; $codigosPermiso = @{}; $codigosPerfil = @{}; $rutas = @{}
    foreach ($item in $Plantilla.menus) {
        $claves = @('valueNode','padreValueNode','nombre','tipo','ruta','icono','orden','tooltip','valueCard')
        Comprobar-ClavesAsistente $item $claves $claves
        $codigo = Comprobar-CodigoRbac $item.valueNode 'nodo'
        if ($codigo -eq 'ADM-PR-00' -or $nodos.ContainsKey($codigo)) { Lanzar-FalloAsistente 'INVALID_REQUEST' 'plantilla' 'validar-nodo' }
        $ruta = Obtener-TextoAsistente $item.ruta 300 -Vacio
        if ($item.tipo -cnotin @('pantalla','contenedor') -or $item.icono -cnotin $script:IconosAsistente) { Lanzar-FalloAsistente 'INVALID_REQUEST' }
        if (($item.tipo -eq 'contenedor' -and $ruta -ne '') -or ($item.tipo -eq 'pantalla' -and $ruta -cnotmatch '^/dashboard/administrador/[a-z0-9]+(?:[/_-][a-z0-9]+)*$')) { Lanzar-FalloAsistente 'INVALID_REQUEST' 'plantilla' 'validar-ruta' }
        if ($ruta -ne '' -and $rutas.ContainsKey($ruta)) { Lanzar-FalloAsistente 'INVALID_REQUEST' 'plantilla' 'detectar-ruta-duplicada' }
        if ($ruta -ne '') { $rutas[$ruta] = $true }
        $nodo = @{ valueNode = $codigo; padreValueNode = (Comprobar-CodigoRbac $item.padreValueNode 'nodo'); nombre = (Obtener-TextoAsistente $item.nombre 70); tipo = [string]$item.tipo; ruta = $ruta; icono = [string]$item.icono; orden = (Obtener-NumeroAsistente $item.orden 0 9999); tooltip = (Obtener-TextoAsistente $item.tooltip 250); valueCard = (Obtener-TextoAsistente $item.valueCard 100 -Vacio) }
        if ($nodo.valueCard -ne '' -and $nodo.valueCard -cne ($codigo + '_card_boton')) { Lanzar-FalloAsistente 'INVALID_REQUEST' 'plantilla' 'validar-tarjeta' }
        $nodos[$codigo] = $nodo; $menus += $nodo
    }
    foreach ($nodo in $menus) {
        $vistos = @{}; $actual = $nodo
        while ($null -ne $actual) {
            if ($vistos.ContainsKey($actual.valueNode)) { Lanzar-FalloAsistente 'INVALID_REQUEST' 'plantilla' 'detectar-ciclo' }
            $vistos[$actual.valueNode] = $true; $padre = $actual.padreValueNode
            $actual = $null
            if ($nodos.ContainsKey($padre)) {
                $actual = $nodos[$padre]
                if ($actual.tipo -ne 'contenedor') { Lanzar-FalloAsistente 'INVALID_REQUEST' 'plantilla' 'validar-padre' }
            }
        }
    }
    foreach ($item in $Plantilla.permisos) {
        Comprobar-ClavesAsistente $item @('modo','codigo','nombre','descripcion','modulo') @('modo','codigo')
        $codigo = Comprobar-CodigoRbac $item.codigo 'permiso'
        if ($item.modo -cnotin @('definir','requerir') -or $codigosPermiso.ContainsKey($codigo) -or $codigo.StartsWith('ADM_RBAC_')) { Lanzar-FalloAsistente 'INVALID_REQUEST' 'plantilla' 'validar-permiso' }
        $nuevo = @{ modo = [string]$item.modo; codigo = $codigo }
        if ($item.modo -eq 'definir') {
            Comprobar-ClavesAsistente $item @('modo','codigo','nombre','descripcion','modulo') @('modo','codigo','nombre','descripcion','modulo')
            $nuevo.nombre = Obtener-TextoAsistente $item.nombre 160; $nuevo.descripcion = Obtener-TextoAsistente $item.descripcion 250; $nuevo.modulo = Obtener-TextoAsistente $item.modulo 80
        } else { Comprobar-ClavesAsistente $item @('modo','codigo') @('modo','codigo') }
        $codigosPermiso[$codigo] = $true; $permisos += $nuevo
    }
    foreach ($item in $Plantilla.perfiles) {
        Comprobar-ClavesAsistente $item @('modo','codigo','nombre','descripcion','permisos') @('modo','codigo','permisos')
        $codigo = Comprobar-CodigoRbac $item.codigo 'perfil'
        if ($item.modo -cnotin @('definir','requerir') -or $codigosPerfil.ContainsKey($codigo) -or $codigo -eq 'ADMIN_SEGURIDAD_RBAC') { Lanzar-FalloAsistente 'INVALID_REQUEST' 'plantilla' 'validar-perfil' }
        Comprobar-ColeccionPlantilla $item.permisos 100
        $seleccionados = @{}
        foreach ($valor in $item.permisos) {
            $permiso = Comprobar-CodigoRbac $valor 'permiso'
            if (-not $codigosPermiso.ContainsKey($permiso) -or $seleccionados.ContainsKey($permiso)) { Lanzar-FalloAsistente 'INVALID_REQUEST' 'plantilla' 'validar-referencia-permiso' }
            $seleccionados[$permiso] = $true
        }
        [string[]]$lista = @($seleccionados.Keys); [Array]::Sort($lista, [StringComparer]::Ordinal)
        $nuevo = @{ modo = [string]$item.modo; codigo = $codigo; permisos = @($lista) }
        if ($item.modo -eq 'definir') {
            Comprobar-ClavesAsistente $item @('modo','codigo','nombre','descripcion','permisos') @('modo','codigo','nombre','descripcion','permisos')
            $nuevo.nombre = Obtener-TextoAsistente $item.nombre 120; $nuevo.descripcion = Obtener-TextoAsistente $item.descripcion 250
        } else { Comprobar-ClavesAsistente $item @('modo','codigo','permisos') @('modo','codigo','permisos') }
        $codigosPerfil[$codigo] = $true; $perfiles += $nuevo
    }
    $pares = @{}
    foreach ($item in $Plantilla.enlacesMenu) {
        Comprobar-ClavesAsistente $item @('valueNode','permisoCodigo') @('valueNode','permisoCodigo')
        $nodo = Comprobar-CodigoRbac $item.valueNode 'nodo'; $permiso = Comprobar-CodigoRbac $item.permisoCodigo 'permiso'; $clave = $nodo + ':' + $permiso
        if (-not $nodos.ContainsKey($nodo) -or -not $codigosPermiso.ContainsKey($permiso) -or $pares.ContainsKey($clave)) { Lanzar-FalloAsistente 'INVALID_REQUEST' 'plantilla' 'validar-enlace' }
        $pares[$clave] = $true; $enlaces += @{ valueNode = $nodo; permisoCodigo = $permiso; clave = $clave }
    }
    foreach ($nodo in $menus) { if (@($enlaces | Where-Object { $_.valueNode -ceq $nodo.valueNode }).Count -eq 0) { Lanzar-FalloAsistente 'INVALID_REQUEST' 'plantilla' 'exigir-permiso-menu' } }
    $vistosOrden = @{}
    foreach ($item in $Plantilla.ordenExistente) {
        Comprobar-ClavesAsistente $item @('valueNode','orden') @('valueNode','orden')
        $codigo = Comprobar-CodigoRbac $item.valueNode 'nodo'
        if ($nodos.ContainsKey($codigo) -or $vistosOrden.ContainsKey($codigo) -or $codigo -eq 'ADM-PR-00') { Lanzar-FalloAsistente 'INVALID_REQUEST' 'plantilla' 'validar-orden' }
        $vistosOrden[$codigo] = $true; $ordenes += @{ valueNode = $codigo; orden = (Obtener-NumeroAsistente $item.orden 0 9999) }
    }
    $enlaces = @(Ordenar-ColeccionPlantilla $enlaces 'clave' | ForEach-Object { $_ })
    foreach ($enlace in $enlaces) { $enlace.Remove('clave') }
    $resultado = @{ version = 1; modulo = $modulo; menus = (Ordenar-ColeccionPlantilla $menus 'valueNode'); permisos = (Ordenar-ColeccionPlantilla $permisos 'codigo'); perfiles = (Ordenar-ColeccionPlantilla $perfiles 'codigo'); enlacesMenu = $enlaces; ordenExistente = (Ordenar-ColeccionPlantilla $ordenes 'valueNode') }
    if ([Text.Encoding]::UTF8.GetByteCount((Convertir-AJsonAsistente $resultado)) -gt 50000) { Lanzar-FalloAsistente 'BODY_TOO_LARGE' 'plantilla' 'limitar-definicion' }
    return $resultado
}

function Validar-PlantillaRbac {
    <# .SYNOPSIS Expone definicion y hash sin abrir conexiones ni registrar contenido privado. #>
    param($Solicitud)
    Comprobar-ClavesAsistente $Solicitud @('plantilla') @('plantilla')
    $normal = Normalizar-PlantillaRbac $Solicitud.plantilla
    return @{ plantillaNormalizada = $normal; plantillaHash = (Obtener-HuellaAsistente $normal); advertencias = @('El hash identifica contenido; no es una firma ni concede permisos. Los titulos y descripciones viajan en el archivo.') }
}
