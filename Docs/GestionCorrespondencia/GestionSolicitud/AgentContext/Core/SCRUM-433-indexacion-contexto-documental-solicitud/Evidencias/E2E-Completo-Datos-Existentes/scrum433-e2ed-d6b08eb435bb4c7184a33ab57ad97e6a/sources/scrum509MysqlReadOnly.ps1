$ErrorActionPreference='Stop'
$request=ConvertFrom-Json -InputObject ([Console]::In.ReadToEnd())
Add-Type -Path (Join-Path $env:USERPROFILE '.nuget/packages/mysql.data/6.9.12/lib/net45/MySql.Data.dll')
$builder=New-Object MySql.Data.MySqlClient.MySqlConnectionStringBuilder($env:SCRUM509_MYSQL_ADMIN_CONNECTION)
if($builder.Server -notin @('localhost','127.0.0.1') -or $builder.Database -cne 'docuarchi' -or $builder.Port -ne 3306){throw 'LOCAL_DOCUARCHI_3306_REQUIRED'}
$builder.Pooling=$false
$builder.AllowUserVariables=$false
$connection=New-Object MySql.Data.MySqlClient.MySqlConnection($builder.ConnectionString)
$results=New-Object 'System.Collections.Generic.List[object]'
try{
 $connection.Open()
 foreach($sql in $request.statements){
  if([string]$sql -notmatch '^SELECT\s' -or [string]$sql -match ';|\bINTO\b|\bOUTFILE\b|\bDUMPFILE\b|\bSLEEP\s*\(|\bBENCHMARK\s*\('){throw 'READ_ONLY_SELECT_REQUIRED'}
  $command=$connection.CreateCommand()
  try{
   $command.CommandText=[string]$sql;$command.CommandTimeout=30
   $reader=$command.ExecuteReader();$rows=New-Object 'System.Collections.Generic.List[object]'
   try{
    while($reader.Read()){
     $row=[ordered]@{}
     for($column=0;$column -lt $reader.FieldCount;$column++){
      $value=$reader.GetValue($column)
      if($value -is [DBNull]){$value=$null}elseif($value -is [DateTime]){$value=$value.ToString('yyyy-MM-dd HH:mm:ss.ffffff')}
      $row[$reader.GetName($column)]=$value
     }
     $rows.Add([pscustomobject]$row)
    }
   }finally{$reader.Dispose()}
   $results.Add([pscustomobject]@{sql=[string]$sql;rows=@($rows.ToArray())})
  }finally{$command.Dispose()}
 }
 [Console]::Out.WriteLine((ConvertTo-Json -InputObject @($results.ToArray()) -Depth 25 -Compress))
}finally{$connection.Dispose()}
