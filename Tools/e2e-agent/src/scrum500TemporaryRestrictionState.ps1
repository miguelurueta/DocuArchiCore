param([Parameter(Mandatory=$true)][ValidateSet('close','open','sign','unsign')][string]$Action)
$ErrorActionPreference='Stop'
$connection=$null
$transaction=$null
$commitAttempted=$false
try {
    Add-Type -Path (Join-Path $env:USERPROFILE '.nuget/packages/mysql.data/6.9.12/lib/net45/MySql.Data.dll')
    $connection=[MySql.Data.MySqlClient.MySqlConnection]::new($env:SCRUM500_TEMP_STATE_CONNECTION)
    $connection.Open()
    $transaction=$connection.BeginTransaction()
    function Read-States {
        $command=$connection.CreateCommand()
        $command.Transaction=$transaction
        $command.CommandTimeout=30
        $command.CommandText="SELECT d.ESTADO_FIRMA_DIGITAL AS DF,i.ESTADO_FIRMA_DIGITAL AS IFIR,e.ESTADO_EXPEDIENTE AS ES FROM Contabil d INNER JOIN registro_producion_documental i ON i.ID_REGISTRO_PRODUCION_DOCUMENTAL=d.ID_INVENTARIO_DOCUMENTAL AND i.ID_DOCUMENTO_DOCUARCHI_ALMACEN=d.ID AND LOWER(i.NOMBRE_GABINETE)='contabil' INNER JOIN expediente_archivo e ON e.ID_EXPEDIENTE=i.EXPEDIENTE_ARCHIVO_ID_EXPEDIENTE WHERE d.ID=19263 AND d.ENLASE='2600496700167' AND i.ID_REGISTRO_PRODUCION_DOCUMENTAL=26393 AND d.ID_EXPEDIENTE=575 AND e.ID_EXPEDIENTE=575 AND e.estado_expediente_electronico=2 AND d.ID_TIPODOCUMENTO=44 AND i.ID_TIPO_DOCUMENTO=44 FOR UPDATE"
        $reader=$command.ExecuteReader()
        try {
            if(-not $reader.Read()){throw 'TEMP_STATE_IDENTITY_NOT_FOUND'}
            $value=[ordered]@{documentSignature=[int]$reader['DF'];inventorySignature=[int]$reader['IFIR'];expedienteState=[int]$reader['ES']}
            if($reader.Read()){throw 'TEMP_STATE_IDENTITY_NOT_UNIQUE'}
            return $value
        } finally {$reader.Dispose();$command.Dispose()}
    }
    $engines=$connection.CreateCommand();$engines.Transaction=$transaction
    $engines.CommandText="SELECT COUNT(*) FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND LOWER(TABLE_NAME) IN ('contabil','registro_producion_documental','expediente_archivo') AND ENGINE='InnoDB'"
    if([int]$engines.ExecuteScalar() -ne 3){throw 'TEMP_STATE_TABLES_NOT_TRANSACTIONAL'}
    $engines.Dispose()
    $before=Read-States
    $expectedExp=if($Action -eq 'open'){2}else{1}
    $expectedSig=if($Action -eq 'unsign'){1}else{0}
    if($before.expedienteState -ne $expectedExp -or $before.documentSignature -ne $expectedSig -or $before.inventorySignature -ne $expectedSig){throw 'TEMP_STATE_PRECONDITION_CHANGED'}
    $signatures=$connection.CreateCommand();$signatures.Transaction=$transaction
    $signatures.CommandText="SELECT (SELECT COUNT(*) FROM ra_cert_registro_certificado_archivo WHERE registro_producion_documental_ID_REGISTRO=26393 OR (id_archivo=19263 AND LOWER(nombre_gabinete)='contabil'))+(SELECT COUNT(*) FROM ra_ver_version_documento WHERE ID=19263 AND LOWER(nombre_gabinete)='contabil')"
    if([int]$signatures.ExecuteScalar() -ne 0){throw 'TEMP_STATE_REAL_SIGNATURE_OR_VERSION_APPEARED'}
    $signatures.Dispose()
    $statements=@()
    if($Action -in @('close','open')) {
        $newState=if($Action -eq 'close'){2}else{1}
        $statements+=@{sql='UPDATE expediente_archivo SET ESTADO_EXPEDIENTE=@next WHERE ID_EXPEDIENTE=575 AND ESTADO_EXPEDIENTE=@previous';next=$newState;previous=$expectedExp}
    } else {
        $newState=if($Action -eq 'sign'){1}else{0}
        $statements+=@{sql="UPDATE Contabil SET ESTADO_FIRMA_DIGITAL=@next WHERE ID=19263 AND ENLASE='2600496700167' AND ID_INVENTARIO_DOCUMENTAL=26393 AND ESTADO_FIRMA_DIGITAL=@previous";next=$newState;previous=$expectedSig}
        $statements+=@{sql="UPDATE registro_producion_documental SET ESTADO_FIRMA_DIGITAL=@next WHERE ID_REGISTRO_PRODUCION_DOCUMENTAL=26393 AND ID_DOCUMENTO_DOCUARCHI_ALMACEN=19263 AND LOWER(NOMBRE_GABINETE)='contabil' AND ESTADO_FIRMA_DIGITAL=@previous";next=$newState;previous=$expectedSig}
    }
    foreach($statement in $statements){
        $command=$connection.CreateCommand();$command.Transaction=$transaction;$command.CommandTimeout=30
        $command.CommandText=$statement.sql
        [void]$command.Parameters.AddWithValue('@next',[int]$statement.next)
        [void]$command.Parameters.AddWithValue('@previous',[int]$statement.previous)
        try{if($command.ExecuteNonQuery() -ne 1){throw 'TEMP_STATE_EXPECTED_ONE_ROW'}}finally{$command.Dispose()}
    }
    $after=Read-States
    $wantedExp=if($Action -eq 'close'){2}else{1}
    $wantedSig=if($Action -eq 'sign'){1}else{0}
    if($after.expedienteState -ne $wantedExp -or $after.documentSignature -ne $wantedSig -or $after.inventorySignature -ne $wantedSig){throw 'TEMP_STATE_POSTCONDITION_DIFFERS'}
    $commitAttempted=$true
    $transaction.Commit()
    [ordered]@{status='applied';action=$Action;before=$before;after=$after;updatedRows=$statements.Count;commitConfirmed=$true;cryptographicSignatureCreated=$false} | ConvertTo-Json -Compress -Depth 5
} catch {
    if($transaction -and -not $commitAttempted){try{$transaction.Rollback()}catch{}}
    [ordered]@{status='failed_or_unconfirmed';action=$Action;code='TEMP_STATE_NOT_CONFIRMED';exceptionType=$_.Exception.GetType().Name;commitAttempted=$commitAttempted;automaticRetryAllowed=$false} | ConvertTo-Json -Compress
    exit 1
} finally {
    if($transaction){$transaction.Dispose()}
    if($connection){$connection.Dispose()}
}
