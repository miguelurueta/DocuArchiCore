$ErrorActionPreference = "Stop"

$scriptPath = Join-Path $PSScriptRoot "repo-visibility.ps1"
if (-not (Test-Path $scriptPath)) {
  throw "No existe repo-visibility.ps1"
}

$content = Get-Content $scriptPath -Raw

function Assert-Contains {
  param(
    [Parameter(Mandatory = $true)]
    [string]$Text,

    [Parameter(Mandatory = $true)]
    [string]$Expected
  )

  if ($Text -notlike "*$Expected*") {
    throw "Falta contenido obligatorio: $Expected"
  }
}

Assert-Contains -Text $content -Expected 'ConfirmVisibilityChange'
Assert-Contains -Text $content -Expected '--accept-visibility-change-consequences'
Assert-Contains -Text $content -Expected '"repo", "edit"'
Assert-Contains -Text $content -Expected 'miguelurueta/DocuArchiCore'
Assert-Contains -Text $content -Expected 'miguelurueta/DocuArchi.Api'
Assert-Contains -Text $content -Expected 'miguelurueta/MiApp.DTOs'
Assert-Contains -Text $content -Expected 'miguelurueta/MiApp.Repository'
Assert-Contains -Text $content -Expected 'miguelurueta/MiApp.Services'
Assert-Contains -Text $content -Expected 'Modo previsualizacion'

Write-Output "PASS: repo-visibility exige confirmacion explicita y cubre los repositorios backend estandar."
