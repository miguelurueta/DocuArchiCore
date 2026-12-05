Set-StrictMode -Version 2.0

$script:IconosAsistente = @('fa-solid fa-file-lines','fa-solid fa-clock-rotate-left','fa-solid fa-gears','fa-solid fa-users','fa-solid fa-shield-halved')
$script:PermisosMenuBase = @('ADM_MENU_VER','ADM_OCR_ALMACENAMIENTO_CONSULTA')

function Buscar-RegistroCodigo {
    <# .SYNOPSIS Resuelve un codigo inequívoco y detecta diferencias de mayusculas o duplicados. #>
    param([object[]]$Filas, [string]$Campo, [string]$Codigo)
    $iguales = @($Filas | Where-Object { [string]$_['' + $Campo] -ieq $Codigo })
    if ($iguales.Count -gt 1 -or ($iguales.Count -eq 1 -and [string]$iguales[0][$Campo] -cne $Codigo)) { Lanzar-FalloAsistente 'CONFLICT' 'planificacion' 'resolver-codigo' }
    if ($iguales.Count -eq 0) { return $null }
    return $iguales[0]
}

function Comprobar-CodigoRbac {
    <# .SYNOPSIS Valida identificadores de perfil, permiso o nodo sin permitir SQL arbitrario. #>
    param($Valor, [ValidateSet('perfil','permiso','nodo')][string]$Tipo)
    $maximo = 80; $patron = '^[A-Z][A-Z0-9_]{1,79}$'
    if ($Tipo -eq 'permiso') { $maximo = 120; $patron = '^ADM_[A-Z0-9]+(?:_[A-Z0-9]+)+$' }
    if ($Tipo -eq 'nodo') { $maximo = 70; $patron = '^ADM-[A-Z0-9]+(?:-[A-Z0-9]+)*$' }
    $texto = Obtener-TextoAsistente $Valor $maximo
    if ($texto -cnotmatch $patron) { Lanzar-FalloAsistente 'INVALID_REQUEST' 'planificacion' 'validar-codigo' }
    return $texto
}

function Comprobar-TextoDestino {
    <# .SYNOPSIS Comprueba longitud y representabilidad del valor en la columna real antes de generar SQL. #>
    param($Snapshot, [string]$Tabla, [string]$Columna, [string]$Texto)
    $metadatos = @($Snapshot.schema.columnas | Where-Object { $_.TABLE_NAME -eq $Tabla -and $_.COLUMN_NAME -eq $Columna })
    if ($metadatos.Count -ne 1) { Lanzar-FalloAsistente 'SCHEMA_INVALID' }
    $col = $metadatos[0]
    if ($null -ne $col.CHARACTER_MAXIMUM_LENGTH -and $Texto.Length -gt [long]$col.CHARACTER_MAXIMUM_LENGTH) { Lanzar-FalloAsistente 'INVALID_REQUEST' }
    try {
        switch ([string]$col.CHARACTER_SET_NAME) {
            'latin1' { $codificador = [Text.Encoding]::GetEncoding(1252, (New-Object Text.EncoderExceptionFallback), (New-Object Text.DecoderExceptionFallback)); [void]$codificador.GetBytes($Texto) }
            'ascii' { $codificador = [Text.Encoding]::GetEncoding(20127, (New-Object Text.EncoderExceptionFallback), (New-Object Text.DecoderExceptionFallback)); [void]$codificador.GetBytes($Texto) }
            { $_ -in @('utf8','utf8mb3') } { if (@($Texto.ToCharArray() | Where-Object { [char]::IsSurrogate($_) }).Count) { Lanzar-FalloAsistente 'CHARSET_INVALID' }; [void](New-Object Text.UTF8Encoding($false, $true)).GetBytes($Texto) }
            'utf8mb4' { [void](New-Object Text.UTF8Encoding($false, $true)).GetBytes($Texto) }
            default { Lanzar-FalloAsistente 'CHARSET_INVALID' }
        }
    } catch { if ($null -ne (Obtener-FalloControlado $_.Exception)) { throw }; Lanzar-FalloAsistente 'CHARSET_INVALID' 'planificacion' 'validar-codificacion' $_.Exception }
}

