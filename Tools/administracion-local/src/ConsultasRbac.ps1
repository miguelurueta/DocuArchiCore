Set-StrictMode -Version 2.0

$script:ColumnasRbac = [ordered]@{
    adm_perfil = @('id_perfil','codigo','nombre','descripcion','activo','creado_en','creado_por','actualizado_en','actualizado_por')
    adm_permiso = @('id_permiso','codigo','nombre','descripcion','modulo','activo','creado_en','creado_por','actualizado_en','actualizado_por')
    adm_usuario_perfil = @('id_Remit_Dest_Int','id_perfil','activo','asignado_en','asignado_por','revocado_en','revocado_por','motivo')
    adm_perfil_permiso = @('id_perfil','id_permiso','activo','asignado_en','asignado_por')
    adm_menu_permiso = @('id_menu_principal','id_permiso','activo','creado_en','creado_por')
    ra_menu_principal = @('IdMenuPrincipal','NombreModulo','ValueNode','ToltipNode','UrlNode','PageName','VisibleNode','NodoPlantillaRadicado','TipoPlantilla','IdPlantilla','UrlExterna','UrlContent','ValueContent','ValueCard','ValueCardConten','TIpoModulo','AcesoDirecto','IdPadre','Orden','Icono')
    remit_dest_interno = @('id_Remit_Dest_Int','Login_Usuario','Estado_Usuario')
}
$script:OrdenRbac = @{
    adm_perfil = 'id_perfil'; adm_permiso = 'id_permiso'; adm_usuario_perfil = 'id_Remit_Dest_Int,id_perfil'
    adm_perfil_permiso = 'id_perfil,id_permiso'; adm_menu_permiso = 'id_menu_principal,id_permiso'; ra_menu_principal = 'IdMenuPrincipal'
}

function Leer-ConfiguracionAsistente {
    <# .SYNOPSIS Lee configuracion explicita sin importar secretos de la API ni de E2E. #>
    param([string]$Ruta)
    try { $configuracion = Convertir-AObjetoSimple (ConvertFrom-Json -InputObject ([IO.File]::ReadAllText($Ruta, [Text.Encoding]::UTF8))) }
    catch { Lanzar-FalloAsistente 'CONFIGURATION_INVALID' 'configuracion' 'leer-configuracion' $_.Exception }
    Comprobar-ClavesAsistente $configuracion @('schemaVersion','provider','connections') @('schemaVersion','provider','connections')
    if ($configuracion.schemaVersion -ne 1 -or @($configuracion.connections).Count -gt 1000) { Lanzar-FalloAsistente 'CONFIGURATION_INVALID' }
    $ids = @{}
    foreach ($conexion in $configuracion.connections) {
        Comprobar-ClavesAsistente $conexion @('id','label','server','database','secretEnvironmentVariable','organizationIsolation','isolationReference','allowPrivilegedLocalAccount','privilegedAccountAuthorization','purpose') @('id','label','server','database','secretEnvironmentVariable','organizationIsolation','isolationReference')
        if ($conexion.Contains('purpose') -and $conexion.purpose -cnotin @('test','deployment')) { Lanzar-FalloAsistente 'CONFIGURATION_INVALID' }
        if ($conexion.Contains('purpose') -and $conexion.purpose -ceq 'test' -and $conexion.server -cnotin @('localhost','127.0.0.1','::1')) { Lanzar-FalloAsistente 'CONFIGURATION_INVALID' }
        if ($conexion.Contains('allowPrivilegedLocalAccount')) {
            if ($conexion.allowPrivilegedLocalAccount -isnot [bool]) { Lanzar-FalloAsistente 'CONFIGURATION_INVALID' }
            if ($conexion.allowPrivilegedLocalAccount -and ($conexion.server -cnotin @('localhost','127.0.0.1','::1') -or -not $conexion.Contains('privilegedAccountAuthorization') -or [string]::IsNullOrWhiteSpace($conexion.privilegedAccountAuthorization))) { Lanzar-FalloAsistente 'CONFIGURATION_INVALID' }
        }
        foreach ($campo in @('id','label','server','database','secretEnvironmentVariable','isolationReference')) { [void](Obtener-TextoAsistente $conexion[$campo] 200) }
        if ($conexion.id -cnotmatch '^[a-z][a-z0-9-]{0,59}$' -or $ids.ContainsKey($conexion.id) -or $conexion.secretEnvironmentVariable -notmatch '^[A-Z][A-Z0-9_]{1,99}$') { Lanzar-FalloAsistente 'CONFIGURATION_INVALID' }
        $ids[$conexion.id] = $true
    }
    return $configuracion
}

