param([string]$Antes = '', [string]$Evidencia = '')
$ErrorActionPreference = 'Stop'
$taskRepo = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../../..'))
$taskTestsRoot = Join-Path $taskRepo 'Tools/administracion-local/tests'

# Reutiliza solo la preparacion sintetica del fixture; no ejecuta sus casos ni accede a BD.
$taskFixture = [IO.File]::ReadAllText((Join-Path $taskTestsRoot 'plantillas-componentes.ps1'))
$taskPrelude = $taskFixture.Substring(0, $taskFixture.IndexOf("Probar-Caso 'catalogo-valida"))
Invoke-Expression ($taskPrelude.Replace('$PSScriptRoot', '$taskTestsRoot'))
$taskAst = [Management.Automation.Language.Parser]::ParseFile((Join-Path $taskTestsRoot 'perfiles-componentes.ps1'), [ref]$null, [ref]$null)
foreach ($taskFunction in $taskAst.FindAll({ param($n) $n -is [Management.Automation.Language.FunctionDefinitionAst] -and $n.Name -in @('Nuevo-FixturePerfil','Solicitud-PerfilQa') }, $true)) {
    Invoke-Expression $taskFunction.Extent.Text
}

$taskCases = New-Object Collections.ArrayList
function Registrar-ModeloAuditoria {
    param([string]$Nombre, $Modelo, $Snapshot)
    [void]$taskCases.Add(@{nombre=$Nombre;plan=@{id=('a'*32);revision=1;fingerprint=('b'*64);snapshot=$Snapshot;model=$Modelo}})
}
Registrar-ModeloAuditoria 'plantilla-sin-perfil' (Modelo) $script:snapshotPrueba
$taskDefinition = Copiar $base
$taskDefinition.perfiles = @(@{modo='definir';codigo='QA_AUDITORIA';nombre='QA auditoria';descripcion='Fixture';permisos=@('ADM_MENU_VER')})
Registrar-ModeloAuditoria 'plantilla-con-perfil' (Modelo $solicitud (Normalizar-PlantillaRbac $taskDefinition)) $script:snapshotPrueba
$taskRequest = Copiar $solicitud
$taskRequest.asignacion = @{perfilCodigo='QA_AUDITORIA';usuarioGestionId=202;reactivar=$false}
Registrar-ModeloAuditoria 'plantilla-con-asignacion' (Modelo $taskRequest (Normalizar-PlantillaRbac $taskDefinition)) $script:snapshotPrueba

$taskActor = @{usuarioGestionId=202;operadorGestionId=101;motivo='Auditoria sintetica';reactivar=$false}
Registrar-ModeloAuditoria 'ocr-completo' (Crear-ModeloPlanRbac @{connectionId='fixture';recorrido='ocr-completo';actor=$taskActor} $script:snapshotPrueba) $script:snapshotPrueba
$taskRequest = @{connectionId='fixture';recorrido='nuevo-menu';actor=$taskActor;menu=@{nombre='QA auditoria';valueNode='ADM-QA-AUDITORIA';tipo='contenedor';padreValueNode='ADM-PR-00';ruta='';icono='fa-solid fa-gears';orden=30};permiso=@{origen='nuevo';codigo='ADM_QA_AUDITORIA'};perfil=@{origen='nuevo';codigo='QA_AUDITORIA';nombre='QA auditoria'}}
Registrar-ModeloAuditoria 'nuevo-menu' (Crear-ModeloPlanRbac $taskRequest $script:snapshotPrueba) $script:snapshotPrueba
$taskSnapshot = Copiar $script:snapshotPrueba
$taskSnapshot.tables.adm_perfil = @(@{id_perfil=41;codigo='QA_EXISTENTE';nombre='Existente';descripcion='Fixture';activo=1})
Registrar-ModeloAuditoria 'asignar-perfil' (Crear-ModeloPlanRbac @{connectionId='fixture';recorrido='asignar-perfil';actor=$taskActor;perfil=@{origen='existente';codigo='QA_EXISTENTE'}} $taskSnapshot) $taskSnapshot
foreach ($taskOperation in @('vacio','agregar','quitar','reactivar')) {
    $taskSnapshot = Nuevo-FixturePerfil
    $taskRequest = Solicitud-PerfilQa
    switch ($taskOperation) {
        'vacio' {$taskRequest.operacion='crear';$taskRequest.perfil=@{codigo='QA_NUEVO';nombre='Nuevo';descripcion='Fixture'};$taskRequest.cambios=@()}
        'agregar' {$taskSnapshot.tables.adm_perfil_permiso=@($taskSnapshot.tables.adm_perfil_permiso|Where-Object {$_.id_perfil -ne 1 -or $_.id_permiso -ne 10});$taskRequest=Solicitud-PerfilQa 'agregar' 'ADM_QA_CONSULTA' 'ausente'}
        'reactivar' {$taskRequest=Solicitud-PerfilQa 'reactivar' 'ADM_QA_OPERAR' 'inactivo'}
    }
    Registrar-ModeloAuditoria ('perfil-'+$taskOperation) (Crear-ModeloPerfilIndependiente $taskRequest $taskSnapshot 'auditoria') $taskSnapshot
}

