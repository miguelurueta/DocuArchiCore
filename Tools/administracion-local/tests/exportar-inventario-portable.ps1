$ErrorActionPreference = 'Stop'
$raizTarea = (Get-Location).Path
$registrosTarea = @()
foreach ($archivoTarea in Get-ChildItem -LiteralPath (Join-Path $raizTarea 'Tools/administracion-local/src') -Filter *.ps1) {
    $tokensTarea = $null; $erroresTarea = $null
    $astTarea = [Management.Automation.Language.Parser]::ParseFile($archivoTarea.FullName,[ref]$tokensTarea,[ref]$erroresTarea)
    if ($erroresTarea.Count) { throw ('Sintaxis invalida: ' + $archivoTarea.Name) }
    foreach ($funcionTarea in $astTarea.FindAll({param($nodoTarea) $nodoTarea -is [Management.Automation.Language.FunctionDefinitionAst]},$true)) {
        $parametrosTarea = @()
        if ($null -ne $funcionTarea.Body.ParamBlock) { $parametrosTarea = @($funcionTarea.Body.ParamBlock.Parameters | ForEach-Object { $_.Extent.Text }) }
        $sinopsisTarea = ''
        if ($funcionTarea.Extent.Text -match '(?s)\.SYNOPSIS\s+(.+?)\s*#>') { $sinopsisTarea = $Matches[1] }
        $llamadasTarea = @($funcionTarea.Body.FindAll({param($nodoTarea) $nodoTarea -is [Management.Automation.Language.CommandAst]},$true) | ForEach-Object { $_.GetCommandName() } | Where-Object { -not [string]::IsNullOrWhiteSpace($_) } | Sort-Object -Unique)
        $registrosTarea += @{ ruta = ('Tools/administracion-local/src/' + $archivoTarea.Name); nombre = $funcionTarea.Name; linea = $funcionTarea.Extent.StartLineNumber; parametros = $parametrosTarea; retornoDeclarado = 'No anotado; resultado dinamico de PowerShell'; descripcion = $sinopsisTarea; dependencias = $llamadasTarea; sha256 = (Get-FileHash -LiteralPath $archivoTarea.FullName -Algorithm SHA256).Hash.ToLowerInvariant() }
    }
}
$destinoTarea = Join-Path $raizTarea 'Docs/Administracion/AsistenteLocal/Core/SCRUM-PENDIENTE-plantillas-portables-rbac/evidencias/inventario-powershell.json'
[IO.File]::WriteAllText($destinoTarea, (ConvertTo-Json -InputObject @($registrosTarea) -Depth 8))
Write-Output ('Inventario AST PowerShell: ' + $registrosTarea.Count + ' funciones')