function Comprobar-ProveedorAsistente {
    <# .SYNOPSIS Comprueba runtime y hash/version del DLL aprobado sin instalar ni buscar reemplazos. #>
    param($Configuracion)
    $proveedor = $Configuracion.provider
    Comprobar-ClavesAsistente $proveedor @('path','sha256','runtimeMajor','version','serverVersions','approvalReference') @('path','sha256','runtimeMajor','version','serverVersions','approvalReference')
    if (-not [Environment]::Is64BitProcess -or $PSVersionTable.PSVersion.Major -ne 5 -or $PSVersionTable.PSVersion.Minor -ne 1 -or $proveedor.runtimeMajor -ne 5 -or $proveedor.sha256 -cnotmatch '^[a-f0-9]{64}$' -or [string]::IsNullOrWhiteSpace($proveedor.approvalReference) -or $proveedor.approvalReference -match 'REEMPLAZAR') { Lanzar-FalloAsistente 'PROVIDER_REQUIRED' 'doctor' 'comprobar-proveedor' }
    try {
        $ruta = [IO.Path]::GetFullPath([Environment]::ExpandEnvironmentVariables($proveedor.path))
        if ($ruta -match '[\\/](bin|obj)[\\/]' -or -not [IO.File]::Exists($ruta)) { Lanzar-FalloAsistente 'PROVIDER_REQUIRED' }
        $huella = Obtener-HuellaAsistente ([IO.File]::ReadAllBytes($ruta)) -Bytes
        $nombre = [Reflection.AssemblyName]::GetAssemblyName($ruta)
        if ($huella -cne $proveedor.sha256 -or $nombre.Name -ne 'MySql.Data' -or $nombre.Version.ToString() -cne $proveedor.version) { Lanzar-FalloAsistente 'PROVIDER_REQUIRED' }
        $cargado = @([AppDomain]::CurrentDomain.GetAssemblies() | Where-Object { $_.GetName().Name -eq 'MySql.Data' })
        if ($cargado.Count -gt 0) {
            if ((Obtener-HuellaAsistente ([IO.File]::ReadAllBytes($cargado[0].Location)) -Bytes) -cne $huella) { Lanzar-FalloAsistente 'PROVIDER_REQUIRED' }
        } else { Add-Type -Path $ruta -ErrorAction Stop }
        return @{ runtime = $PSVersionTable.PSVersion.ToString(); providerVersion = $nombre.Version.ToString(); sha256 = $huella; aprobado = $true }
    } catch {
        if ($null -ne (Obtener-FalloControlado $_.Exception)) { throw }
        Lanzar-FalloAsistente 'PROVIDER_REQUIRED' 'doctor' 'comprobar-proveedor' $_.Exception
    }
}

function Obtener-ConexionConfigurada {
    <# .SYNOPSIS Resuelve un identificador conocido y verifica aislamiento fisico declarado. #>
    param($Estado, [string]$Identificador)
    if ($null -ne $Estado.providerError) { throw $Estado.providerError }
    $coincidencias = @($Estado.config.connections | Where-Object { $_.id -ceq $Identificador })
    if ($coincidencias.Count -ne 1) { Lanzar-FalloAsistente 'INVALID_REQUEST' 'conexion' 'resolver-conexion' }
    $perfil = $coincidencias[0]
    if ($perfil.organizationIsolation -cne 'dedicated-database' -or $perfil.isolationReference -match 'REEMPLAZAR' -or [string]::IsNullOrWhiteSpace($perfil.isolationReference)) { Lanzar-FalloAsistente 'SCOPE_INVALID' 'conexion' 'comprobar-aislamiento' }
    return $perfil
}