$taskOutput = Join-Path $taskRepo '.tmp/medicion-sql-compacto'
[void][IO.Directory]::CreateDirectory($taskOutput)
$taskResults = foreach ($taskCase in $taskCases) {
    $taskPlan = $taskCase.plan
    $taskColumns = @($taskPlan.snapshot.schema.columnas)
    if ($taskPlan.snapshot.Contains('auditoria')) { $taskColumns += @($taskPlan.snapshot.auditoria.schema.columnas) }
    foreach ($taskColumn in $taskColumns) {
        if (-not $taskColumn.Contains('COLUMN_TYPE')) { $taskColumn.COLUMN_TYPE = 'varchar(1000)' }
        if (-not $taskColumn.Contains('IS_NULLABLE')) { $taskColumn.IS_NULLABLE = 'YES' }
    }
    $taskSqls = [ordered]@{'00-prevalidacion.sql'=(Crear-SqlPrevalidacionRbac $taskPlan);'02-ensayo.sql'=(Crear-SqlEnsayoRbac $taskPlan);'02-aplicacion.sql'=(Crear-SqlAplicacionRbac $taskPlan);'03-verificacion.sql'=(Crear-SqlVerificacionRbac $taskPlan)}
    $taskDir = Join-Path $taskOutput $taskCase.nombre
    [void][IO.Directory]::CreateDirectory($taskDir)
    foreach ($taskName in $taskSqls.Keys) {
        $taskSql = $taskSqls[$taskName]
        [IO.File]::WriteAllText((Join-Path $taskDir $taskName), $taskSql, [Text.UTF8Encoding]::new($false))
        $taskStatements = @($taskSql -split '\r?\n' | Where-Object {$_ -notmatch '^\s*--'}) -join "`n"
        $taskDefined = @([regex]::Matches($taskStatements,'(?im)^SET\s+(@[A-Za-z_][A-Za-z0-9_]*)\s*:?=')|ForEach-Object {$_.Groups[1].Value}|Sort-Object -Unique)
        $taskReferenced = @([regex]::Matches($taskStatements,'(?<!@)@[A-Za-z_][A-Za-z0-9_]*')|ForEach-Object {$_.Value}|Sort-Object -Unique)
        [pscustomobject]@{caso=$taskCase.nombre;archivo=$taskName;bytes=[Text.Encoding]::UTF8.GetByteCount($taskSql);lineas=($taskSql -split "`n").Count;iniciaTransaccion=[regex]::IsMatch($taskStatements,'(?m)^START TRANSACTION;');commit=[regex]::IsMatch($taskStatements,'(?m)^COMMIT;');rollback=[regex]::IsMatch($taskStatements,'(?m)^ROLLBACK;');variablesSinDeclaracion=@($taskReferenced|Where-Object {$_ -notin $taskDefined});consumeEstadoPrevio=($taskName -like '02-*' -and $taskSql.Contains('@asistente_plan_validado'));consultaDestinatario=$taskSql.Contains('WHERE up.id_Remit_Dest_Int=@usuario_destinatario_id');inserts=[regex]::Matches($taskStatements,'(?m)^INSERT INTO ').Count;updates=[regex]::Matches($taskStatements,'(?m)^UPDATE ').Count}
    }
}
$taskReport = @{fechaUtc=[DateTime]::UtcNow.ToString('o');alcance='Generadores actuales ejecutados con 10 modelos sinteticos, sin conexion ni ejecucion SQL; no modifica codigo o evidencias previas.';fuentes=@(Get-ChildItem -LiteralPath (Join-Path $taskRepo 'Tools/administracion-local/src') -Filter '*.ps1' -File|ForEach-Object {@{nombre=$_.Name;sha256=(Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash.ToLowerInvariant()}});resultados=@($taskResults)}
[IO.File]::WriteAllText((Join-Path $taskOutput 'inventario.json'), ($taskReport|ConvertTo-Json -Depth 8), [Text.UTF8Encoding]::new($false))
$taskResults | Group-Object archivo | ForEach-Object {[pscustomobject]@{archivo=$_.Name;casos=$_.Count;iniciaTransaccion=@($_.Group|Where-Object iniciaTransaccion).Count;commit=@($_.Group|Where-Object commit).Count;rollback=@($_.Group|Where-Object rollback).Count;consumeEstadoPrevio=@($_.Group|Where-Object consumeEstadoPrevio).Count;consultaDestinatario=@($_.Group|Where-Object consultaDestinatario).Count}}
Write-Output ('Inventario: '+(Join-Path $taskOutput 'inventario.json'))
if ($Antes) {
    $taskBeforeReport = [IO.File]::ReadAllText([IO.Path]::GetFullPath($Antes)) | ConvertFrom-Json
    $taskComparisons = foreach ($taskResult in $taskResults) {
        $taskOriginal = @($taskBeforeReport.resultados | Where-Object { $_.caso -eq $taskResult.caso -and $_.archivo -eq $taskResult.archivo })
        if ($taskOriginal.Count -ne 1) { throw ('Falta referencia anterior: '+$taskResult.caso+'/'+$taskResult.archivo) }
        $taskOriginal = $taskOriginal[0]
        if ($taskResult.archivo -eq '03-verificacion.sql') {
            if ($taskResult.bytes -ne $taskOriginal.bytes) { throw 'La compactacion no debe modificar03' }
        } elseif ($taskResult.bytes -gt $taskOriginal.bytes * 0.5 -or $taskResult.lineas -gt $taskOriginal.lineas * 0.35) {
            throw ('Reduccion insuficiente: '+$taskResult.caso+'/'+$taskResult.archivo)
        }
        if ($taskResult.consumeEstadoPrevio -or $taskResult.variablesSinDeclaracion.Count) { throw 'Dependencia de otro archivo detectada' }
        [pscustomobject]@{nombre=($taskResult.caso+'/'+$taskResult.archivo);resultado='passed';caso=$taskResult.caso;archivo=$taskResult.archivo;antesBytes=$taskOriginal.bytes;despuesBytes=$taskResult.bytes;antesLineas=$taskOriginal.lineas;despuesLineas=$taskResult.lineas;reduccionBytesPorcentaje=[Math]::Round(100*(1-$taskResult.bytes/$taskOriginal.bytes),1);reduccionLineasPorcentaje=[Math]::Round(100*(1-$taskResult.lineas/$taskOriginal.lineas),1)}
    }
    $taskComparisonReport = @{resultado='passed';fechaUtc=[DateTime]::UtcNow.ToString('o');alcance='40 salidas de los mismos 10 modelos sinteticos: medida de generacion, sin ejecutar SQL. Al menos50% menos bytes y65% menos lineas en00/02;03 intacto.';casos=@($taskComparisons);fuentesAntes=$taskBeforeReport.fuentes;fuentesDespues=$taskReport.fuentes;sha256ReferenciaAntes=(Get-FileHash -LiteralPath $Antes -Algorithm SHA256).Hash.ToLowerInvariant()}
    if (-not $Evidencia) { throw 'Indicar ruta de evidencia para conservar la comparacion' }
    $taskEvidenceFull = [IO.Path]::GetFullPath($Evidencia)
    [void][IO.Directory]::CreateDirectory((Split-Path -Parent $taskEvidenceFull))
    [IO.File]::WriteAllText($taskEvidenceFull,($taskComparisonReport | ConvertTo-Json -Depth 8),[Text.UTF8Encoding]::new($false))
    Write-Output ('Comparacion: '+$taskComparisons.Count+' salidas PASS')
}
