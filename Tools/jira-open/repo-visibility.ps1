param(
  [Parameter(Mandatory = $true)]
  [ValidateSet("public", "private")]
  [string]$Visibility,

  [string[]]$Repos = @(
    "miguelurueta/DocuArchiCore",
    "miguelurueta/DocuArchi.Api",
    "miguelurueta/MiApp.DTOs",
    "miguelurueta/MiApp.Repository",
    "miguelurueta/MiApp.Services"
  ),

  [switch]$ConfirmVisibilityChange
)

$ErrorActionPreference = "Stop"

function Invoke-Gh {
  param(
    [Parameter(Mandatory = $true)]
    [string[]]$Arguments,

    [Parameter(Mandatory = $true)]
    [string]$FailureMessage
  )

  $output = & gh @Arguments 2>&1
  if ($LASTEXITCODE -ne 0) {
    $details = ($output | Out-String).Trim()
    throw "$FailureMessage`n$details"
  }

  return $output
}

function Get-RepositoryVisibility {
  param(
    [Parameter(Mandatory = $true)]
    [string]$Repo
  )

  $json = Invoke-Gh `
    -Arguments @("repo", "view", $Repo, "--json", "nameWithOwner,visibility") `
    -FailureMessage "No se pudo consultar la visibilidad del repositorio '$Repo'."

  return ($json | ConvertFrom-Json)
}

if (-not (Get-Command gh -ErrorAction SilentlyContinue)) {
  throw "GitHub CLI 'gh' es obligatorio. Instale gh y autentique con 'gh auth login' o configure GITHUB_TOKEN."
}

Write-Host "Validando autenticacion de GitHub CLI..."
Invoke-Gh -Arguments @("auth", "status") -FailureMessage "GitHub CLI no esta autenticado o no tiene permisos suficientes."

$targetVisibility = $Visibility.ToUpperInvariant()

if ($Visibility -eq "public") {
  Write-Warning "Cambiar repositorios a PUBLIC expone codigo, historial Git, metadatos, issues/PRs publicos y logs disponibles segun la configuracion del repositorio."
} else {
  Write-Warning "Se restaurara la visibilidad PRIVATE. Verifique que no queden validaciones dependientes de la ventana publica antes de cerrar."
}
Write-Warning "Use este comando solo como ventana operativa controlada y devuelva los repositorios a PRIVATE al finalizar la validacion."

if (-not $ConfirmVisibilityChange) {
  Write-Host ""
  Write-Host "Modo previsualizacion: no se cambiara ningun repositorio."
  Write-Host "Para aplicar el cambio, repita el comando con -ConfirmVisibilityChange."
}

$results = @()

foreach ($repo in $Repos) {
  $beforeView = Get-RepositoryVisibility -Repo $repo
  $before = ([string]$beforeView.visibility).ToUpperInvariant()
  $changed = $false
  $status = "already_$($Visibility)"
  $after = $before

  if ($before -ne $targetVisibility) {
    $status = "planned"

    if ($ConfirmVisibilityChange) {
      Write-Host "Actualizando $repo de $before a $targetVisibility..."
      Invoke-Gh `
        -Arguments @("repo", "edit", $repo, "--visibility", $Visibility, "--accept-visibility-change-consequences") `
        -FailureMessage "No se pudo cambiar la visibilidad del repositorio '$repo'."

      $afterView = Get-RepositoryVisibility -Repo $repo
      $after = ([string]$afterView.visibility).ToUpperInvariant()
      $changed = ($after -eq $targetVisibility)
      $status = if ($changed) { "changed" } else { "verification_failed" }

      if ($after -ne $targetVisibility) {
        throw "La verificacion fallo para '$repo'. Esperado: $targetVisibility. Actual: $after."
      }
    }
  }

  $results += [pscustomobject]@{
    Repo = $repo
    Before = $before
    Target = $targetVisibility
    After = $after
    Changed = $changed
    Status = $status
  }
}

Write-Host ""
$results | Format-Table -AutoSize

if (-not $ConfirmVisibilityChange) {
  Write-Host ""
  Write-Host "Previsualizacion completada. No hubo cambios."
}
