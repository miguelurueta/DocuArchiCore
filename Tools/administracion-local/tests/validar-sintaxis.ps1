$ErrorActionPreference = 'Stop'
$raiz = Split-Path -Parent $PSScriptRoot
$fallos = @()
foreach ($archivo in Get-ChildItem -LiteralPath $raiz -Filter *.ps1 -Recurse) {
    $tokens = $null; $errores = $null
    [void][Management.Automation.Language.Parser]::ParseFile($archivo.FullName, [ref]$tokens, [ref]$errores)
    foreach ($errorActual in $errores) { $fallos += ($archivo.Name + ':' + $errorActual.Extent.StartLineNumber + ': ' + $errorActual.Message) }
}
if ($fallos.Count) { $fallos | Write-Output; exit 1 }
Write-Output 'Sintaxis PowerShell: correcta'
