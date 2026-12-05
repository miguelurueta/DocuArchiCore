Set-StrictMode -Version 2.0

$script:ErroresAsistente = @{
    INVALID_REQUEST = @(400, 'Revise los campos de la solicitud.', 'REQUEST_VALIDATION_FAILED', 'La solicitud no cumple el contrato admitido.')
    SESSION_REQUIRED = @(401, 'Abra una sesion nueva desde la direccion del iniciador.', 'LOCAL_SESSION_INVALID', 'La sesion local no existe o ha vencido.')
    ACCESS_DENIED = @(403, 'Esta solicitud no esta autorizada para esta sesion.', 'LOCAL_ORIGIN_OR_CSRF_DENIED', 'La solicitud no supera la comprobacion local de acceso.')
    NOT_FOUND = @(404, 'El recurso solicitado no existe.', $null, $null)
    METHOD_NOT_ALLOWED = @(405, 'El metodo no esta permitido para este recurso.', $null, $null)
    CONFLICT = @(409, 'Los datos cambiaron o son incompatibles. Revise la propuesta de nuevo.', 'RBAC_STATE_CONFLICT', 'El estado consultado no permite reutilizar la propuesta.')
    BODY_TOO_LARGE = @(413, 'La solicitud supera el limite de 64 KiB.', 'REQUEST_BODY_LIMIT', 'El cuerpo excede el limite permitido.')
    CONTENT_TYPE_REQUIRED = @(415, 'Envie un documento JSON en UTF-8.', 'REQUEST_CONTENT_TYPE', 'El tipo de contenido no esta admitido.')
    PROVIDER_REQUIRED = @(503, 'El responsable debe provisionar y aprobar un proveedor MySQL compatible.', 'MYSQL_PROVIDER_NOT_APPROVED', 'No hay una combinacion de runtime y proveedor aprobada disponible.')
    CONFIGURATION_INVALID = @(503, 'Revise la configuracion local autorizada.', 'LOCAL_CONFIGURATION_INVALID', 'La configuracion no supera las comprobaciones del servidor.')
    CONNECTION_UNAVAILABLE = @(503, 'No fue posible abrir la conexion aprobada.', 'DB_CONNECTION_UNAVAILABLE', 'El proveedor no pudo abrir la conexion configurada.')
    DB_ACCESS_DENIED = @(503, 'La credencial de lectura no permite esta conexion.', 'DB_AUTHENTICATION_DENIED', 'El servidor rechazo la credencial configurada.')
    READONLY_REQUIRED = @(503, 'Utilice una cuenta que tenga exclusivamente permisos de lectura.', 'DB_READONLY_ACCOUNT_REQUIRED', 'Los privilegios observados no cumplen la frontera SELECT.')
    SCOPE_INVALID = @(503, 'La base o su aislamiento no coinciden con la configuracion aprobada.', 'DB_SCOPE_NOT_APPROVED', 'El alcance de la conexion no pudo acreditarse.')
    SCHEMA_INVALID = @(503, 'El esquema administrativo requiere revision del DBA.', 'RBAC_SCHEMA_INCOMPATIBLE', 'Las tablas, claves o relaciones no cumplen el contrato requerido.')
    QUERY_FAILED = @(500, 'No fue posible completar la consulta de lectura.', $null, $null)
    QUERY_TIMEOUT = @(504, 'La consulta supero el tiempo permitido. Intente de nuevo.', 'DB_QUERY_TIMEOUT', 'La lectura no termino dentro del limite de 15 segundos.')
    QUERY_LIMIT = @(400, 'El conjunto supera el limite operativo. Acote la consulta.', 'QUERY_RESULT_LIMIT', 'No se entregan resultados incompletos como si fueran completos.')
    CHARSET_INVALID = @(400, 'El texto contiene caracteres que el esquema no puede representar.', 'TARGET_CHARSET_MISMATCH', 'El texto no puede codificarse sin perdida en el charset aprobado.')
    EXPORT_FAILED = @(500, 'No fue posible preparar el paquete completo.', 'PACKAGE_EXPORT_FAILED', 'La exportacion no termino correctamente; no se publico un paquete parcial.')
    PACKAGE_LIMIT = @(400, 'El paquete supera el limite de 10 MiB.', 'PACKAGE_SIZE_LIMIT', 'Los archivos superan el limite de exportacion.')
    INTERNAL_ERROR = @(500, 'No fue posible completar la operacion.', $null, $null)
}

function Lanzar-FalloAsistente {
    <# .SYNOPSIS Crea un fallo controlado conservando la causa solo en memoria. #>
    param([string]$Codigo, [string]$Etapa = '', [string]$Operacion = '', [Exception]$Causa = $null)
    if (-not $script:ErroresAsistente.ContainsKey($Codigo)) { $Codigo = 'INTERNAL_ERROR' }
    $fallo = [InvalidOperationException]::new(('ADMIN_ASSISTANT_' + $Codigo), $Causa)
    $fallo.Data['AsistenteCodigo'] = $Codigo
    $fallo.Data['AsistenteEtapa'] = $Etapa
    $fallo.Data['AsistenteOperacion'] = $Operacion
    throw $fallo
}

