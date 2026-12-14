function Obtener-RepositoriosDocumentacionLocal {
    <# Resuelve checkouts del cambio sin crear worktrees ni cambiar ramas. #>
    param([string]$RepoRoot, [string]$ChangeName, [string]$IssueKey)
    $workspace = Get-OrchestratorWorkspaceRoot -RepoRoot $RepoRoot
    $entries = @(Get-SyncImpactEntries -RepoRoot $RepoRoot -ChangeName $ChangeName | Where-Object { $_.impact -eq 'yes' -and $_.impactType -eq 'implementation_required' })
    if ($entries.Count -eq 0) { throw 'DOC_LOCAL_SCOPE: faltan repositorios de implementacion en sync.md.' }
    $result = @{}
    foreach ($entry in $entries) {
        $name = [string]$entry.repo
        $root = if ($name -eq 'DocuArchiCore') { $RepoRoot } else { Resolve-RepoRootForCatalogName -WorkspaceRoot $workspace -RepoName $name }
        $branch = Invoke-GitAtRepoRoot -RepoRoot $root -CliArgs @('branch', '--show-current')
        if ($branch.Trim() -ne $ChangeName) {
            $root = Get-OrchestratedRepoWorktreePath -WorkspaceRoot $workspace -RepoName $name -ChangeName $ChangeName -IssueKey $IssueKey
            if (-not (Test-Path -LiteralPath $root)) { throw "DOC_LOCAL_CHECKOUT: falta checkout del cambio para $name." }
            $branch = Invoke-GitAtRepoRoot -RepoRoot $root -CliArgs @('branch', '--show-current')
            if ($branch.Trim() -ne $ChangeName) { throw "DOC_LOCAL_CHECKOUT: $name no corresponde a $ChangeName." }
        }
        $result[$name] = $root
    }
    # El contexto documental se declara aparte: no autoriza ramas, commits ni PRs.
    $policyPath = Join-Path $RepoRoot "openspec/changes/$ChangeName/local-documentation.json"
    if (Test-Path -LiteralPath $policyPath) {
        $policy = Get-Content -LiteralPath $policyPath -Raw -Encoding UTF8 | ConvertFrom-Json
        $declared = @(Get-SyncImpactEntries -RepoRoot $RepoRoot -ChangeName $ChangeName)
        foreach ($context in @($policy.contextRepositories | Where-Object { $null -ne $_ })) {
            $name = [string]$context.name
            if ($name -notmatch '^[\w.-]+$' -or [string]::IsNullOrWhiteSpace([string]$context.reason) -or
                [string]$context.commitSha -notmatch '^[0-9a-fA-F]{40}$') { throw 'DOC_LOCAL_CONTEXT: declarar nombre, motivo y commitSha exacto del contexto.' }
            if ($result.ContainsKey($name)) { throw "DOC_LOCAL_CONTEXT: contexto duplicado o de implementacion: $name." }
            $entry = @($declared | Where-Object { $_.repo -eq $name })
            if ($entry.Count -ne 1 -or $entry[0].impact -ne 'yes' -or $entry[0].impactType -ne 'traceability_only') {
                throw "DOC_LOCAL_CONTEXT: $name debe estar declarado como traceability_only en sync.md."
            }
            $contextRoot = Resolve-RepoRootForCatalogName -WorkspaceRoot $workspace -RepoName $name
            $head = Invoke-GitAtRepoRoot -RepoRoot $contextRoot -CliArgs @('rev-parse', 'HEAD')
            $dirty = Invoke-GitAtRepoRoot -RepoRoot $contextRoot -CliArgs @('status', '--porcelain')
            if ($head.Trim() -ne [string]$context.commitSha -or -not [string]::IsNullOrWhiteSpace($dirty)) {
                throw "DOC_LOCAL_CONTEXT: $name no coincide con el commit limpio declarado; revisar antes de validar."
            }
            $result[$name] = $contextRoot
        }
    }
    return $result
}

