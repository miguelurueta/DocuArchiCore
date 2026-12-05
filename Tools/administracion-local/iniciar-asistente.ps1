<# .SYNOPSIS Inicia el asistente independiente sin cargar proyectos, configuracion ni binarios de la API. #>
[CmdletBinding()]
param(
    [string]$Configuracion = '',
    [ValidateRange(1024,65535)][int]$Puerto = 8766,
    [string]$Salida = (Join-Path $env:LOCALAPPDATA 'DocuArchi/AsistenteLocal/paquetes'),
    [switch]$AbrirNavegador,
    [switch]$SoloDoctor
)
$ErrorActionPreference = 'Stop'
if ([string]::IsNullOrWhiteSpace($Configuracion)) { $Configuracion = Join-Path $PSScriptRoot 'config/conexiones.local.json' }
foreach ($modulo in @('Diagnostico','ConsultasRbac','PlanRbac','PlantillasRbac','DesplieguesRbac','PaquetesSql','InformesHtml','ServidorLocal')) { . (Join-Path $PSScriptRoot ('src/' + $modulo + '.ps1')) }
$config = Leer-ConfiguracionAsistente $Configuracion
$proveedorError = $null
try { $doctor = Comprobar-ProveedorAsistente $config }
catch { $proveedorError = $_.Exception; $doctor = @{ aprobado = $false; codigo = 'PROVIDER_REQUIRED'; mensaje = 'Proveedor no aprobado o incompatible. No se habilitan lecturas.' } }
if ($SoloDoctor) { Convertir-AJsonAsistente $doctor; if ($null -ne $proveedorError) { exit 1 }; exit 0 }
$raiz = [IO.Path]::GetFullPath($Salida)
if ($raiz.StartsWith('\\') -or $raiz -match '(?i)\\(wwwroot|inetpub)\\') { throw 'La salida debe ser una carpeta local privada.' }
$marca = Join-Path $raiz '.asistente-local'
if ([IO.Directory]::Exists($raiz) -and -not [IO.File]::Exists($marca) -and @(Get-ChildItem -LiteralPath $raiz -Force).Count -gt 0) { throw 'Elija una carpeta dedicada vacia para los paquetes.' }
[void][IO.Directory]::CreateDirectory($raiz)
$identidad = [Security.Principal.WindowsIdentity]::GetCurrent().User
$acl = New-Object Security.AccessControl.DirectorySecurity
$acl.SetOwner($identidad); $acl.SetAccessRuleProtection($true, $false)
$regla = New-Object Security.AccessControl.FileSystemAccessRule($identidad, 'FullControl', 'ContainerInherit,ObjectInherit', 'None', 'Allow')
$acl.AddAccessRule($regla); [IO.Directory]::SetAccessControl($raiz, $acl)
[IO.File]::WriteAllText($marca, 'DocuArchi Asistente Local')
$estado = @{ config = $config; providerError = $proveedorError; doctor = $doctor; authority = '127.0.0.1:' + $Puerto; origin = 'http://127.0.0.1:' + $Puerto; bootstrap = (Obtener-SecretoAsistente); bootstrapUsed = $false; bootstrapExpires = [DateTime]::UtcNow.AddSeconds(120); sessions = @{}; plans = @{}; packages = @{}; outputRoot = $raiz; htmlPath = (Join-Path $PSScriptRoot 'asistente.html'); logPath = (Join-Path $raiz 'operaciones.jsonl'); openBrowser = [bool]$AbrirNavegador }
Iniciar-ServidorAsistente $estado
