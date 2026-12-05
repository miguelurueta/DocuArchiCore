function Crear-ComprobacionesSqlRbac {
    <# .SYNOPSIS Acumula un codigo por condicion fallida en una sola sentencia, sin autorizacion de otros archivos. #>
    param($Plan)
    $registros = @(Obtener-RegistrosSqlPlanRbac $Plan)
    $condiciones = @(Crear-CondicionesSnapshotSql $Plan $registros)
    $personas = @('responsable_id')
    if ($null -ne $Plan.model.assignment) { $personas += 'usuario_destinatario_id' }
    else { $condiciones += '(@usuario_destinatario_id IS NULL)' }
    foreach ($persona in $personas) {
        $condiciones += ('(@' + $persona + " REGEXP '^[1-9][0-9]*$' AND @" + $persona + ' BETWEEN 1 AND 4294967295)')
        $condiciones += ('((SELECT COUNT(*) FROM remit_dest_interno WHERE id_Remit_Dest_Int=@' + $persona + ' AND Estado_Usuario=1)=1)')
    }
    $fallos = "'PLAN_NO_APLICABLE'"
    if ($Plan.model.applicable) { $fallos = "''" }
    'SET @asistente_aplicar := 0;'
    'SET @asistente_fallos := ' + $fallos + ';'
    $numero = 0
    foreach ($condicion in $condiciones) {
        $numero++
        $codigo = 'C' + $numero.ToString('D4')
        "SET @asistente_fallos := CONCAT_WS(',',NULLIF(@asistente_fallos,''),IF(" + $condicion + ",NULL,'" + $codigo + "'));"
    }
    "SET @asistente_aplicar := IF(@asistente_fallos='',1,0);"
    'SELECT @asistente_aplicar AS precondiciones_ok;'
    'SELECT @asistente_fallos AS comprobaciones_fallidas FROM DUAL WHERE @asistente_aplicar=0;'
}

function Crear-CondicionesEsquemaAcotadoSqlRbac {
    <# .SYNOPSIS Compara todas las columnas requeridas mediante un CASE por tabla, sin hashes ni agregados truncables. #>
    param($Alcance, [string]$VersionServidor)
    $condiciones = New-Object Collections.ArrayList
    $tablas = @($Alcance.tables.Keys | Sort-Object)
    $literales = @($tablas | ForEach-Object { Convertir-ValorSqlRbac $_ $VersionServidor })
    if ($tablas.Count) { [void]$condiciones.Add("((SELECT COUNT(*) FROM information_schema.TABLES WHERE TABLE_SCHEMA=DATABASE() AND ENGINE='InnoDB' AND TABLE_NAME IN (" + ($literales -join ',') + '))=' + $tablas.Count + ')') }
    foreach ($tabla in $tablas) {
        $admitidas=$script:ColumnasRbac[$tabla];if($tabla -eq 'adm_rbac_evento'){$admitidas=@((Obtener-ColumnasAuditoriaPerfil).Keys)}
        $columnas = @($Alcance.schema.columnas | Where-Object { $_.TABLE_NAME -eq $tabla -and $_.COLUMN_NAME -in $admitidas })
        if (-not $columnas.Count) { continue }
        $casos = @()
        foreach ($columna in $columnas) {
            $nombre = Convertir-ValorSqlRbac $columna.COLUMN_NAME $VersionServidor
            $esperado = Convertir-ValorSqlRbac (Convertir-MetadatosColumnaSqlRbac $columna) $VersionServidor
            $casos += ('    WHEN BINARY ' + $nombre + ' THEN ' + $esperado)
        }
        $charset = 'utf8'; if ($VersionServidor -match '^(5\.[5-9]|[6-9]\.|[1-9][0-9]\.)') { $charset = 'utf8mb4' }
        $texto = @('COLUMN_TYPE','IS_NULLABLE','CHARACTER_SET_NAME','EXTRA')
        $representaciones = @{}
        foreach ($campo in $texto) { $representaciones[$campo] = "IFNULL(HEX(CONVERT(" + $campo + ' USING ' + $charset + ")), '~')" }
        $actual = "CONCAT_WS(':'," + $representaciones.COLUMN_TYPE + ',' + $representaciones.IS_NULLABLE + ",IFNULL(CAST(CHARACTER_MAXIMUM_LENGTH AS CHAR),'~')," + $representaciones.CHARACTER_SET_NAME + ',' + $representaciones.EXTRA + ')'
        $literalTabla = Convertir-ValorSqlRbac $tabla $VersionServidor
        [void]$condiciones.Add('((SELECT COALESCE(SUM(BINARY ' + $actual + " <=> BINARY CASE BINARY COLUMN_NAME`n" + ($casos -join "`n") + "`n    ELSE NULL END),0) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND BINARY TABLE_NAME=BINARY " + $literalTabla + ')=' + $columnas.Count + ')')
    }
    if ($tablas -contains 'ra_menu_principal') {
        [void]$condiciones.Add("((SELECT COUNT(*) FROM information_schema.COLUMNS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME='ra_menu_principal' AND COLUMN_NAME='IdMenuPrincipal' AND EXTRA LIKE '%auto_increment%')=1)")
    }
    foreach ($tabla in @('ra_menu_principal','adm_permiso','adm_perfil') | Where-Object { $_ -in $tablas }) {
        $campo = 'codigo'; if ($tabla -eq 'ra_menu_principal') { $campo = 'ValueNode' }
        [void]$condiciones.Add('EXISTS (SELECT 1 FROM information_schema.STATISTICS WHERE TABLE_SCHEMA=DATABASE() AND TABLE_NAME=' + (Convertir-ValorSqlRbac $tabla $VersionServidor) + " AND NON_UNIQUE=0 GROUP BY INDEX_NAME HAVING COUNT(*)=1 AND MIN(COLUMN_NAME)=" + (Convertir-ValorSqlRbac $campo $VersionServidor) + ')')
    }
    return $condiciones.ToArray()
}