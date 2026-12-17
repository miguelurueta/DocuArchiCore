# Prerrequisito existente para operaciones durables

Estado actualizado: creación informada por el usuario y compatibilidad operativa verificada. El agente no ejecutó DDL. No añade funcionalidad a SCRUM-509.

El preflight anterior de solo lectura del 2026-12-17 confirmó `docuarchi`, puerto 3306, MySQL 5.1.37-community. Existe `ra_docproc_storage_backfill` en InnoDB/utf8_bin, con `id bigint(20) unsigned NOT NULL PRIMARY KEY`; falta `ra_docproc_storage_admin_operation`. El código de las APIs ya implementadas consulta esta última tabla para retry/backfill/resume y para consultar operaciones.

[Consultas y resultados reales del preflight](../Evidencias/Preflight/Prerrequisito453-20261217/preflight.json).

Archivo que se propone ejecutar, sin modificar ni copiar su definición: [SQL original de SCRUM-453](../../SCRUM-453-politicas-consulta-autorizada/Sql/01-up-mysql51.sql).

SHA256: `926d7ee86a5beea75942938550be5cc8e5c036b33b1ea252eb73a0103a48348a`.

Alcance exacto de instalación:

1. Repetir preflight contra la base y puerto indicados; detenerse si la tabla aparece o cambia la dependencia.
2. Ejecutar únicamente ese archivo original: un `CREATE TABLE` y su FK a backfill. No ejecutar el consolidado administrativo ni otro instalador.
3. Verificar desde una conexión independiente columnas, índices, FK, motor, collation y cero filas iniciales. Conservar SQL y resultados reales saneados.
4. Mantener workers deshabilitados; esta autorización de instalación no autoriza procesar documentos, cambiar ACL, políticas, concesiones o jobs.

MySQL 5.1 confirma DDL implícitamente; no se ofrece un rollback transaccional. La tabla instalada se conserva como prerrequisito de SCRUM-453. No se eliminará automáticamente ni se borrará auditoría. Si falla la instalación, se detiene la ejecución y se registra el estado observado antes de cualquier reparación.

Esta instalación no aprueba E2E-D ni resuelve por sí sola la selección/autorización de comandos sobre documentos existentes. El nuevo límite de backfill sigue fuera de alcance y no se crea una dependencia Jira por esa mejora.

## Verificación posterior a «tabla creada»

[Siete comprobaciones y consulta HTTP real](../Evidencias/tabla453-verificada-20261217.json). Se observaron quince columnas, cinco índices, auto_increment, motor InnoDB/utf8_bin y FK backfill con DELETE RESTRICT compatibles con el SQL original. La tabla tiene cero filas. El comentario TABLE_COMMENT está vacío, a diferencia del marcador del SQL original; se conserva esa diferencia documental, sin afirmar identidad exacta ni ejecutar ALTER. La primera comparación estricta que rechazó únicamente ese comentario se preserva como histórica.

GET operation con 141 devolvió 404/STORAGE_PROCESSING_OPERATION_NOT_FOUND; con 136, 403. Catorce HTTP, dos logins normales y filas comparadas intactas. El plan de instalación anterior se conserva como antecedente: no volver a ejecutar CREATE TABLE sobre esta tabla existente. La fase de procesamiento propuesta se describe en [Plan-E2ED-PROTOCOLO.md](Plan-E2ED-PROTOCOLO.md) y permanece pendiente de su autorización concreta.