function Convertir-FalloProveedor {
    <# .SYNOPSIS Traduce numeros/tipos conocidos sin extraer causas de mensajes potencialmente sensibles. #>
    param([Exception]$Excepcion, [string]$Operacion, [switch]$Apertura)
    if ($null -ne (Obtener-FalloControlado $Excepcion)) { throw $Excepcion }
    $actual = $Excepcion
    for ($i = 0; $null -ne $actual -and $i -lt 20; $i++) {
        if ($actual -is [TimeoutException]) { Lanzar-FalloAsistente 'QUERY_TIMEOUT' 'consulta-rbac' $Operacion $Excepcion }
        if ($actual.GetType().FullName -eq 'MySql.Data.MySqlClient.MySqlException') {
            if ($actual.Number -eq 1045) { Lanzar-FalloAsistente 'DB_ACCESS_DENIED' 'conexion' $Operacion $Excepcion }
            if ($actual.Number -in @(1049,1146,1054)) { Lanzar-FalloAsistente 'SCHEMA_INVALID' 'consulta-rbac' $Operacion $Excepcion }
            if ($actual.Number -in @(3024,1317)) { Lanzar-FalloAsistente 'QUERY_TIMEOUT' 'consulta-rbac' $Operacion $Excepcion }
        }
        $actual = $actual.InnerException
    }
    if ($Apertura) { Lanzar-FalloAsistente 'CONNECTION_UNAVAILABLE' 'conexion' $Operacion $Excepcion }
    Lanzar-FalloAsistente 'QUERY_FAILED' 'consulta-rbac' $Operacion $Excepcion
}

function Abrir-ConexionLectura {
    <# .SYNOPSIS Abre solo el DSN externo del perfil y compara host/base, sin aceptar cambios del cliente. #>
    param($Estado, $Perfil)
    $secreto = [Environment]::GetEnvironmentVariable($Perfil.secretEnvironmentVariable)
    if ([string]::IsNullOrWhiteSpace($secreto)) { $secreto = [Environment]::GetEnvironmentVariable($Perfil.secretEnvironmentVariable, 'User') }
    if ([string]::IsNullOrWhiteSpace($secreto)) { Lanzar-FalloAsistente 'CONFIGURATION_INVALID' 'conexion' 'resolver-credencial' }
    $conexion = $null
    try {
        $builder = New-Object MySql.Data.MySqlClient.MySqlConnectionStringBuilder -ArgumentList $secreto
        if ($builder.Server -cne $Perfil.server -or $builder.Database -cne $Perfil.database) { Lanzar-FalloAsistente 'SCOPE_INVALID' 'conexion' 'comparar-destino' }
        $builder.ConnectionTimeout = 15
        $conexion = New-Object MySql.Data.MySqlClient.MySqlConnection -ArgumentList $builder.ConnectionString
        $conexion.Open()
        return $conexion
    } catch {
        $principal = $_.Exception
        if ($null -ne $conexion) { try { $conexion.Dispose() } catch { Agregar-FalloSecundario $principal $_.Exception } }
        Convertir-FalloProveedor $principal 'abrir-conexion' -Apertura
    } finally { $secreto = $null }
}

function Leer-FilasCatalogo {
    <# .SYNOPSIS Ejecuta una sentencia SELECT interna y parametrizada, liberando lector y comando aun ante fallo. #>
    param($Conexion, [string]$Sentencia, $Parametros = @{}, $Transaccion = $null)
    if ($Sentencia -notmatch '^\s*SELECT\s' -or $Sentencia -match ';') { Lanzar-FalloAsistente 'INVALID_REQUEST' 'consulta-rbac' 'catalogo-interno' }
    $comando = $Conexion.CreateCommand()
    $lector = $null; $principal = $null
    try {
        $comando.CommandTimeout = 15
        $comando.CommandText = $Sentencia
        if ($null -ne $Transaccion) { $comando.Transaction = $Transaccion }
        foreach ($clave in $Parametros.Keys) { [void]$comando.Parameters.AddWithValue('@' + $clave, $Parametros[$clave]) }
        $lector = $comando.ExecuteReader()
        $filas = New-Object System.Collections.ArrayList
        while ($lector.Read()) {
            $fila = [ordered]@{}
            for ($i = 0; $i -lt $lector.FieldCount; $i++) {
                $valor = $lector.GetValue($i)
                if ($valor -is [bool]) { $valor = [int]$valor }
                $fila[$lector.GetName($i)] = Convertir-AObjetoSimple $valor
            }
            [void]$filas.Add($fila)
            if ($filas.Count -gt 20000) { Lanzar-FalloAsistente 'QUERY_LIMIT' 'consulta-rbac' 'limitar-filas' }
        }
        return $filas.ToArray()
    } catch { $principal = $_.Exception; Convertir-FalloProveedor $principal 'leer-catalogo' }
    finally {
        foreach ($recurso in @($lector,$comando)) {
            if ($null -ne $recurso) {
                try { $recurso.Dispose() } catch { if ($null -ne $principal) { Agregar-FalloSecundario $principal $_.Exception } else { Lanzar-FalloAsistente 'QUERY_FAILED' 'consulta-rbac' 'cerrar-lector' $_.Exception } }
            }
        }
    }
}

