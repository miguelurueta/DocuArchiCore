param(
    [string]$OutputPath = 'Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-452-worker-extraccion-compartida/Evidencias/sql-validation.json'
)

$ErrorActionPreference = 'Stop'
$repoRoot = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$modulePath = Join-Path $repoRoot 'Docs/DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core'
$sqlPath = Join-Path $modulePath 'SCRUM-452-worker-extraccion-compartida/Sql'
$checks = New-Object System.Collections.Generic.List[string]
$databaseName = 'scrum452_test_' + [Guid]::NewGuid().ToString('N')
$databaseCreated = $false
$adminConnection = $null
$testConnection = $null
$version = ''
$failure = $null
$cleanup = 'not_needed'

function Invoke-Sql([string]$Sql, $Connection = $script:testConnection, $Transaction = $null) {
    $command = $Connection.CreateCommand()
    try {
        $command.CommandText = $Sql
        $command.CommandTimeout = 15
        if ($null -ne $Transaction) { $command.Transaction = $Transaction }
        return $command.ExecuteScalar()
    }
    catch {
        $cause = $_.Exception
        while ($null -ne $cause.InnerException) { $cause = $cause.InnerException }
        if ($null -ne $cause.PSObject.Properties['Number']) { throw ('MYSQL_SQL_FAILURE_' + $cause.Number) }
        throw 'SQL_COMMAND_FAILED'
    }
    finally { $command.Dispose() }
}

function Assert-Equal($Expected, $Actual, [string]$Name) {
    if ([string]$Expected -ne [string]$Actual) { throw ('ASSERTION_FAILED_' + $Name) }
    $script:checks.Add($Name)
}

function Assert-DbError([string]$Sql, [int]$Number, [string]$Name) {
    try { Invoke-Sql $Sql | Out-Null }
    catch {
        if ($_.Exception.Message -eq ('MYSQL_SQL_FAILURE_' + $Number)) { $script:checks.Add($Name); return }
        throw
    }
    throw ('EXPECTED_DATABASE_ERROR_' + $Name)
}

function Invoke-SqlFile([string]$Path) {
    $lines = [IO.File]::ReadAllLines($Path) | Where-Object { $_.Trim() -notmatch '^--' }
    foreach ($statement in (($lines -join "`n") -split ';')) {
        if (-not [string]::IsNullOrWhiteSpace($statement)) { Invoke-Sql $statement | Out-Null }
    }
}

