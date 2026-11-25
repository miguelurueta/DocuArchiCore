$ErrorActionPreference = 'Stop'
$tempRoot = Join-Path ([IO.Path]::GetTempPath()) ('opsxj-legibilidad-' + [guid]::NewGuid().ToString('N'))
$project = Join-Path $PSScriptRoot 'code-readability/CodeReadability.csproj'
$build = & dotnet build $project --nologo -v quiet 2>&1
if ($LASTEXITCODE -ne 0) { throw "Fallo de compilacion: $build" }
$program = Join-Path $PSScriptRoot 'code-readability/bin/Debug/net10.0/CodeReadability.dll'
$utf8 = New-Object Text.UTF8Encoding($false)
$caseCount = 0

# La utilidad anidada no debe incorporarse al host web por los glob de MSBuild.
$hostProject = Join-Path $PSScriptRoot '../../DocuArchiCore.csproj'
$hostItems = (& dotnet msbuild $hostProject -nologo -getItem:Compile -getItem:Content -getItem:None -getItem:EmbeddedResource) -join "`n"
if ($LASTEXITCODE -ne 0) { throw 'No se pudo evaluar el proyecto coordinador.' }
if ($hostItems -match 'jira-open[\\/]+code-readability[\\/]') { throw 'El host web incluye archivos de la utilidad anidada.' }
$caseCount++

function EjecutarGitPrueba {
    param([string[]]$Argumentos)
    $output = & git -C $tempRoot @Argumentos 2>&1
    if ($LASTEXITCODE -ne 0) { throw "Git fallo en la prueba: $output" }
}

function EscribirFuentePrueba {
    param([string]$Texto)
    [IO.File]::WriteAllText((Join-Path $tempRoot 'Servicio.cs'), $Texto, $utf8)
}

function ComprobarResultadoRevision {
    param([string]$CodigoEsperado = '', [object]$Revision = $null, [switch]$Verificar, [string]$BaseRef = 'base', [string]$RepoRoot = $tempRoot)
    $request = @{ repositories = @(@{ name = 'Prueba'; root = $RepoRoot; baseRef = $BaseRef }); review = $Revision }
    $requestPath = Join-Path $tempRoot 'request.json'
    [IO.File]::WriteAllText($requestPath, ($request | ConvertTo-Json -Depth 30), $utf8)
    $arguments = @($program, $requestPath)
    if ($Verificar) { $arguments += '--verify' }
    $output = & dotnet @arguments
    $exitCode = $LASTEXITCODE
    $report = ($output -join "`n") | ConvertFrom-Json
    if ($CodigoEsperado) {
        if ($exitCode -eq 0 -or ($report.findings -join ' ') -notmatch [regex]::Escape($CodigoEsperado)) { throw "No detecto ${CodigoEsperado}: $output" }
    }
    elseif ($exitCode -ne 0) { throw "Revision inesperadamente fallida: $output" }
    $script:caseCount++
    return $report
}