function Obtener-FalloControlado {
    <# .SYNOPSIS Busca la causa controlada entre envoltorios sin examinar mensajes del proveedor. #>
    param([Exception]$Excepcion)
    $actual = $Excepcion
    for ($i = 0; $null -ne $actual -and $i -lt 20; $i++) {
        if ($actual.Data.Contains('AsistenteCodigo')) { return $actual }
        $actual = $actual.InnerException
    }
    return $null
}

function Agregar-FalloSecundario {
    <# .SYNOPSIS Conserva una causa de limpieza separada de la causa principal, sin registrarla cruda. #>
    param([Exception]$Principal, [Exception]$Secundario)
    if (-not $Principal.Data.Contains('AsistenteSecundarios')) { $Principal.Data['AsistenteSecundarios'] = New-Object System.Collections.ArrayList }
    [void]$Principal.Data['AsistenteSecundarios'].Add($Secundario)
}

function Convertir-AObjetoSimple {
    <# .SYNOPSIS Normaliza JSON y valores de proveedor a diccionarios y arrays sin perder null o booleanos. #>
    param($Valor)
    if ($null -eq $Valor -or $Valor -is [DBNull]) { return $null }
    if ($Valor -is [DateTime]) { return $Valor.ToString('yyyy-MM-dd HH:mm:ss.FFFFFF', [Globalization.CultureInfo]::InvariantCulture).TrimEnd('.') }
    if ($Valor -is [string] -or $Valor -is [ValueType]) { return $Valor }
    if ($Valor -is [System.Collections.IDictionary] -or $Valor -is [PSCustomObject]) {
        $resultado = [ordered]@{}
        $claves = @()
        if ($Valor -is [System.Collections.IDictionary]) { $claves = @($Valor.Keys) } else { $claves = @($Valor.PSObject.Properties | ForEach-Object { $_.Name }) }
        [string[]]$ordenadas = @($claves | ForEach-Object { [string]$_ })
        [Array]::Sort($ordenadas, [StringComparer]::Ordinal)
        foreach ($clave in $ordenadas) {
            if ($Valor -is [System.Collections.IDictionary]) { $resultado[$clave] = Convertir-AObjetoSimple $Valor[$clave] }
            else { $resultado[$clave] = Convertir-AObjetoSimple $Valor.PSObject.Properties[$clave].Value }
        }
        return $resultado
    }
    if ($Valor -is [System.Collections.IEnumerable] -and $Valor -isnot [string]) {
        $elementos = @($Valor | ForEach-Object { Convertir-AObjetoSimple $_ })
        return ,$elementos
    }
    return $Valor
}

function Convertir-AJsonAsistente {
    <# .SYNOPSIS Serializa el contrato local o el snapshot con orden estable. #>
    param($Valor)
    return ConvertTo-Json -InputObject (Convertir-AObjetoSimple $Valor) -Depth 60 -Compress
}

function Obtener-HuellaAsistente {
    <# .SYNOPSIS Calcula SHA256 de bytes o de JSON canonico para ligar revision y evidencia. #>
    param($Valor, [switch]$Bytes)
    if ($Bytes) { $datos = [byte[]]$Valor } else { $datos = [Text.Encoding]::UTF8.GetBytes((Convertir-AJsonAsistente $Valor)) }
    $algoritmo = [Security.Cryptography.SHA256]::Create()
    try { return ([BitConverter]::ToString($algoritmo.ComputeHash($datos))).Replace('-', '').ToLowerInvariant() }
    finally { $algoritmo.Dispose() }
}

function Obtener-SecretoAsistente {
    <# .SYNOPSIS Genera un secreto criptografico de 256 bits para una sesion local. #>
    $bytes = New-Object byte[] 32
    $generador = [Security.Cryptography.RandomNumberGenerator]::Create()
    try { $generador.GetBytes($bytes) } finally { $generador.Dispose() }
    return ([BitConverter]::ToString($bytes)).Replace('-', '').ToLowerInvariant()
}

function Comparar-SecretoAsistente {
    <# .SYNOPSIS Compara secretos sin detener la comparacion en el primer caracter distinto. #>
    param([string]$Esperado, [string]$Recibido)
    if ([string]::IsNullOrEmpty($Esperado) -or $Esperado.Length -ne $Recibido.Length) { return $false }
    $diferencia = 0
    for ($i = 0; $i -lt $Esperado.Length; $i++) { $diferencia = $diferencia -bor ([int][char]$Esperado[$i] -bxor [int][char]$Recibido[$i]) }
    return $diferencia -eq 0
}

