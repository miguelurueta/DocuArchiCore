-- SCRUM-377 / SQL Server 2022. Ejecutar en la base y namespace Workflow efectivos.
SET XACT_ABORT ON;

IF SCHEMA_ID(N'wf') IS NULL EXEC(N'CREATE SCHEMA [wf]');
IF OBJECT_ID(N'wf.workflow_terminaciones_idempotencia', N'U') IS NULL
BEGIN
    CREATE TABLE [wf].[workflow_terminaciones_idempotencia]
    (
        id_terminacion_idempotencia BIGINT IDENTITY(1,1) NOT NULL
            CONSTRAINT PK_workflow_terminaciones_idempotencia PRIMARY KEY,
        inicio_tareas_workflow_id_tarea BIGINT NOT NULL,
        id_usuario_workflow INT NOT NULL,
        operacion INT NOT NULL,
        client_request_id NVARCHAR(128) NOT NULL,
        payload_hash CHAR(64) NOT NULL,
        estado NVARCHAR(16) NOT NULL,
        id_estado_cerrado BIGINT NULL,
        id_tarea_sucesora BIGINT NULL,
        id_log_workflow BIGINT NULL,
        radicacion_actualizada BIT NOT NULL
            CONSTRAINT DF_workflow_terminaciones_radicacion DEFAULT (0),
        codigo_resultado NVARCHAR(128) NULL,
        resultado_canonico NVARCHAR(MAX) NULL,
        fecha_creacion DATETIME2(7) NOT NULL,
        fecha_actualizacion DATETIME2(7) NOT NULL,
        fecha_expiracion DATETIME2(7) NOT NULL,
        CONSTRAINT CK_workflow_terminaciones_estado
            CHECK (estado IN (N'RESERVED', N'COMPLETED'))
    );
END;

IF NOT EXISTS
(
    SELECT 1 FROM sys.indexes
    WHERE object_id = OBJECT_ID(N'wf.workflow_terminaciones_idempotencia')
      AND name = N'UX_wf_terminacion_idempotencia_intencion'
)
BEGIN
    CREATE UNIQUE INDEX UX_wf_terminacion_idempotencia_intencion
        ON [wf].[workflow_terminaciones_idempotencia]
        (inicio_tareas_workflow_id_tarea, id_usuario_workflow, operacion, client_request_id);
END;

-- SqlServerWorkflowTopologyMetadataReader valida fail-closed las tablas WF/DA,
-- el contrato D-05 y el dominio local antes de abrir la UoW.
