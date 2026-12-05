<# .SYNOPSIS Hospeda modulos reales con snapshot sintetico exclusivamente de prueba, sin abrir conexiones DB. #>
param([int]$Puerto,[string]$Salida,[switch]$SelectorUbicacion,[switch]$PerfilOpcional)
$ErrorActionPreference = 'Stop'
foreach ($modulo in @('Diagnostico','ConsultasRbac','PlanRbac','PlantillasRbac','DesplieguesRbac','PaquetesSql','InformesHtml','ServidorLocal')) { . (Join-Path $PSScriptRoot ('../src/' + $modulo + '.ps1')) }
$columnas = @()
foreach ($tabla in $script:ColumnasRbac.Keys) { foreach ($campo in $script:ColumnasRbac[$tabla]) { $columnas += @{ TABLE_NAME = $tabla; COLUMN_NAME = $campo; CHARACTER_MAXIMUM_LENGTH = 1000; CHARACTER_SET_NAME = 'latin1'; COLUMN_TYPE = 'varchar(1000)'; IS_NULLABLE = 'YES' } } }
$script:snapshotBloqueo = @{ metadata = @{ version = '5.7.44'; database = 'fixture'; server = '127.0.0.1'; readOnly = $false }; schema = @{ columnas = $columnas }; tables = @{ ra_menu_principal = @(); adm_permiso = @(); adm_perfil = @(@{ id_perfil = 41; codigo = 'COMPARTIDO_QA'; nombre = 'Perfil compartido QA'; descripcion = 'Fixture'; activo = 1 }); adm_perfil_permiso = @(); adm_menu_permiso = @(); adm_usuario_perfil = @(@{ id_perfil = 41; id_Remit_Dest_Int = 202; activo = 1 }); remit_dest_interno = @(@{ id_Remit_Dest_Int = 101; Login_Usuario = 'OPERADOR.QA'; Estado_Usuario = 1 },@{ id_Remit_Dest_Int = 202; Login_Usuario = 'USUARIO.QA'; Estado_Usuario = 1 }) } }
foreach ($def in @(@('ADM-PR-00',900000,0,'contenedor','',90),@('ADM-CTX-HIST-01',900001,900000,'pantalla','/dashboard/administrador/contexto-historico',1),@('ADM-TER-01',900002,900000,'contenedor','',2),@('ADM-TER-HOM-01',900003,900002,'pantalla','/dashboard/administrador/terceros/homonimia',1))) {
    $nodo = Crear-NodoMenuPropuesto @{ nombre = $def[0]; valueNode = $def[0]; tipo = $def[3]; padreValueNode = 'ADM-PR-00'; ruta = $def[4]; icono = 'fa-solid fa-file-lines'; orden = $def[5] } $script:snapshotBloqueo
    $nodo.fields.IdMenuPrincipal = $def[1]; $nodo.fields.IdPadre = $def[2]; $script:snapshotBloqueo.tables.ra_menu_principal += $nodo.fields
}
$indice = 1
foreach ($codigo in @('ADM_MENU_VER','ADM_CTX_HIST_CONSULTA','ADM_TERCEROS_HOMONIMIA_CONSULTA')) { $script:snapshotBloqueo.tables.adm_permiso += @{ id_permiso = $indice; codigo = $codigo; nombre = $codigo; descripcion = 'Fixture'; modulo = 'ADMINISTRADOR'; activo = 1 }; $indice++ }
$script:snapshotBloqueo.tables.adm_menu_permiso = @(@{ id_menu_principal = 900000; id_permiso = 1; activo = 1 })
$script:selectorUbicacionHabilitado = [bool]$SelectorUbicacion
$script:consultasParcialesSelector = 0
if ($SelectorUbicacion) {
    $script:snapshotBloqueo.tables.ra_menu_principal[0].NombreModulo = 'Administrador'
    $script:snapshotBloqueo.tables.ra_menu_principal[2].NombreModulo = 'Terceros'
    $script:snapshotBloqueo.tables.ra_menu_principal[3].NombreModulo = 'Indice de homonimia'
    $script:snapshotSelectorB = $script:snapshotBloqueo.Clone()
    $script:snapshotSelectorB.metadata = @{ version = '5.7.44'; database = 'fixture-b'; server = '127.0.0.1'; readOnly = $false }
    $script:snapshotSelectorB.tables = $script:snapshotBloqueo.tables.Clone()
    $script:snapshotSelectorB.tables.ra_menu_principal = @($script:snapshotBloqueo.tables.ra_menu_principal | ForEach-Object { $copia = [ordered]@{}; foreach ($clave in $_.Keys) { $copia[$clave] = $_[$clave] }; $copia })
    $script:snapshotSelectorB.tables.ra_menu_principal[2].NombreModulo = 'Terceros B'
    foreach ($def in @(@('ADM-OCULTO-01',910001,900000,0,'ADM','', 'Oculto'),@('ADM-HIJO-OCULTO-01',910002,910001,1,'ADM','','Hijo oculto'),@('ADM-OTRO-01',910003,900000,1,'WF','','Otro modulo'),@('ADM-HUERFANO-01',910004,999999,1,'ADM','','Huerfano'),@('ADM-CICLO-A',910005,910006,1,'ADM','','Ciclo A'),@('ADM-CICLO-B',910006,910005,1,'ADM','','Ciclo B'),@('ADM-BAJO-PANTALLA-01',910007,900001,1,'ADM','','Bajo pantalla'))) {
        $fila = [ordered]@{}; foreach ($clave in $script:snapshotBloqueo.tables.ra_menu_principal[0].Keys) { $fila[$clave] = $script:snapshotBloqueo.tables.ra_menu_principal[0][$clave] }
        $fila.ValueNode = $def[0]; $fila.IdMenuPrincipal = $def[1]; $fila.IdPadre = $def[2]; $fila.VisibleNode = $def[3]; $fila.TIpoModulo = $def[4]; $fila.UrlNode = $def[5]; $fila.NombreModulo = $def[6]
        $script:snapshotBloqueo.tables.ra_menu_principal += $fila
    }
    foreach ($indiceSelector in 1..205) {
        $fila = [ordered]@{}; foreach ($clave in $script:snapshotBloqueo.tables.ra_menu_principal[0].Keys) { $fila[$clave] = $script:snapshotBloqueo.tables.ra_menu_principal[0][$clave] }
        $fila.ValueNode = 'ADM-PAGINA-' + $indiceSelector; $fila.IdMenuPrincipal = 920000 + $indiceSelector; $fila.IdPadre = 900000; $fila.NombreModulo = 'Grupo pagina ' + $indiceSelector
        if ($indiceSelector -eq 205) { $fila.NombreModulo = '<img src=x onerror=alert(1)> Grupo seguro' }
        $script:snapshotBloqueo.tables.ra_menu_principal += $fila
    }
}
function Obtener-SnapshotRbac {
    <# .SYNOPSIS Sustituye solo la lectura DB dentro de este harness; no se importa en el iniciador normal. #>
    param($Estado,$ConexionId,$Identidades,$LoginExacto)
    if ($script:selectorUbicacionHabilitado) {
        if ($ConexionId -eq 'destino-b') { return $script:snapshotSelectorB }
        if ($ConexionId -eq 'fallo') { Lanzar-FalloAsistente 'QUERY_FAILED' 'consulta-rbac' 'leer-catalogo' }
        if ($ConexionId -eq 'parcial') { $script:consultasParcialesSelector++; if ($script:consultasParcialesSelector -gt 1) { Lanzar-FalloAsistente 'QUERY_FAILED' 'consulta-rbac' 'leer-catalogo' } }
    }
    return $script:snapshotBloqueo
}
[void][IO.Directory]::CreateDirectory($Salida)
$estado = @{ config = @{ connections = @(@{ id = 'fixture'; label = 'Destino sintetico QA'; server = 'localhost'; database = 'fixture'; purpose = 'deployment'; organizationIsolation = 'dedicated-database'; isolationReference = 'QA' }) }; providerError = $null; doctor = @{ aprobado = $false; mensaje = 'Fixture sin conexiones DB' }; authority = '127.0.0.1:' + $Puerto; origin = 'http://127.0.0.1:' + $Puerto; bootstrap = (Obtener-SecretoAsistente); bootstrapUsed = $false; bootstrapExpires = [DateTime]::UtcNow.AddSeconds(120); sessions = @{}; plans = @{}; packages = @{}; outputRoot = $Salida; htmlPath = (Join-Path $PSScriptRoot '../asistente.html'); logPath = (Join-Path $Salida 'operaciones.jsonl'); openBrowser = $false }
if ($SelectorUbicacion) { foreach ($idSelector in @('destino-b','fallo','parcial')) { $estado.config.connections += @{ id = $idSelector; label = $idSelector; server = 'localhost'; database = $idSelector; purpose = 'deployment'; organizationIsolation = 'dedicated-database'; isolationReference = 'QA' } } }
if ($PerfilOpcional) { $estado.config.connections[0].purpose = 'test' }
Iniciar-ServidorAsistente $estado
