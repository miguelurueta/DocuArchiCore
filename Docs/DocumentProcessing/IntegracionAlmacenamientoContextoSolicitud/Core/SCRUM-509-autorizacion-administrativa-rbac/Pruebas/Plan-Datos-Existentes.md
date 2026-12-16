# Plan de E2E sobre datos existentes — SCRUM-509

Estado: preparado con preflight de solo lectura; ejecución y autorización concreta pendientes. Ningún resultado de este plan se declara aprobado. La autorización de escritura de otros SCRUM no se transfiere a este conjunto.

La [inspección real](../Evidencias/Preflight/datos-existentes.json) conserva nueve SELECT y sus resultados en la base local docuarchi, MySQL 5.1.37. CORRESPO contiene 1691 filas. Los IDs 10079, 10078, 10077, 10076 y 10075 son candidatos, pendientes de confirmar procedencia, gabinete, versión, archivo original y ACL; su mera existencia no demuestra que sean documentos de negocio adecuados. Los actores 136 y 141 están activos, sin que ello autorice concederles capacidades ni ejecutar comandos sobre sus datos.

| Precondición | Hallazgo y acción requerida |
|---|---|
| Catálogo administrativo | Faltan las tres capacidades. Revisar el incremental propio y autorizar base/actor/perfiles/capacidades explícitos; no aplicar concesiones por defecto. |
| Operaciones durables | Falta ra_docproc_storage_admin_operation. Contrastar y aplicar, con autorización de instalación, el prerrequisito de [SCRUM-453](../../SCRUM-453-politicas-consulta-autorizada/Sql/01-up-mysql51.sql), usando su preflight y verificación. SCRUM-509 no duplica ni reinstala esa distribución. |
| Políticas existentes | ra_docproc_storage_policy está vacía. Confirmar configuración efectiva y revisión inicial antes de pretender una actualización/restauración sobre política existente. |
| Intenciones aptas | Las cinco intenciones encontradas son de scopes scrum451-e2e: fixtures históricos, excluidos como evidencia de negocio existente. Debe identificarse una intención real apta para retry o documentar el bloqueo. |
| Configuración | StorageIntegration/BaseScopes no aparece en los tres appsettings JSON inspeccionados. Confirmar proveedores efectivos y preparar un scope acotado. No se infiere ausencia en variables de entorno u otros proveedores. |
| Candidata ejecutable | Entrega development verificada y binarios registrados el 2026-12-16. El bloqueo histórico de DLL fue resuelto con la detención autorizada de la API de Visual Studio. |

El responsable debe confirmar: cuentas para sesión autorizada y sesión sin ACL; alias/gabinete/scope exactos; IDs concretos con procedencia conocida; perfil y subconjunto de capacidades de cada cuenta; actor instalador; ventana de ejecución; posibilidad de restaurar política/pausa. Hasta entonces no se ejecutan DDL, concesiones ni comandos compartidos. No se fabrican estados de jobs, documentos o historiales para convertir un caso no apto en aprobado.

La [consulta posterior de ACL](../Evidencias/Preflight/acl-existente.json), también de solo lectura, encontró el gabinete canónico CORRESPO en system1rut y estas correspondencias del catálogo:

| Identidad administrativa | Identidad documental | Grupo | CONSULTA_IMAGEN de usuario |
|---|---|---|---|
| 136 | 8 | 4 | 1 |
| 141 | 4 | 4 | 1 |

No hay relación de permiso de grupo 4 para CORRESPO. Según el repositorio vigente, se aplica entonces la relación de usuario: ambas cuentas tienen lectura de imagen. No constituyen una pareja válida para el caso negativo de ACL. Debe identificarse una sesión existente sin acceso o autorizar una revocación/restauración controlada antes de ejecutar ese caso. La correspondencia por login almacenado no demuestra qué IdUsuarioDa emite el login HTTP; ese valor se verificará en la sesión real, sin confundirlo con el ID administrativo.

| Fase | Entrada efectiva que se conservará | Salida y persistencia a comprobar |
|---|---|---|
| Login y matriz administrativa | Login normal con secreto solo en entorno privado; payload JWT saneado sin token y permisos efectivos obtenidos por APIs RBAC | HTTP/status/correlación y tres capacidades emitidas de modo independiente. Asignación/revocación auditada; JWT anterior y nuevo se conservan como referencias privadas distintas. |
| Lectura documental | GET text/search de IDs y gabinete confirmados, con ambas cuentas | JSON real y ACL aplicada antes del resultado/conteo; sin revelar existencia al actor no autorizado. Hash de originales y filas antes/después. |
| Política/pausa | GET baseline; PUT con revisión y cuerpo JSON reales, un solo scope confirmado | Respuesta serializada, revisión/CAS, auditoría, filas precisas antes/después y restauración condicionada a la revisión creada por la prueba. |
| Retry | ID existente apto y revisión actual; correlación e idempotency key propias | 202/statusUrl, comando durable y replay, progresión real de worker y filas de intención/operación/trabajo/resultado. CONSULTAR para consultar statusUrl es independiente de OPERAR. |
| Backfill/resume | Intervalo máximo de cinco IDs confirmados, límites de página y archivos aprobados; estado apto para reanudar | Aceptación durable, checkpoint/progreso real tras reinicio, OCR/Office nativos cuando corresponda. No efectuar barrido masivo ni habilitar workers generales sobre ámbitos ajenos. |

Antes de cada comando se guardarán esquema, IDs, revisiones, estado y hash SHA256 de las filas y archivos afectados. Cada intercambio registrará método, URL, cuerpo, identificador de cuenta sin credencial, fecha, correlación, status, headers permitidos y JSON recibido; las capturas SQL usarán una conexión independiente. Guardar auditoría y snapshots antes de cualquier limpieza. Si una fila cambió concurrentemente, detener la restauración y registrar el conflicto: no sobrescribir cambios ajenos ni borrar auditoría.

La evidencia final se alojará en Evidencias/E2E con comandos, entradas, salidas, database-before/database-after, resultado de limpieza/restauración y hashes de fuentes/binarios. Las ejecuciones sintéticas de E2E-R y las pruebas SQL aisladas conservarán su clasificación separada. Los casos sin datos o condiciones aptas quedarán bloqueados y mantendrán SCRUM-509 abierto.

El diagnóstico HTTP existente ya confirmó por login normal uid 141/IdUsuarioDa 4 y uid 136/IdUsuarioDa 8. La sesión 141 conserva gd.manager.configuracion y recibe 403 en las nueve APIs; 136 también recibe 403. Las cuatro consultas documentales observadas devuelven 500/STORAGE_PROCESSING_SCOPE_MISSING. Las filas de procesamiento comparadas no cambiaron. Esto acredita el diagnóstico y denegaciones, no la aceptación positiva sobre documentos reales. Para catálogo, prerrequisito y emisión/revocación desde la misma fuente, revisar el [plan RBAC/login](Plan-RBAC-Login.md), todavía sin ejecutar.
