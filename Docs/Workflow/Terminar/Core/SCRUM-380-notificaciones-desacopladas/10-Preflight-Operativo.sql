-- SCRUM-380: preflight de solo lectura, compatible con MySQL 5.1.
-- Reemplace 0 por el id de empresa obtenido del claim emp del ambiente objetivo.
SET @scrum380_id_empresa := 0;

SELECT
    'PROCESO_NOTIFICACION_TAREA_WORKFLOW' AS control,
    CASE
        WHEN COUNT(*) = 0 THEN 'FALTANTE'
        WHEN SUM(CASE WHEN estado = 1 THEN 1 ELSE 0 END) = 0 THEN 'INACTIVO'
        WHEN SUM(CASE WHEN estado = 1 THEN 1 ELSE 0 END) > 1 THEN 'AMBIGUO'
        WHEN MAX(CASE WHEN estado = 1 THEN proveedor_envio_defecto END) <> 'AZURE_ACS'
            THEN 'DIVERGENTE_PROVEEDOR'
        WHEN MAX(CASE WHEN estado = 1 THEN tipo_envio_defecto END) <> 'NORMAL'
            THEN 'DIVERGENTE_TIPO_ENVIO'
        ELSE 'OK'
    END AS resultado,
    COUNT(*) AS total_encontrados,
    SUM(CASE WHEN estado = 1 THEN 1 ELSE 0 END) AS total_activos
FROM ra_email_proceso
WHERE codigo = 'NOTIFICACION_TAREA_WORKFLOW'

UNION ALL

SELECT
    'PROVEEDOR_AZURE_ACS' AS control,
    CASE
        WHEN COUNT(*) = 0 THEN 'FALTANTE'
        WHEN SUM(CASE WHEN estado = 1 THEN 1 ELSE 0 END) = 0 THEN 'INACTIVO'
        WHEN SUM(CASE WHEN estado = 1 THEN 1 ELSE 0 END) > 1 THEN 'AMBIGUO'
        ELSE 'OK'
    END AS resultado,
    COUNT(*) AS total_encontrados,
    SUM(CASE WHEN estado = 1 THEN 1 ELSE 0 END) AS total_activos
FROM ra_email_proveedor
WHERE codigo = 'AZURE_ACS'

UNION ALL

SELECT
    'TIPO_ENVIO_NORMAL' AS control,
    CASE
        WHEN COUNT(*) = 0 THEN 'FALTANTE'
        WHEN SUM(CASE WHEN estado = 1 THEN 1 ELSE 0 END) = 0 THEN 'INACTIVO'
        WHEN SUM(CASE WHEN estado = 1 THEN 1 ELSE 0 END) > 1 THEN 'AMBIGUO'
        ELSE 'OK'
    END AS resultado,
    COUNT(*) AS total_encontrados,
    SUM(CASE WHEN estado = 1 THEN 1 ELSE 0 END) AS total_activos
FROM ra_email_tipo_envio
WHERE codigo = 'NORMAL'

UNION ALL

SELECT
    'REMITENTE_EMPRESA' AS control,
    CASE
        WHEN COUNT(*) = 0 THEN 'FALTANTE'
        WHEN SUM(CASE WHEN estado = 1 THEN 1 ELSE 0 END) = 0 THEN 'INACTIVO'
        WHEN SUM(CASE WHEN estado = 1 THEN 1 ELSE 0 END) > 1 THEN 'AMBIGUO_REQUIERE_SELECTOR'
        ELSE 'OK'
    END AS resultado,
    COUNT(*) AS total_encontrados,
    SUM(CASE WHEN estado = 1 THEN 1 ELSE 0 END) AS total_activos
FROM ra_email_configuracion_empresa
WHERE id_empresa = @scrum380_id_empresa;