function Comprobar-ClavesAsistente {
    <# .SYNOPSIS Rechaza campos desconocidos y ausencias sin imprimir datos del solicitante. #>
    param($Objeto, [string[]]$Permitidas, [string[]]$Obligatorias = @())
    if ($null -eq $Objeto -or $Objeto -isnot [System.Collections.IDictionary]) { Lanzar-FalloAsistente 'INVALID_REQUEST' }
    foreach ($clave in $Objeto.Keys) { if ([string]$clave -cnotin $Permitidas) { Lanzar-FalloAsistente 'INVALID_REQUEST' } }
    foreach ($clave in $Obligatorias) { if (-not $Objeto.Contains($clave) -or $null -eq $Objeto[$clave]) { Lanzar-FalloAsistente 'INVALID_REQUEST' } }
}

function Obtener-NumeroAsistente {
    <# .SYNOPSIS Valida enteros JSON reales dentro del rango del contrato. #>
    param($Valor, [long]$Minimo = 1, [long]$Maximo = 2147483647)
    $numero = 0L
    if ($null -eq $Valor -or $Valor -is [string] -or $Valor -is [bool] -or -not [long]::TryParse([string]$Valor, [ref]$numero) -or $numero -lt $Minimo -or $numero -gt $Maximo) { Lanzar-FalloAsistente 'INVALID_REQUEST' }
    return $numero
}

function Obtener-TextoAsistente {
    <# .SYNOPSIS Valida texto acotado sin controles y conserva su significado funcional. #>
    param($Valor, [int]$Maximo, [switch]$Vacio)
    if ($Valor -isnot [string]) { Lanzar-FalloAsistente 'INVALID_REQUEST' }
    $texto = $Valor.Trim()
    if (($texto.Length -eq 0 -and -not $Vacio) -or $texto.Length -gt $Maximo -or $texto -match '[\x00-\x1F\x7F]') { Lanzar-FalloAsistente 'INVALID_REQUEST' }
    return $texto
}

function Crear-RespuestaAsistente {
    <# .SYNOPSIS Construye exito o error publico usando exclusivamente diagnostico controlado. #>
    param($Datos, [string]$SolicitudId, [string]$Etapa, [string]$Operacion, [Exception]$Excepcion = $null)
    if ($null -eq $Excepcion) {
        return @{ status = 200; body = @{ success = $true; message = 'Operacion completada.'; data = $Datos; errors = @(); meta = @{ RequestId = $SolicitudId; Metadata = @{ Stage = $Etapa; Operation = $Operacion; TechnicalCode = $null; TechnicalDetail = $null } } } }
    }
    $controlado = Obtener-FalloControlado $Excepcion
    $codigo = 'INTERNAL_ERROR'
    if ($null -ne $controlado) {
        $codigo = [string]$controlado.Data['AsistenteCodigo']
        if ($controlado.Data['AsistenteEtapa']) { $Etapa = [string]$controlado.Data['AsistenteEtapa'] }
        if ($controlado.Data['AsistenteOperacion']) { $Operacion = [string]$controlado.Data['AsistenteOperacion'] }
    }
    $descriptor = $script:ErroresAsistente[$codigo]
    return @{ status = $descriptor[0]; body = @{ success = $false; message = $descriptor[1]; data = $null; errors = @(@{ Code = 'ADMIN_ASSISTANT_' + $codigo; UserMessage = $descriptor[1] }); meta = @{ RequestId = $SolicitudId; Metadata = @{ Stage = $Etapa; Operation = $Operacion; TechnicalCode = $descriptor[2]; TechnicalDetail = $descriptor[3] } } } }
}

function Registrar-OperacionAsistente {
    <# .SYNOPSIS Registra solo metadatos controlados, nunca parametros, SQL o mensajes de excepcion. #>
    param([string]$Archivo, $Respuesta, [double]$DuracionMs, $UsuarioId = $null, [Exception]$Excepcion = $null)
    $secundarios = 0
    $actual = $Excepcion
    while ($null -ne $actual) {
        if ($actual.Data.Contains('AsistenteSecundarios')) { $secundarios += $actual.Data['AsistenteSecundarios'].Count }
        $actual = $actual.InnerException
    }
    $codigo = $null
    if (-not $Respuesta.body.success) { $codigo = $Respuesta.body.errors[0].Code }
    $fila = @{ requestId = $Respuesta.body.meta.RequestId; stage = $Respuesta.body.meta.Metadata.Stage; operation = $Respuesta.body.meta.Metadata.Operation; errorCode = $codigo; technicalCode = $Respuesta.body.meta.Metadata.TechnicalCode; metaStatus = $Respuesta.status; durationMs = [Math]::Round($DuracionMs, 2); usuarioId = $UsuarioId; secondaryFailureCount = $secundarios }
    [IO.File]::AppendAllText($Archivo, (Convertir-AJsonAsistente $fila) + [Environment]::NewLine, (New-Object Text.UTF8Encoding $false))
}