function Crear-NodoMenuPropuesto {
    <# .SYNOPSIS Construye los veinte campos del nodo usando solo valores validados y constantes de servidor. #>
    param($Solicitud, $Snapshot)
    Comprobar-ClavesAsistente $Solicitud @('nombre','valueNode','tipo','padreValueNode','ruta','icono','orden') @('nombre','valueNode','tipo','padreValueNode','ruta','icono','orden')
    $nombre = Obtener-TextoAsistente $Solicitud.nombre 70
    $codigo = Comprobar-CodigoRbac $Solicitud.valueNode 'nodo'
    $padre = Comprobar-CodigoRbac $Solicitud.padreValueNode 'nodo'
    if ($Solicitud.tipo -cnotin @('pantalla','contenedor') -or $Solicitud.icono -cnotin $script:IconosAsistente) { Lanzar-FalloAsistente 'INVALID_REQUEST' }
    $ruta = Obtener-TextoAsistente $Solicitud.ruta 300 -Vacio
    if (($Solicitud.tipo -eq 'contenedor' -and $ruta -ne '') -or ($Solicitud.tipo -eq 'pantalla' -and $ruta -cnotmatch '^/dashboard/administrador/[a-z0-9]+(?:[/_-][a-z0-9]+)*$')) { Lanzar-FalloAsistente 'INVALID_REQUEST' 'planificacion' 'validar-ruta' }
    $directo = 0; if ($Solicitud.tipo -eq 'pantalla') { $directo = 1 }
    $campos = [ordered]@{ IdMenuPrincipal = $null; NombreModulo = $nombre; ValueNode = $codigo; ToltipNode = $nombre; UrlNode = $ruta; PageName = ''; VisibleNode = 1; NodoPlantillaRadicado = ''; TipoPlantilla = ''; IdPlantilla = 0; UrlExterna = ''; UrlContent = ''; ValueContent = ''; ValueCard = ''; ValueCardConten = ''; TIpoModulo = 'ADM'; AcesoDirecto = $directo; IdPadre = $null; Orden = (Obtener-NumeroAsistente $Solicitud.orden 0 9999); Icono = [string]$Solicitud.icono }
    foreach ($campo in @('NombreModulo','ValueNode','ToltipNode','UrlNode','Icono')) { Comprobar-TextoDestino $Snapshot 'ra_menu_principal' $campo $campos[$campo] }
    return @{ fields = $campos; parentCode = $padre; existing = $null; action = 'insertar' }
}

function Comprobar-PadreAdministrativo {
    <# .SYNOPSIS Exige un contenedor ADM bajo Administrador y detecta ciclos sin deducir permisos del cliente. #>
    param([object[]]$Menu, [string]$Codigo)
    $visitados = @{}
    $nodo = Buscar-RegistroCodigo $Menu 'ValueNode' $Codigo
    if ($null -eq $nodo -or $nodo.TIpoModulo -cne 'ADM' -or $nodo.VisibleNode -ne 1 -or $nodo.UrlNode -ne '') { Lanzar-FalloAsistente 'CONFLICT' 'planificacion' 'validar-padre' }
    $padre = $nodo
    while ($null -ne $nodo) {
        if ($visitados.ContainsKey([string]$nodo.IdMenuPrincipal)) { Lanzar-FalloAsistente 'CONFLICT' 'planificacion' 'detectar-ciclo' }
        $visitados[[string]$nodo.IdMenuPrincipal] = $true
        if ($nodo.ValueNode -ceq 'ADM-PR-00' -and $nodo.IdPadre -eq 0) { return $padre }
        $anteriores = @($Menu | Where-Object { $_.IdMenuPrincipal -eq $nodo.IdPadre })
        if ($anteriores.Count -ne 1 -or $anteriores[0].TIpoModulo -cne 'ADM' -or $anteriores[0].VisibleNode -ne 1) { break }
        $nodo = $anteriores[0]
    }
    Lanzar-FalloAsistente 'CONFLICT' 'planificacion' 'resolver-raiz-administrativa'
}

function Agregar-PermisoPlan {
    <# .SYNOPSIS Reutiliza un permiso activo o propone un codigo nuevo de menu sin inventar autorizacion API. #>
    param($Modelo, $Snapshot, [string]$Codigo, [string]$Origen, [string]$Nombre, [switch]$Preset)
    $existente = Buscar-RegistroCodigo @($Snapshot.tables.adm_permiso) 'codigo' $Codigo
    if ($null -ne $existente -and ($existente.activo -ne 1 -or ($Origen -eq 'nuevo' -and -not $Preset))) { Lanzar-FalloAsistente 'CONFLICT' 'planificacion' 'resolver-permiso' }
    if ($null -eq $existente -and $Origen -eq 'existente') { Lanzar-FalloAsistente 'CONFLICT' 'planificacion' 'resolver-permiso' }
    $campos = [ordered]@{ codigo = $Codigo; nombre = $Nombre; descripcion = 'Entrada administrativa de menu. Las APIs autorizan por separado.'; modulo = 'ADMINISTRADOR'; activo = 1 }
    if ($null -ne $existente) { foreach ($campo in @('nombre','descripcion','modulo')) { $campos[$campo] = $existente[$campo] } }
    foreach ($campo in @('codigo','nombre','descripcion','modulo')) { if ($null -ne $campos[$campo]) { Comprobar-TextoDestino $Snapshot 'adm_permiso' $campo $campos[$campo] } }
    $accion = 'insertar'; if ($null -ne $existente) { $accion = 'conservar' }
    [void]$Modelo.permissions.Add(@{ fields = $campos; existing = $existente; action = $accion })
}