try {
    New-Item -ItemType Directory -Path $tempRoot -Force | Out-Null
    EjecutarGitPrueba @('init', '--quiet')
    EjecutarGitPrueba @('config', 'core.autocrlf', 'false')
    EjecutarGitPrueba @('config', 'user.name', 'opsxj-test')
    EjecutarGitPrueba @('config', 'user.email', 'opsxj-test@example.com')
    $historico = @'
class Servicio
{
    public int GetAsync() => 1;
}
'@
    EscribirFuentePrueba $historico
    EjecutarGitPrueba @('add', '.')
    EjecutarGitPrueba @('commit', '--quiet', '-m', 'base')
    EjecutarGitPrueba @('tag', 'base')
    $valido = @'
class Servicio
{
    public int GetAsync() => 1;
    /// <summary>Consulta la cantidad de documentos asignados al usuario.</summary>
    /// <param name="usuarioId">Identificador del usuario propietario de las tareas.</param>
    /// <returns>Cantidad de documentos asignados al usuario.</returns>
    public int ConsultarCantidadDocumentos(int usuarioId) => usuarioId;
}
'@
    EscribirFuentePrueba $valido
    $report = ComprobarResultadoRevision
    if (@($report.members).Count -ne 1 -or $report.members[0].nombre -ne 'ConsultarCantidadDocumentos') { throw 'Incluyo metodo historico intacto.' }
    EscribirFuentePrueba ($historico.Replace("`n", "`r`n"))
    $lineEndings = ComprobarResultadoRevision
    if (@($lineEndings.members).Count -ne 0) { throw 'CRLF produjo falsos miembros modificados.' }
    EscribirFuentePrueba $valido
    ComprobarResultadoRevision 'SEMANTIC_REVIEW' -Verificar | Out-Null
    $review = @{ reviewedBy = 'Revisor de prueba'; reviewedAtUtc = [DateTime]::UtcNow.ToString('o'); members = @(@{
        id = $report.members[0].id; sourceHash = $report.members[0].sourceHash; status = 'passed'; explanation = 'Nombre, parametros y retorno corresponden a la consulta implementada.'
    }) }
    ComprobarResultadoRevision -Revision $review -Verificar | Out-Null
    EscribirFuentePrueba ($valido.Replace('=> usuarioId;', '=> usuarioId + 1;'))
    ComprobarResultadoRevision 'SEMANTIC_REVIEW' -Revision $review -Verificar | Out-Null
    EscribirFuentePrueba ($valido.Replace('ConsultarCantidadDocumentos', 'ResolveAsync'))
    ComprobarResultadoRevision 'NAME_ACTION_OBJECT' | Out-Null
    EscribirFuentePrueba ($valido.Replace('ConsultarCantidadDocumentos', 'BuildWorkflowPolicyAsync'))
    ComprobarResultadoRevision 'NAME_ACTION_OBJECT' | Out-Null
    EscribirFuentePrueba ($valido.Replace('Identificador del usuario propietario de las tareas.', ''))
    ComprobarResultadoRevision 'XML_PARAMS' | Out-Null
    EscribirFuentePrueba ($valido.Replace('Identificador del usuario propietario de las tareas.', "`n    /// "))
    ComprobarResultadoRevision 'XML_PARAMS' | Out-Null
    EscribirFuentePrueba ($valido.Replace('name="usuarioId"', 'name="repository"'))
    ComprobarResultadoRevision 'XML_PARAMS' | Out-Null
    EscribirFuentePrueba ($valido.Replace('/// <returns>', '/// <param name="usuarioId">Parametro duplicado.</param>' + "`n    /// <returns>"))
    ComprobarResultadoRevision 'XML_PARAMS' | Out-Null
    EscribirFuentePrueba ($valido.Replace('/// <summary>', '/// <summary>Duplicado.</summary>' + "`n    /// <summary>"))
    ComprobarResultadoRevision 'XML_SUMMARY' | Out-Null
    EscribirFuentePrueba ($valido.Replace('Consulta la cantidad de documentos asignados al usuario.', 'Fecha 2026-10-30 Ing: Agente'))
    ComprobarResultadoRevision 'XML_SUMMARY' | Out-Null
    EscribirFuentePrueba ($valido.Replace('</summary>', '</param>'))
    ComprobarResultadoRevision 'XML_INVALID' | Out-Null
    EscribirFuentePrueba ($valido.Replace('/// <returns>Cantidad de documentos asignados al usuario.</returns>', ''))
    ComprobarResultadoRevision 'XML_RETURNS' | Out-Null
    EscribirFuentePrueba ($valido.Replace('public int ConsultarCantidadDocumentos', 'public System.Threading.Tasks.Task<int> ConsultarCantidadDocumentos'))
    ComprobarResultadoRevision 'ASYNC_SUFFIX' | Out-Null
    EscribirFuentePrueba ($valido.Replace('/// <summary>Consulta la cantidad de documentos asignados al usuario.</summary>', '/// <summary>ConsultarCantidadDocumentos</summary>'))
    ComprobarResultadoRevision 'XML_SUMMARY' | Out-Null
    EscribirFuentePrueba ($historico.Replace('=> 1', '=> 2'))
    ComprobarResultadoRevision 'XML_REQUIRED' | Out-Null
    EscribirFuentePrueba ($valido + "`n#if DESACTIVADO`nclass Omitida { void Get() {} }`n#endif")
    ComprobarResultadoRevision 'PARSE_OR_CONDITIONAL' | Out-Null

    # Los contratos de enumeracion asincrona no llevan modificador async en la interfaz.
    $enumeracionAsincrona = @'
interface IExplorador
{
    /// <summary>Enumera los manifiestos pendientes sin cargar todo el directorio en memoria.</summary>
    /// <param name="cancelacion">Cancela la enumeracion mientras el consumidor solicita elementos.</param>
    /// <returns>Secuencia asincrona de manifiestos pendientes.</returns>
    System.Collections.Generic.IAsyncEnumerable<string> ExplorarManifiestosPendientesAsync(System.Threading.CancellationToken cancelacion);
    /// <summary>Abre el enumerador asincrono de manifiestos para el consumidor.</summary>
    /// <returns>Enumerador asincrono que debe liberar el consumidor.</returns>
    System.Collections.Generic.IAsyncEnumerator<string> AbrirEnumeradorManifiestosAsync();
}
'@
    EscribirFuentePrueba $enumeracionAsincrona
    $streams = ComprobarResultadoRevision
    if (@($streams.members).Count -ne 2) { throw 'Omitio contratos de enumeracion asincrona.' }
    EscribirFuentePrueba ($enumeracionAsincrona.Replace('ExplorarManifiestosPendientesAsync', 'ExplorarManifiestosPendientes'))
    ComprobarResultadoRevision 'ASYNC_SUFFIX' | Out-Null
    EscribirFuentePrueba ($enumeracionAsincrona.Replace('AbrirEnumeradorManifiestosAsync', 'AbrirEnumeradorManifiestos'))
    ComprobarResultadoRevision 'ASYNC_SUFFIX' | Out-Null
    EscribirFuentePrueba ($valido.Replace('ConsultarCantidadDocumentos', 'ConsultarCantidadDocumentosAsync'))
    ComprobarResultadoRevision 'ASYNC_SUFFIX' | Out-Null

    # Interfaces, sobrecargas, privados, constructor primario y constructor explicito.
    $declaraciones = @'
/// <summary>Consulta documentos usando el repositorio de la bandeja.</summary>
/// <param name="repository">Repositorio que consulta las asignaciones activas.</param>
class Consulta(int repository)
{
    /// <summary>Inicializa la consulta con el repositorio por defecto.</summary>
    public Consulta() : this(0) { }
    /// <summary>Calcula el total de asignaciones pendientes.</summary>
    /// <returns>Total de asignaciones pendientes.</returns>
    private int CalcularTotalAsignaciones() => repository;
}
interface IConsulta
{
    /// <summary>Consulta documentos por identificador de usuario.</summary>
    /// <param name="id">Identificador del usuario propietario.</param>
    /// <returns>Total de documentos encontrados.</returns>
    int ConsultarDocumentos(int id);
    /// <summary>Consulta documentos por nombre de usuario.</summary>
    /// <param name="nombre">Nombre del usuario propietario.</param>
    /// <returns>Total de documentos encontrados.</returns>
    int ConsultarDocumentos(string nombre);
}
'@
    EscribirFuentePrueba $declaraciones
    $report = ComprobarResultadoRevision
    if (@($report.members).Count -ne 5 -or @($report.members.id | Select-Object -Unique).Count -ne 5) { throw 'Inventario incorrecto de constructores/interfaz/sobrecargas.' }
    EjecutarGitPrueba @('add', 'Servicio.cs')
    EjecutarGitPrueba @('commit', '--quiet', '-m', 'constructores e interfaces')
    EjecutarGitPrueba @('tag', '-f', 'base')
    EscribirFuentePrueba ($declaraciones.Replace('=> repository;', '=> repository + 1;'))
    $primary = ComprobarResultadoRevision
    if (@($primary.members).Count -ne 1 -or $primary.members[0].nombre -ne 'CalcularTotalAsignaciones') { throw 'Cambio de metodo hijo modifico falsamente constructor primario.' }
    # Volver a la base inicial conservando los escenarios siguientes independientes.
    EjecutarGitPrueba @('tag', '-f', 'base', 'HEAD~1')
    EscribirFuentePrueba @'
partial class Servicio
{
    /// <summary>Registra la asignacion mediante la implementacion parcial.</summary>
    partial void RegistrarAsignacion();
    /// <summary>Registra la asignacion validada por el servicio.</summary>
    partial void RegistrarAsignacion() { }
}
'@
    $partial = ComprobarResultadoRevision
    if (@($partial.members).Count -ne 2 -or @($partial.members.id | Select-Object -Unique).Count -ne 2) { throw 'Identidades parciales colisionan.' }
    # Una excepcion de contrato permite el nombre impuesto, pero no dispensa XML.
    $framework = @'
class Servicio
{
    /// <summary>Ejecuta la operacion exigida por el contrato externo.</summary>
    /// <returns>Resultado de la operacion externa.</returns>
    public int Execute() => 1;
}
'@
    EscribirFuentePrueba $framework
    $report = ComprobarResultadoRevision 'NAME_ACTION_OBJECT'
    $review.members = @(@{ id = $report.members[0].id; sourceHash = $report.members[0].sourceHash; status = 'passed'; explanation = 'Se conserva el contrato externo y se explica resultado real.'; nameException = @{ kind = 'compatibility'; reason = 'Contrato externo IOperacion.Execute exige ese nombre.' } })
    ComprobarResultadoRevision -Revision $review -Verificar | Out-Null
    $review.members[0].nameException.reason = ''
    ComprobarResultadoRevision 'NAME_ACTION_OBJECT' -Revision $review -Verificar | Out-Null
    EscribirFuentePrueba $historico
    New-Item -ItemType Directory -Path (Join-Path $tempRoot 'Tests') -Force | Out-Null
    [IO.File]::WriteAllText((Join-Path $tempRoot 'Tests/ServicioTests.cs'), 'class ServicioTests { void Get() {} }', $utf8)
    [IO.File]::WriteAllText((Join-Path $tempRoot 'Generado.g.cs'), 'class Generado { void Get() {} }', $utf8)
    $report = ComprobarResultadoRevision -Verificar
    if (@($report.exclusions).Count -ne 2 -or @($report.members).Count -ne 0) { throw 'Exclusiones incorrectas.' }
    ComprobarResultadoRevision 'READABILITY_INPUT' -BaseRef 'rama-inexistente' | Out-Null
    ComprobarResultadoRevision 'READABILITY_INPUT' -RepoRoot (Join-Path $tempRoot 'repo-inexistente') | Out-Null
    Write-Output "PASS: $caseCount casos de legibilidad con Git real y Roslyn."
}
finally {
    $resolved = [IO.Path]::GetFullPath($tempRoot)
    $expectedParent = [IO.Path]::GetFullPath([IO.Path]::GetTempPath()).TrimEnd('\') + '\'
    if ($resolved.StartsWith($expectedParent, [StringComparison]::OrdinalIgnoreCase) -and (Split-Path $resolved -Leaf) -like 'opsxj-legibilidad-*') {
        Remove-Item -LiteralPath $resolved -Recurse -Force -ErrorAction SilentlyContinue
    }
}