function Leer-TablaRbac {
    <# .SYNOPSIS Lee por paginas internas unicamente tablas y columnas fijadas por el servidor. #>
    param($Conexion, [string]$Tabla, $Transaccion)
    if (-not $script:OrdenRbac.ContainsKey($Tabla)) { Lanzar-FalloAsistente 'INVALID_REQUEST' }
    $filas = New-Object System.Collections.ArrayList
    for ($inicio = 0; $inicio -le 20000; $inicio += 200) {
        $sentencia = 'SELECT ' + ($script:ColumnasRbac[$Tabla] -join ',') + ' FROM ' + $Tabla + ' ORDER BY ' + $script:OrdenRbac[$Tabla] + ' LIMIT 200 OFFSET @inicio'
        $pagina = @(Leer-FilasCatalogo $Conexion $sentencia @{ inicio = $inicio } $Transaccion)
        foreach ($fila in $pagina) { [void]$filas.Add($fila) }
        if ($filas.Count -gt 20000) { Lanzar-FalloAsistente 'QUERY_LIMIT' }
        if ($pagina.Count -lt 200) { break }
    }
    return $filas.ToArray()
}

function Leer-MetadatosLectura {
    <# .SYNOPSIS Acredita base/version y privilegios propios sin consultar contrasenas ni SHOW GRANTS. #>
    param($Conexion, $Perfil, $Estado, $Transaccion)
    $filas = @(Leer-FilasCatalogo $Conexion "SELECT DATABASE() AS base, VERSION() AS version, @@character_set_database AS charset, @@sql_mode AS sqlMode, SUBSTRING_INDEX(CURRENT_USER(),'@',1) AS cuenta, CONCAT(QUOTE(SUBSTRING_INDEX(CURRENT_USER(),'@',1)),'@',QUOTE(SUBSTRING_INDEX(CURRENT_USER(),'@',-1))) AS grantee" @{} $Transaccion)
    $metadatos = $filas[0]
    if ($metadatos.base -cne $Perfil.database) { Lanzar-FalloAsistente 'SCOPE_INVALID' }
    if ($metadatos.version -cnotin $Estado.config.provider.serverVersions) { Lanzar-FalloAsistente 'PROVIDER_REQUIRED' 'doctor' 'comprobar-version-servidor' }
    $privilegios = @(Leer-FilasCatalogo $Conexion "SELECT PRIVILEGE_TYPE, IS_GRANTABLE FROM information_schema.USER_PRIVILEGES WHERE GRANTEE=@grantee UNION ALL SELECT PRIVILEGE_TYPE, IS_GRANTABLE FROM information_schema.SCHEMA_PRIVILEGES WHERE GRANTEE=@grantee UNION ALL SELECT PRIVILEGE_TYPE, IS_GRANTABLE FROM information_schema.TABLE_PRIVILEGES WHERE GRANTEE=@grantee UNION ALL SELECT PRIVILEGE_TYPE, IS_GRANTABLE FROM information_schema.COLUMN_PRIVILEGES WHERE GRANTEE=@grantee" @{ grantee = $metadatos.grantee } $Transaccion)
    $soloLectura = @($privilegios | Where-Object { $_.PRIVILEGE_TYPE -notin @('USAGE','SELECT','SHOW VIEW') -or $_.IS_GRANTABLE -eq 'YES' }).Count -eq 0 -and @($privilegios | Where-Object { $_.PRIVILEGE_TYPE -eq 'SELECT' }).Count -gt 0
    $rootLocalAutorizado = $Perfil.Contains('allowPrivilegedLocalAccount') -and $Perfil.allowPrivilegedLocalAccount -eq $true -and $Perfil.server -cin @('localhost','127.0.0.1','::1') -and $Perfil.Contains('privilegedAccountAuthorization') -and -not [string]::IsNullOrWhiteSpace($Perfil.privilegedAccountAuthorization) -and $metadatos.cuenta -ceq 'root'
    if (-not $soloLectura -and -not $rootLocalAutorizado) { Lanzar-FalloAsistente 'READONLY_REQUIRED' 'conexion' 'comprobar-privilegios' }
    return @{ database = $metadatos.base; server = $Perfil.server; version = $metadatos.version; charset = $metadatos.charset; sqlMode = $metadatos.sqlMode; readOnly = $soloLectura; queryOnly = $true; privilegedLocalAccountAuthorized = $rootLocalAutorizado }
}

