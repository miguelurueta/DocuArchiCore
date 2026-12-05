Set-StrictMode -Version 2.0
. (Join-Path $PSScriptRoot 'PlantillasRbac.ps1')
. (Join-Path $PSScriptRoot 'DesplieguesRbac.ps1')

function Leer-CuerpoAsistente {
    <# .SYNOPSIS Lee JSON UTF-8 acotado antes de consultar datos o crear paquetes. #>
    param($Peticion)
    if ($Peticion.ContentType -notmatch '^application/json(?:\s*;\s*charset=utf-8)?$') { Lanzar-FalloAsistente 'CONTENT_TYPE_REQUIRED' }
    if ($Peticion.ContentLength64 -gt 65536) { Lanzar-FalloAsistente 'BODY_TOO_LARGE' }
    $memoria = New-Object IO.MemoryStream
    try {
        $buffer = New-Object byte[] 4096
        while (($leidos = $Peticion.InputStream.Read($buffer, 0, $buffer.Length)) -gt 0) {
            if ($memoria.Length + $leidos -gt 65536) { Lanzar-FalloAsistente 'BODY_TOO_LARGE' }
            $memoria.Write($buffer, 0, $leidos)
        }
        try { $texto = (New-Object Text.UTF8Encoding $false, $true).GetString($memoria.ToArray()); Comprobar-ClavesJsonUnicas $texto; $objeto = Convertir-AObjetoSimple (ConvertFrom-Json -InputObject $texto -ErrorAction Stop) }
        catch { Lanzar-FalloAsistente 'INVALID_REQUEST' 'solicitud' 'leer-json' $_.Exception }
        if ($objeto -isnot [Collections.IDictionary]) { Lanzar-FalloAsistente 'INVALID_REQUEST' }
        return $objeto
    } finally { $memoria.Dispose() }
}

function Obtener-NombreCookieSesionAsistente {
    <# .SYNOPSIS Aisla la cookie por puerto para que otras instancias locales no sobrescriban la sesion. #>
    param($Estado)
    return ('asistente_local_' + ([Uri]$Estado.origin).Port)
}

function Obtener-SesionAsistente {
    <# .SYNOPSIS Resuelve una cookie opaca y expira la sesion tras treinta minutos de inactividad. #>
    param($Estado, $Peticion)
    $cookie = $Peticion.Cookies[(Obtener-NombreCookieSesionAsistente $Estado)]
    if ($null -eq $cookie -or -not $Estado.sessions.ContainsKey($cookie.Value)) { Lanzar-FalloAsistente 'SESSION_REQUIRED' }
    $sesion = $Estado.sessions[$cookie.Value]
    if ($sesion.expires -lt [DateTime]::UtcNow) { $Estado.sessions.Remove($sesion.id); Lanzar-FalloAsistente 'SESSION_REQUIRED' }
    $sesion.expires = [DateTime]::UtcNow.AddMinutes(30)
    return $sesion
}

