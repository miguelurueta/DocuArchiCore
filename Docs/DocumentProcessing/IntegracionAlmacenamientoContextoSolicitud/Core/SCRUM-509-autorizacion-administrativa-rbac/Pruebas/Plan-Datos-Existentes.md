# Plan de E2E sobre datos existentes — SCRUM-509

Estado al 2026-12-16: los dos SQL de SCRUM-509 ya se aplicaron por instrucción del usuario y el nuevo login de 141 emite las tres capacidades. El E2E-D positivo y la autorización del conjunto documental siguen pendientes; la aplicación SQL y el diagnóstico de lectura no sustituyen esa aceptación.

La [inspección real](../Evidencias/Preflight/datos-existentes.json) conserva nueve SELECT y sus resultados en la base local docuarchi, MySQL 5.1.37. CORRESPO contiene 1691 filas. Los IDs 10079, 10078, 10077, 10076 y 10075 son candidatos, pendientes de confirmar procedencia, gabinete, versión, archivo original y ACL; su mera existencia no demuestra que sean documentos de negocio adecuados. Los actores 136 y 141 están activos, sin que ello autorice concederles capacidades ni ejecutar comandos sobre sus datos.

| Precondición | Hallazgo y acción requerida |
|---|---|
| Catálogo administrativo | Aplicado: CONSULTAR/CONFIGURAR/OPERAR, IDs 23/24/25, concedidos expresamente a ADMINISTRADOR (ID 1), actor 141. COMMIT comprobado desde otra conexión; [entradas/salidas](../Evidencias/Sql/Aplicacion-Docuarchi-20261216T211914Z-concesiones/RESUMEN.md). |
| Operaciones durables | Tabla creada por el usuario y estructura operativa verificada; comentario documental vacío. GET operation retorna 404 controlado. [Evidencia posterior](../Evidencias/tabla453-verificada-20261217.json). Sin DDL ejecutado por el agente; no repetir el CREATE original. |
| Políticas existentes | Tras E2E-A existe únicamente su override propio CORRESPO, en inherit/sin pausa, revisión 8. No representa una política de negocio preexistente para E2E-D. |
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

El diagnóstico anterior al SQL confirmó por login normal uid 141/IdUsuarioDa 4 y uid 136/IdUsuarioDa 8, con 403 en las nueve APIs y 500/STORAGE_PROCESSING_SCOPE_MISSING en las consultas documentales. Se conserva como evidencia histórica.

Después de aplicar los dos SQL, la [comprobación con nuevos logins](../Evidencias/E2E/Diagnostico-Existente/scrum509-post-sql-login-01eb71dd-55f6-4f7d-98ee-c51710cc5329/resultado.json) observó 25 intercambios HTTP: 141 recibió las tres capacidades y 136 ninguna. Las cuatro lecturas administrativas de 141 superaron la guarda y devolvieron 500/STORAGE_PROCESSING_SCOPE_MISSING; las de 136 conservaron el 403. Las cuatro consultas documentales devolvieron el mismo error de scope. No hubo comandos autenticados de escritura y las filas de procesamiento comparadas no cambiaron. No es aceptación positiva ni la cadena completa de asignación/revocación por API; revisar el [plan RBAC/login](Plan-RBAC-Login.md), pendiente de esa ejecución acotada.

La [comprobaci?n adicional con scope propio](../Evidencias/E2E/Diagnostico-Existente/scrum509-scope-readonly-2026b097-d82b-4f86-abf4-808dc11c2943/resultado.json) complet? 14 intercambios, sin escrituras de procesamiento: login real de 141 y GET policy/GET intents respondieron 200; la sesi?n 136 recibi? 403 en las cuatro lecturas administrativas. GET intent devolvi? 404 esperado en el scope vac?o y GET operation devolvi? 500/STORAGE_PROCESSING_DATABASE_FAILED, pendiente de su prerrequisito estructural. BaseScopes/DA se configur? solo en el entorno del host propio, ya detenido; no se modificaron appsettings ni la API de Visual Studio. No se leyeron documentos en esta comprobaci?n y no constituye E2E-A completo ni E2E-D de negocio.

