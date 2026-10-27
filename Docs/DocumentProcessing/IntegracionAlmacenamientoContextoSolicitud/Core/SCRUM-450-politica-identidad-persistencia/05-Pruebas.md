# SCRUM-450 — Verificación y pruebas

## Ejecutado durante refinamiento

- Inspección de código y DDL versionado en rutas/commits registrados en 02-Cambios-Tecnicos.
- Regeneración Tools/Generate-OpenSpecMultiRepoContext.ps1: completada; snapshot previo conservado. Genera también Docs/OpenSpec_Contexto_Operativo.md.
- openspec.cmd status --change scrum-450-01-ocr-almacenamiento-politica-identidad --json: schema spec-driven, apply ready. La existencia de artefactos no acredita aceptación funcional.
- openspec.cmd validate scrum-450-01-ocr-almacenamiento-politica-identidad --strict: resultado de la ejecución final en Evidencias/refinement-validation.json.
- git diff --check: resultado final registrado en la misma evidencia.

## Cobertura implementada y ejecutada

| Verificación | Entorno requerido | Aserción |
|---|---|---|
| Política | Unitarios | Default disabled, herencia/overrides, perfil/límites válidos y pausa sin backfill |
| Estados | Unitarios y DB | Matriz válida/inválida; revisión vencida no actualiza |
| Canonicalización | Unitarios | Sin ambigüedad, dominios/versiones explícitos, colisión controlada |
| Manifiesto | Unitarios | Conjunto completo, orden estable, archivo/perfil/versiones cambian identidad |
| Migración/rollback | DB aislada compatible MySQL 5.1 | Crear/revertir objetos; preservar datos ajenos; manejar DDL parcial |
| Concurrencia | DB real | Una intención equivalente, conflictos de digest no se fusionan |
| Aislamiento | DB real y scope configurado | Mismo documento entre bases/gabinetes no cruza ámbitos |
| Composición/regresión | Build/tests de afectados | Sin worker adicional ni cambios HTTP/activación OCR |
| Retención | DB real | RESTRICT protege vínculos/artefactos; versiones anteriores no se destruyen |

Resultado final: 123 pruebas aprobadas, 0 fallidas y 0 omitidas. Cinco pruebas de integración usan MySQL 5.1.37-community local y bases creadas exclusivamente por el fixture. Cubren 12 admisiones concurrentes, dos transiciones competidoras, aislamiento, auditoría, versiones, retención y rollback guardado. El predecesor DocumentProcessing se representa con esquema mínimo compatible de jobs/artefactos; no certifica el esquema productivo completo. No se modificó la base documental de la aplicación ni se inició Docker.

Inventario E2E ejecutado: no hay escenario específico SCRUM-450. Se registra el vacío y se cubre la fase interna con pruebas de dominio, composición y DB real. El recorrido completo almacenamiento -> OCR -> contexto corresponde a fases posteriores.


Evidencia vigente: Evidencias/implementation-validation.json. refinement-validation.json corresponde a planificación anterior. El primer intento DB falló por agrupar CREATE con FK en un comando en MySQL 5.1; el fixture separa cada DDL. Los fallos iniciales fueron corregidos antes del resultado final aprobado.

## Corrección SQL v2 sin procedimientos almacenados

Tras el fallo comunicado durante ejecución manual se reemplazaron los procedimientos de alta/rollback por sentencias de sesión SET/PREPARE/EXECUTE/DEALLOCATE, sin DELIMITER ni CALL. El error exacto del cliente original no se recibió, por lo que no se declara reproducido ese incidente.

Se ejecutó el filtro `FullyQualifiedName~StorageProcessing`: 85 pruebas aprobadas, 0 fallidas y 0 omitidas, incluidas 7 de MySQL 5.1.37-community sobre bases temporales aisladas. Cubren alta, rollback vacío, conservación de datos ante rollback bloqueado, referencias externas, colisiones y esquema parcial, ausencia de rutinas creadas y rechazo de tipos incompatibles en tablas previas. El ejecutor habilita AllowUserVariables para las variables de sesión SQL. Los casos bloqueados se prueban también continuando con todo el archivo para verificar que no ejecutan DDL.

La evidencia de esa versión es [sql-v2-validation.json](Evidencias/sql-v2-validation.json). El resultado de 123 pruebas y sus hashes en implementation-validation.json se conserva como historia de v1; no acredita los bytes corregidos. No se aplicó esta migración a la base documental de la aplicación. Instrucciones de ejecución en [Sql/README.md](Sql/README.md).

## Simplificación posterior del archivo de alta

A petición del usuario, `01-up-mysql51.sql` contiene únicamente los siete CREATE TABLE y un encabezado breve. Se retiraron SET/PREPARE/EXECUTE y el resultado SCRUM450_UP_BLOCKED. Las columnas, índices y relaciones se conservan. El rollback conserva sus comprobaciones para evitar borrado de datos.

La creación directa produce errores SQL de tabla existente o clave foránea incompatible; el ejecutor debe detenerse ante el primer error. No promete impedir creación parcial ni bloquear todos los CREATE si el cliente continúa tras un error. Las pruebas comprueban el error 1050 para colisiones, conservación de datos y creación parcial observable ante un predecesor incompatible. La evidencia correspondiente se registra separadamente en [sql-v3-validation.json](Evidencias/sql-v3-validation.json); la evidencia v2 permanece histórica.

## Inspección de la base configurada tras ejecución manual

El 27 de octubre de 2026, a petición del usuario después de su ejecución manual, se consultaron únicamente metadatos de la base `docuarchi` configurada en `../DocuArchi.Api/appsettings.json:MySqlConnection_DA`, MySQL 5.1.37-community. Existen las siete tablas, con 80 columnas y nueve claves foráneas. Sus motores, collations, marcas de propiedad, columnas/tipos/nulabilidad/defaults, índices declarados y relaciones/acciones coinciden con el SQL simplificado. Jobs y artefactos previos son InnoDB con id BIGINT UNSIGNED. No se encontraron las rutinas scrum450_storage_up/down. No se ejecutó DDL ni se consultó contenido de filas de aplicación. Esta observación no identifica qué intento previo creó las tablas ni acredita procesamiento OCR en funcionamiento. Evidencia: [project-schema-inspection.json](Evidencias/project-schema-inspection.json).
