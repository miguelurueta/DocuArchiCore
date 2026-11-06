param([long]$IdEstado, [long]$IdTarea, [string]$IntencionPath)
$ErrorActionPreference = 'Stop'
$intent = Get-Content -LiteralPath $IntencionPath -Raw | ConvertFrom-Json
if ($IdEstado -le 0 -or $IdTarea -le 0 -or $intent.phase -ne 'select-owned-fixture' -or
    $intent.created.taskId -ne $IdTarea -or $intent.receivedStateId -ne $IdEstado) {
    throw 'SCRUM487_FIXTURE_INTENT_MISMATCH'
}
[void][Reflection.Assembly]::LoadFrom($env:SCRUM307_MYSQL_DATA_DLL)
$connection = New-Object MySql.Data.MySqlClient.MySqlConnection($env:SCRUM307_MYSQL_CONNECTION_STRING)
try {
    $connection.Open()
    $command = $connection.CreateCommand()
    $command.CommandText = 'UPDATE estados_tarea_workflow SET Fecha_Seleccion=Fecha_Inicio WHERE id_Estado=@estado AND Inicio_Tareas_Workflow_id_Tarea=@tarea AND Id_Usuario=137 AND Id_Actividad=91 AND ID_FLUJO_TRABAJO=22 AND ID_ACTIVIDAD_FLUJO_TRABAJO=179 AND Fecha_Seleccion IS NULL AND Fecha_Fin IS NULL AND Estado_Tarea=0 AND ESTADO_ACTIVIDA_MODULO_RAD=0'
    [void]$command.Parameters.AddWithValue('@estado', $IdEstado)
    [void]$command.Parameters.AddWithValue('@tarea', $IdTarea)
    $count = $command.ExecuteNonQuery()
    if ($count -ne 1) { throw 'SCRUM487_FIXTURE_SELECTION_NOT_EXACTLY_ONE' }
    Write-Output '{"selectedOwnedRows":1,"mode":"Explicit fixture preparation; not a selection endpoint or UI test"}'
} catch {
    throw 'SCRUM487_FIXTURE_SELECTION_FAILED_RECONCILE_BEFORE_RETRY'
} finally {
    $connection.Dispose()
}
