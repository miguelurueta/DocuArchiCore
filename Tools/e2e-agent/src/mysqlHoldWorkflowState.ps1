param([long]$TaskId,[long]$StateId)
$ErrorActionPreference='Stop'
if($TaskId -le 0 -or $StateId -le 0){throw 'Positive disposable task/state IDs required.'}
$dllPath=$env:SCRUM307_MYSQL_DATA_DLL
if([string]::IsNullOrWhiteSpace($dllPath)){
  $nugetRoot=Join-Path $env:USERPROFILE '.nuget\packages\mysql.data'
  if(Test-Path -LiteralPath $nugetRoot){
    $dllPath=Get-ChildItem -LiteralPath $nugetRoot -Recurse -Filter MySql.Data.dll |
    Where-Object { $_.FullName -match '\\6\.9\.12\\lib\\net45\\' -or $_.FullName -match '\\6\.9\.12\\lib\\net40\\' -or $_.FullName -match '\\lib\\net48\\' } |
      Sort-Object FullName | Select-Object -First 1 -ExpandProperty FullName
  }
  if([string]::IsNullOrWhiteSpace($dllPath)){
    $repoRoot=Resolve-Path (Join-Path $PSScriptRoot '..\..\..')
    $dllPath=Join-Path $repoRoot '..\DocuArchi.Api\bin\Debug\net10.0\MySql.Data.dll'
  }
}
Add-Type -Path $dllPath -ErrorAction Stop
$connection=[MySql.Data.MySqlClient.MySqlConnection]::new($env:SCRUM307_MYSQL_CONNECTION_STRING)
$transaction=$null
try {
  $connection.Open()
  $transaction=$connection.BeginTransaction()
  $command=$connection.CreateCommand()
  $command.Transaction=$transaction
  $command.CommandText='SELECT id_Estado FROM estados_tarea_workflow WHERE id_Estado=@state AND Inicio_Tareas_Workflow_id_Tarea=@task FOR UPDATE'
  [void]$command.Parameters.AddWithValue('@state',$StateId)
  [void]$command.Parameters.AddWithValue('@task',$TaskId)
  if([long]$command.ExecuteScalar() -ne $StateId){throw 'Disposable state not found.'}
  $command.Parameters.Clear()
  $command.CommandText='SELECT CONNECTION_ID()'
  [Console]::Out.WriteLine("LOCK_ACQUIRED:$($command.ExecuteScalar())")
  [Console]::Out.Flush()
  # EOF also releases the lock if the parent exits. No shared tables are locked.
  [void][Console]::In.ReadLine()
} finally {
  if($transaction){$transaction.Rollback();$transaction.Dispose()}
  $connection.Dispose()
}