try {
    $candidate = [Environment]::GetEnvironmentVariable('SCRUM450_TEST_ADMIN_CONNECTION')
    if ([string]::IsNullOrWhiteSpace($candidate)) { throw 'LOCAL_TEST_CONNECTION_REQUIRED' }
    if (-not ('MySql.Data.MySqlClient.MySqlConnection' -as [type])) {
        $driver = Get-ChildItem -LiteralPath (Join-Path $env:USERPROFILE '.nuget/packages/mysql.data/6.9.12') -Filter MySql.Data.dll -Recurse |
            Where-Object { $_.FullName -match 'net45' } | Select-Object -First 1 -ExpandProperty FullName
        if (-not $driver) { throw 'LEGACY_MYSQL_DRIVER_REQUIRED' }
        Add-Type -Path $driver
    }
    $builder = New-Object MySql.Data.MySqlClient.MySqlConnectionStringBuilder($candidate)
    if ($builder.Server -notin @('localhost','127.0.0.1','::1','.')) { throw 'LOCAL_SERVER_ONLY' }
    $builder.Database = ''; $builder.ConnectionTimeout = 5; $builder.Pooling = $false
    $adminConnection = New-Object MySql.Data.MySqlClient.MySqlConnection($builder.ConnectionString)
    $adminConnection.Open()
    $version = [string](Invoke-Sql 'SELECT VERSION()' $adminConnection)
    Invoke-Sql ('CREATE DATABASE `' + $databaseName + '` CHARACTER SET utf8 COLLATE utf8_bin') $adminConnection | Out-Null
    $databaseCreated = $true
    $builder.Database = $databaseName
    $testConnection = New-Object MySql.Data.MySqlClient.MySqlConnection($builder.ConnectionString)
    $testConnection.Open()
    $routinesBefore = Invoke-Sql 'SELECT COUNT(*) FROM information_schema.ROUTINES WHERE ROUTINE_SCHEMA=DATABASE()'

    # Minimal preexisting PK/FK contracts. This verifies the migration, not processors.
    foreach ($table in @('ra_docproc_job','ra_ocr_job','ra_office_job')) {
        Invoke-Sql ('CREATE TABLE ' + $table + ' (id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT PRIMARY KEY) ENGINE=InnoDB DEFAULT CHARSET=utf8') | Out-Null
        Invoke-Sql ('INSERT INTO ' + $table + ' (id) VALUES (1),(2)') | Out-Null
    }
    Invoke-Sql 'CREATE TABLE ra_docproc_artifact (id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT PRIMARY KEY,docproc_job_id BIGINT UNSIGNED NOT NULL,FOREIGN KEY(docproc_job_id) REFERENCES ra_docproc_job(id) ON DELETE CASCADE) ENGINE=InnoDB DEFAULT CHARSET=utf8' | Out-Null
    Invoke-SqlFile (Join-Path $modulePath 'SCRUM-450-politica-identidad-persistencia/Sql/01-up-mysql51.sql')
    Invoke-SqlFile (Join-Path $sqlPath '00-preflight-mysql51.sql')
    Invoke-SqlFile (Join-Path $sqlPath '01-up-mysql51.sql')
    Assert-Equal 3 (Invoke-Sql "SELECT COUNT(*) FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND ENGINE='InnoDB' AND TABLE_COMMENT LIKE 'SCRUM-452:v1:%'") 'three_owned_innodb_tables'
    Assert-Equal 6 (Invoke-Sql "SELECT COUNT(*) FROM information_schema.REFERENTIAL_CONSTRAINTS WHERE CONSTRAINT_SCHEMA=DATABASE() AND CONSTRAINT_NAME LIKE 's452_%' AND DELETE_RULE='RESTRICT'") 'six_restrictive_foreign_keys'
    Assert-Equal $routinesBefore (Invoke-Sql 'SELECT COUNT(*) FROM information_schema.ROUTINES WHERE ROUTINE_SCHEMA=DATABASE()') 'no_routines_created'
    Assert-DbError "CREATE TABLE ra_docproc_storage_dispatch (id INT)" 1050 'existing_table_name_is_not_silently_adopted'

    Invoke-Sql @'
INSERT INTO ra_docproc_storage_manifest (id,created_at,scope_key,cabinet,document_id,manifest_key,content_version,canonical_manifest,confirmation_token)
VALUES (1,UTC_TIMESTAMP(),'base-a','G',1,REPEAT('a',64),REPEAT('b',64),'canonical','confirmed')
'@ | Out-Null
    Invoke-Sql @'
INSERT INTO ra_docproc_storage_manifest_file (id,created_at,manifest_id,ordinal,logical_file_id,file_hash,size_bytes)
VALUES (1,UTC_TIMESTAMP(),1,0,'first.pdf',REPEAT('c',64),1),(2,UTC_TIMESTAMP(),1,1,'second.pdf',REPEAT('c',64),1)
'@ | Out-Null
    Invoke-Sql @'
INSERT INTO ra_docproc_storage_intent (id,created_at,scope_key,cabinet,document_id,admission_key,admission_identity,manifest_id,operation,profile_key,profile_version,extractor_version,policy_snapshot,request_id,status,revision)
VALUES (1,UTC_TIMESTAMP(),'base-a','G',1,REPEAT('d',64),'admission',1,'extract','p',REPEAT('e',64),'v1','admission-v2','test','ready',1)
'@ | Out-Null
    $dispatchInsert = 'INSERT INTO ra_docproc_storage_dispatch (intent_id,manifest_file_id,dispatch_key,canonical_identity,processor_type,docproc_job_id,ocr_job_id,status,created_at) VALUES '
    Invoke-Sql ($dispatchInsert + "(1,1,REPEAT('1',64),'canonical-file-1','ocr',1,1,'queued',UTC_TIMESTAMP())") | Out-Null
    Assert-DbError ($dispatchInsert + "(1,2,REPEAT('1',64),'different-payload','ocr',2,2,'queued',UTC_TIMESTAMP())") 1062 'dispatch_key_is_unique'
    Assert-DbError ($dispatchInsert + "(1,1,REPEAT('2',64),'replay-file-1','ocr',2,2,'queued',UTC_TIMESTAMP())") 1062 'one_dispatch_per_intent_file'
    Assert-DbError ($dispatchInsert + "(1,2,REPEAT('2',64),'canonical-file-2','ocr',2,1,'queued',UTC_TIMESTAMP())") 1062 'ocr_job_cannot_be_shared_by_reservations'
    Assert-DbError ($dispatchInsert + "(999,2,REPEAT('2',64),'orphan','ocr',2,2,'queued',UTC_TIMESTAMP())") 1452 'orphan_intent_is_rejected'
    Assert-DbError 'DELETE FROM ra_docproc_job WHERE id=1' 1451 'referenced_docproc_job_is_retained'
    Assert-DbError 'DELETE FROM ra_ocr_job WHERE id=1' 1451 'referenced_ocr_job_is_retained'

    $transaction = $testConnection.BeginTransaction()
    try {
        Invoke-Sql 'INSERT INTO ra_docproc_job(id) VALUES(3)' $testConnection $transaction | Out-Null
        Invoke-Sql 'INSERT INTO ra_ocr_job(id) VALUES(3)' $testConnection $transaction | Out-Null
        Invoke-Sql ($dispatchInsert + "(1,2,REPEAT('3',64),'transaction-rollback','ocr',3,3,'queued',UTC_TIMESTAMP())") $testConnection $transaction | Out-Null
        $transaction.Rollback()
    }
    finally { $transaction.Dispose() }
    Assert-Equal 0 (Invoke-Sql 'SELECT COUNT(*) FROM ra_docproc_job WHERE id=3') 'parent_rollback'
    Assert-Equal 0 (Invoke-Sql 'SELECT COUNT(*) FROM ra_ocr_job WHERE id=3') 'processor_rollback'
    Assert-Equal 0 (Invoke-Sql 'SELECT COUNT(*) FROM ra_docproc_storage_dispatch WHERE manifest_file_id=2') 'reservation_rollback'

    $attemptInsert = 'INSERT INTO ra_docproc_storage_dispatch_attempt (intent_id,attempt_number,scope_key,profile_key,owner,claim_revision,lease_until,status,effective_policy_snapshot,request_id,started_at) VALUES '
    Invoke-Sql ($attemptInsert + "(1,1,'base-a','p','worker-1',2,DATE_ADD(UTC_TIMESTAMP(),INTERVAL 60 SECOND),'running','effective-1','test',UTC_TIMESTAMP())") | Out-Null
    Assert-DbError ($attemptInsert + "(1,1,'base-a','p','worker-2',3,DATE_ADD(UTC_TIMESTAMP(),INTERVAL 60 SECOND),'running','effective-2','test',UTC_TIMESTAMP())") 1062 'attempt_number_is_unique'
    Invoke-Sql ($attemptInsert + "(1,2,'base-a','p','worker-2',3,DATE_ADD(UTC_TIMESTAMP(),INTERVAL 60 SECOND),'running','effective-2','test',UTC_TIMESTAMP())") | Out-Null
    Assert-Equal 2 (Invoke-Sql 'SELECT COUNT(DISTINCT effective_policy_snapshot) FROM ra_docproc_storage_dispatch_attempt WHERE intent_id=1') 'effective_policy_history_is_separate'
    Assert-Equal 'admission-v2' (Invoke-Sql 'SELECT policy_snapshot FROM ra_docproc_storage_intent WHERE id=1') 'admission_snapshot_is_unchanged'

    $backfillInsert = 'INSERT INTO ra_docproc_storage_backfill (operation_key,canonical_request,scope_key,cabinet,status,upper_document_id,batch_size,actor_id,request_id,created_at) VALUES '
    Invoke-Sql ($backfillInsert + "(REPEAT('f',64),'request-a','base-a','G','accepted',100,10,1,'test',UTC_TIMESTAMP())") | Out-Null
    Assert-DbError ($backfillInsert + "(REPEAT('f',64),'different-request','base-a','G','accepted',100,10,1,'test',UTC_TIMESTAMP())") 1062 'backfill_operation_key_is_unique'
    Invoke-Sql "UPDATE ra_docproc_storage_backfill SET last_document_id=10,processed_count=5,skipped_count=5,revision=2 WHERE operation_key=REPEAT('f',64) AND revision=1" | Out-Null
    Assert-Equal 1 (Invoke-Sql 'SELECT ROW_COUNT()') 'checkpoint_compare_and_swap_accepts_current_revision'
    Invoke-Sql "UPDATE ra_docproc_storage_backfill SET last_document_id=20,revision=3 WHERE operation_key=REPEAT('f',64) AND revision=1" | Out-Null
    Assert-Equal 0 (Invoke-Sql 'SELECT ROW_COUNT()') 'checkpoint_compare_and_swap_rejects_stale_revision'
    $fresh = New-Object MySql.Data.MySqlClient.MySqlConnection($builder.ConnectionString)
    try {
        $fresh.Open()
        Assert-Equal 10 (Invoke-Sql "SELECT last_document_id FROM ra_docproc_storage_backfill WHERE operation_key=REPEAT('f',64)" $fresh) 'checkpoint_survives_new_connection'
        Assert-Equal 0 (Invoke-Sql "SELECT COUNT(*) FROM ra_docproc_storage_backfill WHERE scope_key='base-b' AND cabinet='G'" $fresh) 'scope_filter_does_not_return_other_base'
        Assert-Equal 1 (Invoke-Sql 'SELECT COUNT(*) FROM ra_docproc_storage_dispatch WHERE docproc_job_id=1 AND ocr_job_id=1' $fresh) 'committed_job_references_survive_new_connection'
    }
    finally { $fresh.Dispose() }
    Invoke-SqlFile (Join-Path $sqlPath '02-verificacion-mysql51.sql')
    $checks.Add('verification_script_executes')
}
catch {
    $safeCodes = '^(MYSQL_SQL_FAILURE_[0-9]+|ASSERTION_FAILED_[a-z0-9_]+|EXPECTED_DATABASE_ERROR_[a-z0-9_]+|LOCAL_TEST_CONNECTION_REQUIRED|LEGACY_MYSQL_DRIVER_REQUIRED|LOCAL_SERVER_ONLY|SQL_COMMAND_FAILED)$'
    $failure = if ($_.Exception.Message -match $safeCodes) { $_.Exception.Message } else { 'ISOLATED_SQL_VALIDATION_FAILED' }
}
finally {
    if ($null -ne $testConnection) { $testConnection.Dispose() }
    if ($databaseCreated) {
        try {
            if ($databaseName -notmatch '\Ascrum452_test_[a-f0-9]{32}\z') { throw 'OWNED_DATABASE_NAME_REQUIRED' }
            Invoke-Sql ('DROP DATABASE `' + $databaseName + '`') $adminConnection | Out-Null
            $cleanup = 'owned_database_removed'
        }
        catch { $cleanup = 'failed'; if (-not $failure) { $failure = 'OWNED_TEST_DATABASE_CLEANUP_FAILED' } }
    }
    if ($null -ne $adminConnection) { $adminConnection.Dispose() }
    $result = [ordered]@{
        issueKey='SCRUM-452';kind='isolated_sql_schema_validation';recordedAtUtc=[DateTime]::UtcNow.ToString('o')
        command='powershell -NoProfile -ExecutionPolicy Bypass -File tests/Sql/StorageProcessingScrum452Sql.Tests.ps1'
        serverVersion=$version;outcome=$(if ($failure) {'failed'} else {'passed'});failure=$failure
        checks=@($checks.ToArray());cleanup=$cleanup
        limitations=@('Minimal preexisting job PK contracts in an owned local test database; no application database migration.',
                     'Verifies DDL and database constraints only; does not prove worker idempotency, fencing, authorization, HTTP or real OCR/Office execution.')
    }
    $result | ConvertTo-Json -Depth 6 | Set-Content -LiteralPath (Join-Path $repoRoot $OutputPath) -Encoding UTF8
    Write-Output ('SQL_VALIDATION_' + $result.outcome.ToUpperInvariant() + ' checks=' + $checks.Count + ' server=' + $version + ' cleanup=' + $cleanup)
}
if ($failure) { throw $failure }
