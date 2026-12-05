# SQL OCR alineado al asistente

Actualización independiente del 4 de diciembre de 2026. [OpenSpec](../../../../../openspec/changes/admin-sql-ocr-alineado-asistente/tasks.md). Antecedentes: [SCRUM-453, procedimiento del menú](../../../../DocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/Core/SCRUM-453-politicas-consulta-autorizada/Implementacion/Menu-Administrativo/README.md), [plantillas portables](../SCRUM-PENDIENTE-plantillas-portables-rbac/README.md), [IDs automáticos](../SCRUM-PENDIENTE-menus-auto-increment/README.md) y [prevalidación separada](../SCRUM-PENDIENTE-sql-prevalidacion-separada/README.md).

Se conserva la ruta del SQL 02 solicitado, pero cambia su forma de ejecución: **primero 00 y después 02, en la misma conexión**. 00 valida y abre transacción; 02 crea solo dos nodos OCR, un permiso y dos vínculos, y termina en ROLLBACK. Para aplicar una copia revisada con COMMIT, repetir ambos archivos completos. 04 consulta el resultado después de aplicar.

No se reservan IDs, no se crean perfiles obligatorios ni se conceden Histórico/Homonimia, no se exige que esos módulos existan y no se modifican sus órdenes. MySQL genera IDs y las relaciones usan códigos únicos. Equivalentes conservan ID/auditoría; diferencias funcionales, revocaciones y vínculos incompatibles se bloquean. No se retiran perfiles o permisos instalados por versiones anteriores.

03 es opcional para una prueba individual con **perfil existente elegido**. No crea perfiles/permisos; exige los dos mínimos activos y revisión explícita de permisos adicionales. Conserva auditoría y reactivación explícita. El perfil se prepara con el asistente actual cuando se solicita; las APIs productivas RBAC quedan en su propuesta/ticket independiente.

| Entrega | Ruta |
|---|---|
| Prevalidación | [00-admin-menu-procesamiento-documental-ocr-prevalidacion.sql](../../../../Architecture/Administracion/Sql/00-admin-menu-procesamiento-documental-ocr-prevalidacion.sql) |
| Creación | [02-admin-menu-procesamiento-documental-ocr.sql](../../../../Architecture/Administracion/Sql/02-admin-menu-procesamiento-documental-ocr.sql) |
| Asignación opcional | [03-admin-menu-asignacion-usuario.sql](../../../../Architecture/Administracion/Sql/03-admin-menu-asignacion-usuario.sql) |
| Verificación | [04-admin-menu-procesamiento-documental-ocr-verificacion.sql](../../../../Architecture/Administracion/Sql/04-admin-menu-procesamiento-documental-ocr-verificacion.sql) |
| Manual explicado para el operador | [Manual paso a paso](../../../../Architecture/Administracion/Core/MANUAL-PASO-A-PASO-PERFIL-RBAC-MENU-OCR-ALMACENAMIENTO.md) |
| Contrato e inventario | [01-Contrato-Inventario-Y-Diagramas.md](01-Contrato-Inventario-Y-Diagramas.md) |
| Resultado ejecutado | [verificacion-sql-menu.json](evidencias/verificacion-sql-menu.json) |
| Revisión local de documentos y hashes | [revision-local.json](evidencias/revision-local.json) |

## Validación y límites

Comando: `node Tools/administracion-local/tests/sql-ocr-alineado.mjs`. La entrada anterior `verificar-sql-menu.mjs` de SCRUM-453 sigue disponible y deriva a esta prueba. Su reporte histórico no se sobrescribe. Los casos observan filas reales en un MySQL Docker sintético desechable, con AUTO_INCREMENT y claves únicas/FK; prueban equivalencia con el catálogo actual y construcción del árbol con la función React existente.

**Resultado: 35 casos pasaron en MySQL 5.7 Docker**, incluidos rollback por error intermedio y limpieza de habilitación previa tras una prevalidación fallida. La imagen debe estar instalada localmente; no se descarga. El contenedor propio no publica puertos ni conecta redes/volúmenes de aplicación y se elimina al terminar. No se aplica SQL a una base real. MySQL 5.1 es objetivo de sintaxis, no versión ejecutada; la versión exacta probada queda en evidencia. No certifica DDL/datos reales ni E2E de login/API/pantallas.

La pareja SQL estática se revisa por el DBA sin cambios administrativos concurrentes y con parada al primer error. Su marca de versión/base/operador no es una firma, un bloqueo de concurrencia ni el fingerprint de un destino. Para paquetes específicos de un snapshot se recomienda el asistente. Un rollback puede consumir números de AUTO_INCREMENT aunque revierta las filas.

Revisión documental manual acotada a SQL/JS y guías, con inventario/casos/cuatro vistas y hashes actuales. Sin certificación automatizada Roslyn DOC v1. Sin cambios C#, contratos/manejo de errores HTTP, CI, commits ni despliegues.