Actualización 2026-12-17: [E2E-A aprobado](../Evidencias/E2E/A/scrum509-e2ea-a3698b57483d4b7c/README.md), separado de la aceptación documental. Se comprobaron originales y XML de los cinco candidatos; 10075/10076 tienen 861 páginas y 869.209.903 bytes cada uno. Los tres candidatos pequeños no tienen intenciones existentes. El contrato de backfill pagina y recorre hasta el máximo del gabinete. Por aclaración del usuario, implementar nuevos límites queda fuera de SCRUM-509; la propuesta de crear una dependencia por esa mejora se retira. [Hallazgos y delimitación](Hallazgos-E2E-D.md). Los casos no aptos se documentan sin ejecutar un barrido no autorizado ni aplicar DDL adicional.

## Lecturas verificadas el 2026-12-17

Se ejecutaron dos recorridos de solo lectura con las cuentas existentes 141/136/140: CORRESPO 10077/10078/10079 y PROTOCOLO 5006/5007/5009. Total: 54 intercambios, seis logins normales, doce GET anónimos 401, treinta GET autorizados 200 y seis GET denegados 404. En PROTOCOLO, IdUsuarioDa 3 (actor 140) carece de relación de lectura; IdUsuarioDa 4/8 (141/136) tienen permiso de usuario. La consulta SQL independiente predijo cada resultado. Esto completa 6.11 para lectura de estado e invisibilidad, con y sin capacidades administrativas. Todos los documentos autorizados devolvieron excluded y las búsquedas total=0: no acredita extracción ni texto indexado.

[Resultados, entradas/salidas, SQL y hashes](../Evidencias/E2E/lecturas-existentes-20261217.json). Las filas comparadas y los metadatos documentales no cambiaron; ambos hosts propios se detuvieron. Swagger real verificó once operaciones y nueve permisos. Se mantiene pendiente el plan de escrituras, política/pausa y comandos durables de E2E-D; no hay ampliación funcional de backfill.

El inventario adicional de solo lectura encontró cuatro filas en PROTOCOLO (5006–5009, diecisiete páginas) y originales TIF/XML presentes. Es un candidato para revisar el contrato de backfill existente sobre todo un gabinete pequeño; no es autorización de procesamiento ni certificación de compatibilidad/extracción. No se disparó ningún comando ni se aplicó el DDL pendiente de SCRUM-453.

## Prerrequisito resuelto tras la creación informada por el usuario

La tabla de operaciones es compatible para el repositorio inspeccionado, con una diferencia documental de comentario. Se ejecutaron catorce HTTP de solo lectura/login; 404 de operación ausente y 403 sin permiso, filas comparadas sin cambios. No equivale a comandos durables ejecutados. El [plan concreto PROTOCOLO](Plan-E2ED-PROTOCOLO.md) identifica las cuatro filas, cuentas, límites, ventana exclusiva DA, persistencia y restauración antes de autorizar escrituras.

## E2E-D ejecutado — 2026-12-17

[Resultado real de PROTOCOLO](../Evidencias/E2E/D/scrum509-e2ed-751992b03c8c47d08336f555411d89f5/README.md): siete escenarios/106 HTTP/tres logins normales. Backfill/replay/reinicio/checkpoint/resume y timeout nativo/retry completados; jobs 230/130 conservados, intentos 1→2, mismo snapshot de configuración. Texto 5009 ready y búsqueda positiva con 141/136; 140 recibe 404 por ACL. Backfill completed con uno procesado y tres fallos de formato ya identificados en los conjuntos .00000; no se afirma extracción de los cuatro documentos ni se amplía el contrato. Política propia restaurada a inherit/sin pausa/revisión 5; cinco eventos auditados, huellas de filas previas y originales iguales, host detenido y derivados conservados. Los dos intentos previos de preflight se conservan separados, con cero HTTP y ninguna escritura.

Los E2E-R/A/D ya tienen ejecución; aprobación OpenSpec, publicación, integración y full_reconstruct final permanecen pendientes.