function Leer-EsquemaRbac {
    <# .SYNOPSIS Contrasta columnas, claves y motores existentes sin crear ni reparar estructura. #>
    param($Conexion, [string]$Base, $Transaccion)
    $tablas = @(Leer-FilasCatalogo $Conexion "SELECT TABLE_NAME, ENGINE FROM information_schema.TABLES WHERE TABLE_SCHEMA=@base AND TABLE_NAME IN ('adm_perfil','adm_permiso','adm_usuario_perfil','adm_perfil_permiso','adm_menu_permiso','ra_menu_principal','remit_dest_interno') ORDER BY TABLE_NAME" @{ base = $Base } $Transaccion)
    $columnas = @(Leer-FilasCatalogo $Conexion "SELECT TABLE_NAME, COLUMN_NAME, DATA_TYPE, COLUMN_TYPE, IS_NULLABLE, CHARACTER_MAXIMUM_LENGTH, CHARACTER_SET_NAME, EXTRA FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=@base AND TABLE_NAME IN ('adm_perfil','adm_permiso','adm_usuario_perfil','adm_perfil_permiso','adm_menu_permiso','ra_menu_principal','remit_dest_interno') ORDER BY TABLE_NAME,ORDINAL_POSITION" @{ base = $Base } $Transaccion)
    $claves = @(Leer-FilasCatalogo $Conexion "SELECT TABLE_NAME, COLUMN_NAME, CONSTRAINT_NAME, REFERENCED_TABLE_NAME, REFERENCED_COLUMN_NAME FROM information_schema.KEY_COLUMN_USAGE WHERE TABLE_SCHEMA=@base AND TABLE_NAME IN ('adm_perfil','adm_permiso','adm_usuario_perfil','adm_perfil_permiso','adm_menu_permiso','ra_menu_principal','remit_dest_interno') ORDER BY TABLE_NAME,CONSTRAINT_NAME,ORDINAL_POSITION" @{ base = $Base } $Transaccion)
    $indices = @(Leer-FilasCatalogo $Conexion "SELECT TABLE_NAME, INDEX_NAME, COLUMN_NAME, SEQ_IN_INDEX FROM information_schema.STATISTICS WHERE TABLE_SCHEMA=@base AND NON_UNIQUE=0 AND TABLE_NAME IN ('adm_perfil','adm_permiso','ra_menu_principal') ORDER BY TABLE_NAME,INDEX_NAME,SEQ_IN_INDEX" @{ base = $Base } $Transaccion)
    if ($tablas.Count -ne 7 -or @($tablas | Where-Object { $_.ENGINE -ne 'InnoDB' }).Count -gt 0) { Lanzar-FalloAsistente 'SCHEMA_INVALID' 'esquema' 'comprobar-motores' }
    foreach ($tabla in $script:ColumnasRbac.Keys) {
        foreach ($columna in $script:ColumnasRbac[$tabla]) {
            if (@($columnas | Where-Object { $_.TABLE_NAME -eq $tabla -and $_.COLUMN_NAME -eq $columna }).Count -ne 1) { Lanzar-FalloAsistente 'SCHEMA_INVALID' 'esquema' 'comprobar-columnas' }
        }
    }
    $primarias = @{ adm_perfil = 'id_perfil'; adm_permiso = 'id_permiso'; adm_usuario_perfil = 'id_Remit_Dest_Int,id_perfil'; adm_perfil_permiso = 'id_perfil,id_permiso'; adm_menu_permiso = 'id_menu_principal,id_permiso'; ra_menu_principal = 'IdMenuPrincipal'; remit_dest_interno = 'id_Remit_Dest_Int' }
    foreach ($tabla in $primarias.Keys) {
        $observada = (@($claves | Where-Object { $_.TABLE_NAME -eq $tabla -and $_.CONSTRAINT_NAME -eq 'PRIMARY' } | ForEach-Object { $_.COLUMN_NAME }) -join ',')
        if ($observada -ine $primarias[$tabla]) { Lanzar-FalloAsistente 'SCHEMA_INVALID' 'esquema' 'comprobar-clave-primaria' }
    }
    foreach ($relacion in @(@('adm_usuario_perfil','id_Remit_Dest_Int','remit_dest_interno','id_Remit_Dest_Int'),@('adm_usuario_perfil','id_perfil','adm_perfil','id_perfil'),@('adm_perfil_permiso','id_perfil','adm_perfil','id_perfil'),@('adm_perfil_permiso','id_permiso','adm_permiso','id_permiso'),@('adm_menu_permiso','id_menu_principal','ra_menu_principal','IdMenuPrincipal'),@('adm_menu_permiso','id_permiso','adm_permiso','id_permiso'))) {
        if (@($claves | Where-Object { $_.TABLE_NAME -eq $relacion[0] -and $_.COLUMN_NAME -eq $relacion[1] -and $_.REFERENCED_TABLE_NAME -eq $relacion[2] -and $_.REFERENCED_COLUMN_NAME -eq $relacion[3] }).Count -ne 1) { Lanzar-FalloAsistente 'SCHEMA_INVALID' 'esquema' 'comprobar-relaciones' }
    }
    foreach ($columna in $columnas) {
        if ($columna.COLUMN_NAME -match '^(id_|IdMenuPrincipal$|IdPadre$|creado_por$|asignado_por$|revocado_por$|actualizado_por$)' -and $columna.DATA_TYPE -notin @('int','mediumint','smallint','bigint')) { Lanzar-FalloAsistente 'SCHEMA_INVALID' 'esquema' 'comprobar-tipos' }
    }
    foreach ($tabla in @('adm_perfil','adm_permiso')) {
        $unicos = @($indices | Where-Object { $_.TABLE_NAME -eq $tabla } | Group-Object { $_.INDEX_NAME } | Where-Object { $_.Count -eq 1 -and $_.Group[0].COLUMN_NAME -eq 'codigo' })
        if ($unicos.Count -lt 1) { Lanzar-FalloAsistente 'SCHEMA_INVALID' 'esquema' 'comprobar-codigos-unicos' }
    }
    $identidadMenu = @($columnas | Where-Object { $_.TABLE_NAME -eq 'ra_menu_principal' -and $_.COLUMN_NAME -eq 'IdMenuPrincipal' -and $_.EXTRA -match '(^|\s)auto_increment(\s|$)' })
    $codigoMenu = @($indices | Where-Object { $_.TABLE_NAME -eq 'ra_menu_principal' } | Group-Object { $_.INDEX_NAME } | Where-Object { $_.Count -eq 1 -and $_.Group[0].COLUMN_NAME -eq 'ValueNode' })
    if ($identidadMenu.Count -ne 1 -or $codigoMenu.Count -lt 1) { Lanzar-FalloAsistente 'SCHEMA_INVALID' 'esquema' 'comprobar-identidad-menu' }
    return @{ tablas = $tablas; columnas = $columnas; claves = $claves; indices = $indices; compatible = $true }
}

