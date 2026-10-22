# Batch the existing read-only helper in one process; no additional SQL client or source writes.
$ErrorActionPreference='Stop'
try {
    $queries=ConvertFrom-Json -InputObject ([Console]::In.ReadToEnd())
    $results=@()
    $queryIndex=0
    foreach($sql in $queries){
        $phase='guard'
        if($sql -notmatch '^\s*(SELECT|SHOW CREATE TABLE)\s' -or $sql.Contains(';')){throw 'READ_ONLY_REQUIRED'}
        $previousOutput=[Console]::Out
        $capture=[IO.StringWriter]::new()
        try {
            $phase='capture'
            [Console]::SetOut($capture)
            $phase='query'
            & (Join-Path $PSScriptRoot 'mysqlQuery.ps1') -Sql $sql -OutputFormat JsonHex
        } finally { [Console]::SetOut($previousOutput) }
        $hexRows=@($capture.ToString() -split '\r?\n' | Where-Object {$_})
        $capture.Dispose()
        $rows=@(foreach($hex in $hexRows){
            $phase='hex'
            $bytes=New-Object byte[] ($hex.Length/2)
            for($index=0;$index -lt $bytes.Length;$index++){$bytes[$index]=[Convert]::ToByte($hex.Substring($index*2,2),16)}
            $phase='json'
            [Text.Encoding]::UTF8.GetString($bytes) | ConvertFrom-Json
        })
        $results+=,@{rows=$rows}
        $queryIndex++
    }
    ConvertTo-Json -InputObject @($results) -Compress -Depth 12
} catch { [Console]::Error.WriteLine(('SCRUM426_READ_ONLY_BATCH_FAILED query={0} type={1} phase={2} inner={3}' -f $queryIndex,$_.Exception.GetType().Name,$phase,$_.Exception.InnerException.GetType().Name));exit 1 }