function Invocar-ValidadorDocumentacionLocal {
    <# Ejecuta solo validacion local y devuelve el reporte; nunca instala dependencias ni llama a CI. #>
    param([string]$RepoRoot, [string]$ConfigPath, [hashtable]$RepoMap = @{})
    $runner = Join-Path $RepoRoot 'Tools/documentation-tests/validate-local.mjs'
    if (-not (Test-Path -LiteralPath $runner)) { throw 'DOC_LOCAL_RUNNER: falta Tools/documentation-tests/validate-local.mjs.' }
    $mapPath = [IO.Path]::GetTempFileName()
    try {
        [IO.File]::WriteAllText($mapPath, ($RepoMap | ConvertTo-Json -Depth 8), (New-Object Text.UTF8Encoding($false)))
        $output = & node $runner --config $ConfigPath --repo-map $mapPath 2>&1
        $exitCode = $LASTEXITCODE
        try { $report = ($output -join "`n") | ConvertFrom-Json }
        catch { throw 'DOC_LOCAL_REPORT: el validador no devolvio JSON valido; revisar runner/dependencias locales.' }
        if ($exitCode -ne 0 -or $report.status -ne 'passed') { throw ('DOC_LOCAL_FAILED: ' + (@($report.findings) -join ' ')) }
        return $report
    }
    finally { Remove-Item -LiteralPath $mapPath -Force -ErrorAction SilentlyContinue }
}