function Obtener-SnapshotRbac {
    <# .SYNOPSIS Materializa lecturas coherentes y acotadas dentro de una transaccion breve sin locks de escritura. #>
    param($Estado, [string]$ConexionId, [long[]]$Identidades = @(), [string]$LoginExacto = '')
    $perfil = Obtener-ConexionConfigurada $Estado $ConexionId
    $conexion = Abrir-ConexionLectura $Estado $perfil
    $transaccion = $null; $principal = $null
    try {
        $transaccion = $conexion.BeginTransaction([Data.IsolationLevel]::RepeatableRead)
        $metadatos = Leer-MetadatosLectura $conexion $perfil $Estado $transaccion
        $esquema = Leer-EsquemaRbac $conexion $perfil.database $transaccion
        $datos = [ordered]@{}
        foreach ($tabla in $script:OrdenRbac.Keys | Sort-Object) { $datos[$tabla] = @(Leer-TablaRbac $conexion $tabla $transaccion) }
        if ([string]::IsNullOrEmpty($LoginExacto)) {
            $seleccionados = @($Identidades | Select-Object -Unique)
            if ($seleccionados.Count -gt 2) { Lanzar-FalloAsistente 'INVALID_REQUEST' }
            if ($seleccionados.Count -eq 0) { $datos['remit_dest_interno'] = @() }
            else {
                $parametros = @{}; $nombres = @()
                for ($i = 0; $i -lt $seleccionados.Count; $i++) { $parametros['id' + $i] = $seleccionados[$i]; $nombres += '@id' + $i }
                $datos['remit_dest_interno'] = @(Leer-FilasCatalogo $conexion ('SELECT id_Remit_Dest_Int,Login_Usuario,Estado_Usuario FROM remit_dest_interno WHERE id_Remit_Dest_Int IN (' + ($nombres -join ',') + ') ORDER BY id_Remit_Dest_Int') $parametros $transaccion)
            }
        } else {
            $encontrados = @(Leer-FilasCatalogo $conexion 'SELECT id_Remit_Dest_Int,Login_Usuario,Estado_Usuario FROM remit_dest_interno WHERE Login_Usuario=@login ORDER BY id_Remit_Dest_Int LIMIT 3' @{ login = $LoginExacto } $transaccion)
            if ($encontrados.Count -gt 1) { Lanzar-FalloAsistente 'CONFLICT' 'identidad' 'buscar-usuario-exacto' }
            $datos['remit_dest_interno'] = $encontrados
        }
        if (@($datos.ra_menu_principal | Group-Object { $_.ValueNode } | Where-Object { $_.Count -gt 1 }).Count -gt 0) { Lanzar-FalloAsistente 'SCHEMA_INVALID' 'esquema' 'comprobar-value-node' }
        $transaccion.Commit()
        return @{ metadata = $metadatos; schema = $esquema; tables = $datos }
    } catch { $principal = $_.Exception; Convertir-FalloProveedor $principal 'obtener-snapshot' }
    finally {
        foreach ($recurso in @($transaccion,$conexion)) {
            if ($null -ne $recurso) { try { $recurso.Dispose() } catch { if ($null -ne $principal) { Agregar-FalloSecundario $principal $_.Exception } else { Lanzar-FalloAsistente 'QUERY_FAILED' 'consulta-rbac' 'liberar-snapshot' $_.Exception } } }
        }
    }
}

