<# .SYNOPSIS Verifica causalidad y sanitizacion sin agregar endpoints de prueba al producto. #>
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot '../src/Diagnostico.ps1')
$secreto = "SELECT documento; Password=oculto; C:\privado\persona.txt; correo@privado.test"
$primaria = $null
try { Lanzar-FalloAsistente 'QUERY_TIMEOUT' 'consulta-rbac' 'leer-catalogo' (New-Object TimeoutException $secreto) } catch { $primaria = $_.Exception }
$controlada = Obtener-FalloControlado $primaria
if ($null -eq $controlada -or $null -eq $controlada.InnerException -or $controlada.InnerException.Message -cne $secreto) { throw 'Se perdio la causa primaria' }
Agregar-FalloSecundario $primaria (New-Object IO.IOException ('Cierre: ' + $secreto))
$respuesta = Crear-RespuestaAsistente $null 'qa-causa' 'http' 'consultar-catalogo' $primaria
if ($respuesta.status -ne 504 -or $respuesta.body.meta.Metadata.Stage -ne 'consulta-rbac') { throw 'Causa conocida incorrecta' }
$json = Convertir-AJsonAsistente $respuesta
if ($json.Contains('Password') -or $json.Contains('SELECT') -or $json.Contains('privado')) { throw 'Diagnostico no sanitizado' }
$desconocida = Crear-RespuestaAsistente $null 'qa-desconocida' 'http' 'consultar-catalogo' (New-Object InvalidOperationException ($secreto + ('x' * 20000)))
if ($desconocida.status -ne 500 -or $null -ne $desconocida.body.meta.Metadata.TechnicalCode -or (Convertir-AJsonAsistente $desconocida).Contains('privado')) { throw 'Causa desconocida inventada o expuesta' }
$temporal = Join-Path ([IO.Path]::GetTempPath()) ('asistente-diagnostico-' + [Guid]::NewGuid().ToString('N') + '.jsonl')
try {
    Registrar-OperacionAsistente $temporal $respuesta 1 $null $primaria
    $linea = ConvertFrom-Json ([IO.File]::ReadAllText($temporal))
    if ($linea.secondaryFailureCount -ne 1 -or $linea.requestId -ne 'qa-causa' -or ([IO.File]::ReadAllText($temporal)).Contains('Password')) { throw 'Log sin correlacion/sanitizacion' }
} finally { if (Test-Path -LiteralPath $temporal) { Remove-Item -LiteralPath $temporal } }
Write-Output 'Causa primaria/secundaria/desconocida y log: PASS'