function Test-DocumentacionLocalCambio {
    <# Exige evidencia local vigente para cambios que adoptan la politica; las exclusiones no ocultan codigo productivo. #>
    param([string]$RepoRoot, [string]$ChangeName, [string]$IssueKey)
    try {
        $changeRoot = Join-Path $RepoRoot "openspec/changes/$ChangeName"
        $designPath = Join-Path $changeRoot 'design.md'
        if (-not (Test-Path -LiteralPath $designPath) -or (Get-Content -LiteralPath $designPath -Raw) -notmatch 'documentation-local-policy:\s*v1') { return }
        $requiresRadiography = (Get-Content -LiteralPath $designPath -Raw) -match 'documentation-radiography-policy:\s*v1'
        $policyPath = Join-Path $changeRoot 'local-documentation.json'
        if (-not (Test-Path -LiteralPath $policyPath)) { throw 'DOC_LOCAL_POLICY_REQUIRED: crear local-documentation.json del cambio con scopes documentales o notApplicable de tooling/contexto justificado.' }
        $policy = Get-Content -LiteralPath $policyPath -Raw -Encoding UTF8 | ConvertFrom-Json
        if ($policy.schemaVersion -ne 1) { throw 'DOC_LOCAL_POLICY: schemaVersion debe ser 1.' }
        $scopes = @($policy.scopes | Where-Object { -not [string]::IsNullOrWhiteSpace([string]$_) })
        $repoMap = Obtener-RepositoriosDocumentacionLocal -RepoRoot $RepoRoot -ChangeName $ChangeName -IssueKey $IssueKey
        $changes = @{}
        foreach ($name in $repoMap.Keys) {
            $root = $repoMap[$name]
            $config = Get-ToolConfig
            Push-Location $root
            try { $baseRef = Get-OrchestratedRepoBaseRef -BaseBranch ([string]$config.gitBaseBranch) -ExcludeBranch $ChangeName }
            finally { Pop-Location }
            $base = Invoke-GitAtRepoRoot -RepoRoot $root -CliArgs @('merge-base', $baseRef, 'HEAD')
            $diff = Invoke-GitAtRepoRoot -RepoRoot $root -CliArgs @('-c', 'core.quotepath=false', 'diff', '--name-only', '--no-renames', $base.Trim(), '--')
            $untracked = Invoke-GitAtRepoRoot -RepoRoot $root -CliArgs @('-c', 'core.quotepath=false', 'ls-files', '--others', '--exclude-standard')
            $changes[$name] = @((($diff + "`n" + $untracked) -split "`r?`n") | Where-Object { $_ } | Select-Object -Unique)
        }
        if ($null -ne $policy.notApplicable) {
            if ($scopes.Count -gt 0 -or $policy.notApplicable.kind -notin @('tooling','context') -or [string]::IsNullOrWhiteSpace([string]$policy.notApplicable.reason)) { throw 'DOC_LOCAL_NOT_APPLICABLE: declarar tooling/context con motivo y sin scopes.' }
            foreach ($name in $changes.Keys) {
                foreach ($file in $changes[$name]) {
                    if ($file -match '\.(cs|ts|tsx|js|jsx)$' -and $file -notmatch '(?i)(^|/)(tools|tests?|bin|obj)/|\.(g|generated|designer)\.cs$') {
                        throw "DOC_LOCAL_NOT_APPLICABLE: $name/${file}: hay codigo productivo; declarar scopes." }
                    if ($file -match '^Docs/' -and $file -notmatch '^Docs/Architecture/Core/') { throw "DOC_LOCAL_NOT_APPLICABLE: ${file}: hay documentacion de modulo; declarar scopes." }
                }
            }
            return
        }
        if ($scopes.Count -eq 0) { throw 'DOC_LOCAL_SCOPE: scopes no puede estar vacio.' }
        $coverage = @{}
        foreach ($relative in $scopes) {
            if ([IO.Path]::IsPathRooted([string]$relative)) { throw 'DOC_LOCAL_SCOPE: usar rutas relativas al coordinador.' }
            $configPath = [IO.Path]::GetFullPath((Join-Path $RepoRoot ([string]$relative)))
            if (-not $configPath.StartsWith([IO.Path]::GetFullPath($RepoRoot).TrimEnd('\') + '\', [StringComparison]::OrdinalIgnoreCase) -or -not (Test-Path -LiteralPath $configPath)) { throw "DOC_LOCAL_SCOPE: contrato ausente/fuera del coordinador: $relative" }
            $local = Get-Content -LiteralPath $configPath -Raw -Encoding UTF8 | ConvertFrom-Json
            if ($requiresRadiography -and $local.qualityPolicy -ne 'radiografia-v1') { throw "DOC_QUALITY_POLICY_REQUIRED: ${relative}: declarar qualityPolicy radiografia-v1; corregir secuencias por API, miembros, frontera HTTP y evidencia visual antes de publicar." }
            foreach ($repo in @($local.repositories)) {
                if (-not $repoMap.ContainsKey([string]$repo.name)) { throw "DOC_LOCAL_SCOPE: $($repo.name): repositorio fuera del impacto declarado." }
                if (-not $coverage.ContainsKey([string]$repo.name)) { $coverage[[string]$repo.name] = @() }
                $coverage[[string]$repo.name] += @($repo.include) + @($repo.exclude | Where-Object { $null -ne $_ } | ForEach-Object { if (-not $_.reason) { throw 'DOC_LOCAL_SCOPE: exclusion sin motivo.' }; $_.path })
            }
            Invocar-ValidadorDocumentacionLocal -RepoRoot $RepoRoot -ConfigPath $configPath -RepoMap $repoMap | Out-Null
        }
        foreach ($name in $changes.Keys) {
            foreach ($file in $changes[$name]) {
                if ($file -notmatch '\.cs$' -or $file -match '(?i)(^|/)(tools|tests?|bin|obj)/|\.(g|generated|designer)\.cs$') { continue }
                $covered = @($coverage[$name] | Where-Object { $prefix = ([string]$_).Replace('\','/').TrimEnd('/'); $file -eq $prefix -or $file.StartsWith($prefix + '/', [StringComparison]::OrdinalIgnoreCase) }).Count -gt 0
                if (-not $covered) { throw "DOC_LOCAL_COVERAGE: $name/${file}: cambio productivo fuera del alcance documental/exclusiones justificadas." }
            }
        }
    }
    catch { $_.Exception.Message }
}