function Seleccionar-PaginaRbac {
    <# .SYNOPSIS Devuelve una pagina con total real sin confundirla con el conjunto completo. #>
    param([object[]]$Filas, [int]$Pagina = 1, [int]$Tamano = 100)
    return @{ items = @($Filas | Select-Object -Skip (($Pagina - 1) * $Tamano) -First $Tamano); total = @($Filas).Count; page = $Pagina; pageSize = $Tamano }
}

function Consultar-CatalogoRbac {
    <# .SYNOPSIS Valida la operacion publica y devuelve solo su proyeccion de lectura permitida. #>
    param($Estado, $Solicitud)
    Comprobar-ClavesAsistente $Solicitud @('connectionId','operation','parameters') @('connectionId','operation','parameters')
    $conexionId = Obtener-TextoAsistente $Solicitud.connectionId 60
    $operacion = Obtener-TextoAsistente $Solicitud.operation 40
    $parametros = $Solicitud.parameters
    $permitidas = switch ($operacion) {
        'usuario-exacto' { @('login') }
        'asignaciones' { @('usuarioGestionId','page','pageSize') }
        'permisos-efectivos' { @('usuarioGestionId','page','pageSize') }
        'impacto-perfil' { @('perfilCodigo','page','pageSize') }
        'reservas-menu' { @('ids') }
        { $_ -in @('esquema','perfiles','permisos','menu') } { @('page','pageSize') }
        default { Lanzar-FalloAsistente 'INVALID_REQUEST' }
    }
    Comprobar-ClavesAsistente $parametros @($permitidas)
    $obligatorias = switch ($operacion) { 'usuario-exacto' { @('login') }; { $_ -in @('asignaciones','permisos-efectivos') } { @('usuarioGestionId') }; 'impacto-perfil' { @('perfilCodigo') }; 'reservas-menu' { @('ids') }; default { @() } }
    Comprobar-ClavesAsistente $parametros @($permitidas) @($obligatorias)
    $pagina = 1; $tamano = 100; $usuarioId = 0L
    if ($parametros.Contains('page')) { $pagina = Obtener-NumeroAsistente $parametros.page 1 100000 }
    if ($parametros.Contains('pageSize')) { $tamano = Obtener-NumeroAsistente $parametros.pageSize 1 200 }
    if ($operacion -in @('asignaciones','permisos-efectivos')) { $usuarioId = Obtener-NumeroAsistente $parametros.usuarioGestionId }
    $login = ''
    if ($operacion -eq 'usuario-exacto') { $login = Obtener-TextoAsistente $parametros.login 120 }
    $snapshot = Obtener-SnapshotRbac $Estado $conexionId @($usuarioId | Where-Object { $_ -gt 0 }) $login
    $tablas = $snapshot.tables
    switch ($operacion) {
        'esquema' { return @{ metadata = $snapshot.metadata; schema = $snapshot.schema } }
        'usuario-exacto' { return Seleccionar-PaginaRbac @($tablas.remit_dest_interno) 1 3 }
        'perfiles' { return Seleccionar-PaginaRbac @($tablas.adm_perfil) $pagina $tamano }
        'permisos' { return Seleccionar-PaginaRbac @($tablas.adm_permiso) $pagina $tamano }
        'menu' { return Seleccionar-PaginaRbac @($tablas.ra_menu_principal) $pagina $tamano }
        'asignaciones' { return Seleccionar-PaginaRbac @($tablas.adm_usuario_perfil | Where-Object { $_.id_Remit_Dest_Int -eq $usuarioId }) $pagina $tamano }
        'permisos-efectivos' {
            $perfiles = @($tablas.adm_usuario_perfil | Where-Object { $_.id_Remit_Dest_Int -eq $usuarioId -and $_.activo -eq 1 } | ForEach-Object { $_.id_perfil })
            $activos = @($tablas.adm_perfil | Where-Object { $_.activo -eq 1 -and $_.id_perfil -in $perfiles } | ForEach-Object { $_.id_perfil })
            $ids = @($tablas.adm_perfil_permiso | Where-Object { $_.activo -eq 1 -and $_.id_perfil -in $activos } | ForEach-Object { $_.id_permiso } | Select-Object -Unique)
            return Seleccionar-PaginaRbac @($tablas.adm_permiso | Where-Object { $_.activo -eq 1 -and $_.id_permiso -in $ids }) $pagina $tamano
        }
        'impacto-perfil' {
            $codigo = Obtener-TextoAsistente $parametros.perfilCodigo 80
            $perfil = @($tablas.adm_perfil | Where-Object { $_.codigo -ceq $codigo })
            if ($perfil.Count -ne 1) { Lanzar-FalloAsistente 'CONFLICT' }
            return Seleccionar-PaginaRbac @($tablas.adm_usuario_perfil | Where-Object { $_.id_perfil -eq $perfil[0].id_perfil -and $_.activo -eq 1 }) $pagina $tamano
        }
        'reservas-menu' {
            if ($parametros.ids -isnot [array] -or @($parametros.ids).Count -gt 2) { Lanzar-FalloAsistente 'INVALID_REQUEST' }
            $ids = @($parametros.ids | ForEach-Object { Obtener-NumeroAsistente $_ })
            return Seleccionar-PaginaRbac @($tablas.ra_menu_principal | Where-Object { $_.IdMenuPrincipal -in $ids }) 1 200
        }
    }
}
