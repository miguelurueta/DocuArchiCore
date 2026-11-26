param(
    [string]$CoreRoot=(Get-Location).Path,
    [string]$CompiledDirectory
)
$ErrorActionPreference='Stop'
$CoreRoot=(Resolve-Path -LiteralPath $CoreRoot).Path
$workspace=[IO.Path]::GetFullPath((Join-Path $CoreRoot '..'))
if(-not $CompiledDirectory){$CompiledDirectory=Join-Path $workspace 'DocuArchi.Api/bin/Debug/net10.0'}
if(-not [IO.Path]::IsPathRooted($CompiledDirectory)){$CompiledDirectory=Join-Path $CoreRoot $CompiledDirectory}
$CompiledDirectory=(Resolve-Path -LiteralPath $CompiledDirectory).Path
foreach($name in @('MiApp.DTOs.dll','MiApp.Models.dll','MiApp.Repository.dll','MiApp.Services.dll','DocuArchi.Api.dll')){
    if(-not (Test-Path -LiteralPath (Join-Path $CompiledDirectory $name))){throw "Compilar primero los proyectos; falta $name"}
}
$frameworkBase=Join-Path (Split-Path (Get-Command dotnet.exe).Source -Parent) 'shared/Microsoft.AspNetCore.App'
$framework=Get-ChildItem -LiteralPath $frameworkBase -Directory | Where-Object {$_.Name -match '^10\.0\.\d+$'} | Sort-Object {[version]$_.Name} -Descending | Select-Object -First 1
if(-not $framework){throw 'Se requieren metadatos locales de ASP.NET Core 10; no se descargan automáticamente.'}
$libraries=@(Get-ChildItem -LiteralPath $framework.FullName -Filter '*.dll')+@(Get-ChildItem -LiteralPath $CompiledDirectory -Filter '*.dll' | Where-Object {$_.Name -match '^(MiApp\.|DocuArchi\.Api|DocuArchiCore\.Abstractions|Dapper\.|MySql\.Data)'})
$unique=@{}
foreach($library in $libraries){$unique[$library.Name]=$library.FullName}
foreach($repo in @('MiApp.Models','MiApp.DTOs','MiApp.Repository','MiApp.Services','DocuArchi.Api')){
    $repoRoot=[IO.Path]::GetFullPath((Join-Path $workspace $repo))
    $destination=[IO.Path]::GetFullPath((Join-Path $repoRoot 'obj/scrum503-doc-references'))
    if(-not $destination.StartsWith($repoRoot+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Destino de metadatos fuera del repositorio'}
    [IO.Directory]::CreateDirectory($destination) | Out-Null
    foreach($name in $unique.Keys){Copy-Item -LiteralPath $unique[$name] -Destination (Join-Path $destination $name) -Force}
}
Write-Output "Referencias locales preparadas: $($unique.Count) DLL por repositorio. No se ejecutaron aplicaciones ni se copiaron configuraciones."
