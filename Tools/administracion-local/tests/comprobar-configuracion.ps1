param([string]$Configuracion)
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot '../src/Diagnostico.ps1')
. (Join-Path $PSScriptRoot '../src/ConsultasRbac.ps1')
$config = Leer-ConfiguracionAsistente $Configuracion
ConvertTo-Json -InputObject @{ versiones = $config.provider.serverVersions; tipo = $config.provider.serverVersions.GetType().FullName; coincide = ('5.7.44' -cin $config.provider.serverVersions) } -Depth 4