function Resolver-PeticionAsistente {
    <# .SYNOPSIS Despacha un contrato cerrado despues de comprobar Host, origen, sesion y CSRF. #>
    param($Estado, $Contexto)
    $peticion = $Contexto.Request; $salida = $Contexto.Response
    $id = [Guid]::NewGuid().ToString('N'); $cronometro = [Diagnostics.Stopwatch]::StartNew()
    $principal = $null; $respuesta = $null; $operacion = 'validar-solicitud'; $etapa = 'http'; $bytes = $null
    try {
        $salida.Headers['Cache-Control'] = 'no-store'
        $salida.Headers['X-Content-Type-Options'] = 'nosniff'
        $salida.Headers['Referrer-Policy'] = 'no-referrer'
        $salida.Headers['X-Frame-Options'] = 'DENY'
        if ($peticion.Headers['Host'] -cne $Estado.authority -or -not [Net.IPAddress]::IsLoopback($peticion.RemoteEndPoint.Address)) { Lanzar-FalloAsistente 'ACCESS_DENIED' }
        $origen = $peticion.Headers['Origin']
        if ($origen -and $origen -cne $Estado.origin) { Lanzar-FalloAsistente 'ACCESS_DENIED' }
        if ($peticion.HttpMethod -eq 'POST' -and $origen -cne $Estado.origin) { Lanzar-FalloAsistente 'ACCESS_DENIED' }
        if ($peticion.Url.Query -ne '') { Lanzar-FalloAsistente 'INVALID_REQUEST' }
        $ruta = $peticion.Url.AbsolutePath
        if ($ruta -eq '/' -and $peticion.HttpMethod -eq 'GET') {
            $operacion = 'abrir-interfaz'; $salida.ContentType = 'text/html; charset=utf-8'
            $salida.Headers['Content-Security-Policy'] = "default-src 'none'; script-src 'self' 'unsafe-inline'; style-src 'self' 'unsafe-inline'; connect-src 'self'; base-uri 'none'; frame-ancestors 'none'; form-action 'none'"
            $bytes = [IO.File]::ReadAllBytes($Estado.htmlPath)
            $respuesta = Crear-RespuestaAsistente $null $id $etapa $operacion
        } elseif ($ruta -in @('/plantillas.js','/perfiles.js','/ayuda-campos.js','/ayuda-perfiles.html','/local/catalogo/administracion-ocr')) {
            if ($peticion.HttpMethod -ne 'GET') { Lanzar-FalloAsistente 'METHOD_NOT_ALLOWED' }
            $operacion = 'leer-recurso-interfaz'; $salida.ContentType = 'application/javascript; charset=utf-8'
            $archivo = Join-Path (Split-Path -Parent $Estado.htmlPath) 'plantillas.js'
            if ($ruta -eq '/perfiles.js') { $archivo = Join-Path (Split-Path -Parent $Estado.htmlPath) 'perfiles.js' }
            if ($ruta -eq '/ayuda-campos.js') { $archivo = Join-Path (Split-Path -Parent $Estado.htmlPath) 'ayuda-campos.js' }
            if ($ruta -eq '/ayuda-perfiles.html') {
                $archivo = Join-Path (Split-Path -Parent $Estado.htmlPath) 'ayuda-perfiles.html'; $salida.ContentType = 'text/html; charset=utf-8'
                $salida.Headers['Content-Security-Policy'] = "default-src 'none'; script-src 'self'; style-src 'self' 'unsafe-inline'; base-uri 'none'; frame-ancestors 'none'; form-action 'none'"
            }
            if ($ruta -eq '/local/catalogo/administracion-ocr') { $archivo = Join-Path (Split-Path -Parent $Estado.htmlPath) 'catalogo/administracion-ocr.json'; $salida.ContentType = 'application/json; charset=utf-8' }
            $bytes = [IO.File]::ReadAllBytes($archivo); $respuesta = Crear-RespuestaAsistente $null $id $etapa $operacion
        } elseif ($ruta -eq '/local/session') {
            if ($peticion.HttpMethod -ne 'POST') { Lanzar-FalloAsistente 'METHOD_NOT_ALLOWED' }
            $operacion = 'crear-sesion'; $cuerpo = Leer-CuerpoAsistente $peticion
            Comprobar-ClavesAsistente $cuerpo @('secretoInicio','reanudar')
            if ($cuerpo.Contains('reanudar')) {
                Comprobar-ClavesAsistente $cuerpo @('reanudar') @('reanudar')
                if ($cuerpo.reanudar -isnot [bool] -or -not $cuerpo.reanudar) { Lanzar-FalloAsistente 'INVALID_REQUEST' }
                $operacion = 'reanudar-sesion'
                $sesion = Obtener-SesionAsistente $Estado $peticion
            } else {
                Comprobar-ClavesAsistente $cuerpo @('secretoInicio') @('secretoInicio')
                if ($Estado.bootstrapUsed -or $Estado.bootstrapExpires -lt [DateTime]::UtcNow -or -not (Comparar-SecretoAsistente ([string]$cuerpo.secretoInicio) $Estado.bootstrap)) { Lanzar-FalloAsistente 'SESSION_REQUIRED' }
                $Estado.bootstrapUsed = $true; $Estado.bootstrap = ''
                $sesion = @{ id = (Obtener-SecretoAsistente); csrf = (Obtener-SecretoAsistente); expires = [DateTime]::UtcNow.AddMinutes(30) }
                $Estado.sessions[$sesion.id] = $sesion
            }
            $salida.Headers.Add('Set-Cookie', (Obtener-NombreCookieSesionAsistente $Estado) + '=' + $sesion.id + '; Path=/; HttpOnly; SameSite=Strict; Max-Age=1800')
            $respuesta = Crear-RespuestaAsistente @{ csrfToken = $sesion.csrf; expiresInSeconds = 1800 } $id $etapa $operacion
        } else {
            $sesion = Obtener-SesionAsistente $Estado $peticion
            $salida.Headers.Add('Set-Cookie', (Obtener-NombreCookieSesionAsistente $Estado) + '=' + $sesion.id + '; Path=/; HttpOnly; SameSite=Strict; Max-Age=1800')
            $cuerpo = $null
            if ($peticion.HttpMethod -eq 'POST') {
                if (-not (Comparar-SecretoAsistente $peticion.Headers['X-CSRF-Token'] $sesion.csrf)) { Lanzar-FalloAsistente 'ACCESS_DENIED' }
                $cuerpo = Leer-CuerpoAsistente $peticion
            }
            $datos = $null
            switch -Regex -CaseSensitive ($ruta) {
                '^/local/conexiones$' {
                    if ($peticion.HttpMethod -ne 'GET') { Lanzar-FalloAsistente 'METHOD_NOT_ALLOWED' }
                    $operacion = 'listar-conexiones'
                    $datos = @{ provider = $Estado.doctor; connections = @($Estado.config.connections | ForEach-Object { @{ connectionId = $_.id; label = $_.label; server = $_.server; database = $_.database; isolation = $_.organizationIsolation; assignmentAllowed = (Obtener-CapacidadAsignacionPrueba $_) } }) }
                    break
                }
                '^/local/consultas$' { if ($peticion.HttpMethod -ne 'POST') { Lanzar-FalloAsistente 'METHOD_NOT_ALLOWED' }; $operacion = 'consultar-catalogo'; $datos = Consultar-CatalogoRbac $Estado $cuerpo; break }
                '^/local/perfiles/consultas$' { if ($peticion.HttpMethod -ne 'POST') { Lanzar-FalloAsistente 'METHOD_NOT_ALLOWED' }; $etapa='perfiles'; $operacion='consultar-perfiles'; $datos=Consultar-PerfilesRbac $Estado $cuerpo; break }
                '^/local/perfiles/catalogo$' { if ($peticion.HttpMethod -ne 'POST') { Lanzar-FalloAsistente 'METHOD_NOT_ALLOWED' }; $etapa='perfiles'; $operacion='explorar-permisos'; $datos=Consultar-CatalogoPermisosPerfil $Estado $cuerpo; break }
                '^/local/perfiles/planes$' { if ($peticion.HttpMethod -ne 'POST') { Lanzar-FalloAsistente 'METHOD_NOT_ALLOWED' }; $etapa='perfiles'; $operacion='planificar-perfil'; $datos=Crear-PlanPerfilIndependiente $Estado $sesion $cuerpo $id; break }
                '^/local/plantillas/validaciones$' { if ($peticion.HttpMethod -ne 'POST') { Lanzar-FalloAsistente 'METHOD_NOT_ALLOWED' }; $etapa = 'plantilla'; $operacion = 'validar-plantilla'; $datos = Validar-PlantillaRbac $cuerpo; break }
                '^/local/despliegues/planes$' { if ($peticion.HttpMethod -ne 'POST') { Lanzar-FalloAsistente 'METHOD_NOT_ALLOWED' }; $etapa = 'planificacion'; $operacion = 'preparar-destino'; $datos = Crear-PlanDespliegueRbac $Estado $sesion $cuerpo; break }
                '^/local/planes$' { if ($peticion.HttpMethod -ne 'POST') { Lanzar-FalloAsistente 'METHOD_NOT_ALLOWED' }; $operacion = 'crear-plan'; $datos = Crear-PlanRbac $Estado $sesion $cuerpo; break }
                '^/local/paquetes$' { if ($peticion.HttpMethod -ne 'POST') { Lanzar-FalloAsistente 'METHOD_NOT_ALLOWED' }; $operacion = 'exportar-paquete'; $datos = Exportar-PaqueteRbac $Estado $sesion $cuerpo; break }
                '^/local/verificaciones$' { if ($peticion.HttpMethod -ne 'POST') { Lanzar-FalloAsistente 'METHOD_NOT_ALLOWED' }; $operacion = 'verificar-plan'; $datos = Comparar-PlanAplicadoRbac $Estado $sesion $cuerpo; break }
                '^/local/paquetes/([a-f0-9]{32})/archivos/(prevalidacion|resumen|ensayo|aplicacion|verificacion|manifiesto)$' {
                    if ($peticion.HttpMethod -ne 'GET') { Lanzar-FalloAsistente 'METHOD_NOT_ALLOWED' }
                    $operacion = 'descargar-archivo'; $paqueteId = $Matches[1]; $archivoId = $Matches[2]
                    if (-not $Estado.packages.ContainsKey($paqueteId) -or $Estado.packages[$paqueteId].sessionId -cne $sesion.id) { Lanzar-FalloAsistente 'NOT_FOUND' }
                    $paquete = $Estado.packages[$paqueteId]; $coincidenciasArchivo = @($paquete.public.files | Where-Object { $_.fileId -ceq $archivoId })
                    if($coincidenciasArchivo.Count -ne 1){Lanzar-FalloAsistente 'NOT_FOUND'}
                    $archivo = $coincidenciasArchivo[0]
                    $bytes = [IO.File]::ReadAllBytes((Join-Path $paquete.root $archivo.nombre))
                    if ((Obtener-HuellaAsistente $bytes -Bytes) -cne $archivo.sha256) { Lanzar-FalloAsistente 'CONFLICT' }
                    $salida.ContentType = $archivo.mediaType + '; charset=utf-8'
                    $salida.Headers['Content-Disposition'] = 'attachment; filename="' + $archivo.nombre + '"'
                    break
                }
                default { Lanzar-FalloAsistente 'NOT_FOUND' }
            }
            $respuesta = Crear-RespuestaAsistente $datos $id $etapa $operacion
            if ($ruta -in @('/local/planes','/local/paquetes','/local/despliegues/planes','/local/perfiles/planes')) { $respuesta.status = 201 }
        }
    } catch { $principal = $_.Exception; $bytes = $null; $respuesta = Crear-RespuestaAsistente $null $id $etapa $operacion $principal }
    try {
        $salida.StatusCode = $respuesta.status
        $salida.Headers['X-Request-Id'] = $id
        if ($null -eq $bytes) { $salida.ContentType = 'application/json; charset=utf-8'; $bytes = [Text.Encoding]::UTF8.GetBytes((Convertir-AJsonAsistente $respuesta.body)) }
        $salida.ContentLength64 = $bytes.Length
        $salida.OutputStream.Write($bytes, 0, $bytes.Length)
    } catch { if ($null -ne $principal) { Agregar-FalloSecundario $principal $_.Exception } else { $principal = $_.Exception } }
    finally {
        try { $salida.Close() } catch { if ($null -ne $principal) { Agregar-FalloSecundario $principal $_.Exception } }
        try { Registrar-OperacionAsistente $Estado.logPath $respuesta $cronometro.Elapsed.TotalMilliseconds $null $principal }
        catch { if ($null -ne $principal) { Agregar-FalloSecundario $principal $_.Exception } }
    }
}

function Iniciar-ServidorAsistente {
    <# .SYNOPSIS Mantiene un listener exclusivo loopback y lo cierra incluso ante interrupcion. #>
    param($Estado)
    $listener = New-Object Net.HttpListener
    $listener.Prefixes.Add($Estado.origin + '/')
    $listener.TimeoutManager.EntityBody = [TimeSpan]::FromSeconds(15)
    $listener.TimeoutManager.HeaderWait = [TimeSpan]::FromSeconds(15)
    try {
        $listener.Start()
        Write-Output ('ASISTENTE_URL=' + $Estado.origin + '/#' + $Estado.bootstrap)
        if ($Estado.openBrowser) { Start-Process ($Estado.origin + '/#' + $Estado.bootstrap) }
        while ($listener.IsListening) {
            $pendiente = $listener.BeginGetContext($null, $null)
            while (-not $pendiente.AsyncWaitHandle.WaitOne(100)) { }
            try { $contexto = $listener.EndGetContext($pendiente) } finally { $pendiente.AsyncWaitHandle.Close() }
            Resolver-PeticionAsistente $Estado $contexto
        }
    } finally { $listener.Close() }
}
