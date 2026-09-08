# Registro de endurecimiento del migrador MySQL 5.1 → SQL Server 2022

## Correcciones aplicadas

- Modo `PLAN` predeterminado; la escritura exige `--apply --confirm-full-migration`.
- Validación de base, esquema, tabla y columna antes de generar SQL.
- Sin `DROP` ni modificaciones sobre MySQL origen.
- Transacción por tabla con rollback ante error.
- Protección contra tablas destino existentes, salvo `--allow-existing` explícito.
- Conversión de `AUTO_INCREMENT` a `IDENTITY(1,1)` y uso controlado de `IDENTITY_INSERT`.
- Conversión de fechas cero MySQL 5.1 a `NULL`.
- Mapeo de `MEDIUMINT`, `YEAR`, `ENUM`, `SET`, `DOUBLE`, `FLOAT`, `TINYBLOB` y blobs.
- Preservación de PK, defaults e índices secundarios.
- Inventario y creación diferida de claves foráneas.
- Separación de esquemas destino `wf` y `da` dentro de `DocuarchiSQL_Full`.
- Normalización de valores `UInt32`/`UInt64` para `SqlClient`.
- Conversión explícita de texto a bytes para columnas binarias.

## Evidencia ejecutada

- SQL Server local confirmado: SQL Server 2022 Developer en `localhost`.
- Base `DocuarchiSQL` creada para pruebas.
- Base limpia `DocuarchiSQL_Full` creada para migración.
- Smoke test SQL Server 2022: 1 aprobado, 0 fallidos.
- Prueba controlada de `workflow_terminaciones_idempotencia`: tabla creada correctamente.
- Plan MySQL 5.1: `docuarchi` 506 tablas/301 FK; `workflowtconta` 66 tablas/27 FK.

## Pendientes antes de migración íntegra

- Reconciliación de conteos y hashes por tabla.
- Detección formal de ciclos FK.
- Migración revisada de vistas, triggers, procedimientos y eventos.
- Validación de tablas MyISAM y objetos no transaccionales.
- Ejecución completa `--apply` por esquema con reporte final.
