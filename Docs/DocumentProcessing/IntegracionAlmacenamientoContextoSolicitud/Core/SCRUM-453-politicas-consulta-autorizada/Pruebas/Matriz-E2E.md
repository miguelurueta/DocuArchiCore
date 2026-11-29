# Matriz E2E aprobada — SCRUM-453

Estado: once casos y tres flujos ejecutados y correctos con API/DB/proveedores reales. Evidencia por caso: [resultado](../Evidencias/E2E/resultado.json); comandos, niveles y límites en [07-Pruebas](../07-Pruebas.md). La aprobación del diseño se conserva separada del resultado runtime. Prefijo de todas las rutas: `/api/document-processing/storage`.

## Flujos compartidos

| Flujo | Objetivo | Casos |
|---|---|---|
| F-01 | Configurar política base, override, herencia y pausa | E2E-01 a E2E-03 |
| F-02 | Consultar intenciones y operar recuperación/reprocesamiento durable | E2E-04 a E2E-09 |
| F-03 | Almacenar → extraer con OCR/Office → leer texto y buscar con autorización | E2E-10 y E2E-11 |

Los casos comparten preparación de datos y pueden realizar varias peticiones. Cada endpoint conserva su propio resultado y evidencia; que un flujo termine correctamente no sustituye las aserciones de sus endpoints.

## Cobertura por endpoint

| Caso | Endpoint | Objetivo y resultado esperado | Alternativas obligatorias | Evidencia de integración |
|---|---|---|---|---|
| E2E-01 | GET /policy | 200; leer base y gabinete, comprobar modo efectivo/herencia, revisión, límites y pausa contra la política persistida | Gabinete inválido:400; sin permiso admin:403; no revelar políticas de otra base | Respuesta HTTP serializada y comparación de política base/override; lectura sin escrituras |
| E2E-02 | PUT /policy | 200; guardar política válida con revisión nueva y auditoría antes/después en la misma transacción | Revisión vencida:409 sin nueva auditoría; perfil/límites inválidos:400; sin permiso:403 | Dos competidores reales con misma revisión: una escritura ganadora y un conflicto; consultar DB y releer por E2E-01 |
| E2E-03 | PUT /pause | 200; pausar/despausar con revisión; pausa efectiva respeta base/override | Revisión vencida:409; sin permiso:403; despausar no inicia backfill masivo implícito | Worker real no despacha pendientes afectados al pausar; un trabajo ya iniciado puede terminar; lectura del texto previo y originales conservados |
| E2E-04 | GET /intents | 200; listado filtrado por gabinete/documento/estado con total y páginas coherentes del ámbito autenticado | Estado/página inválidos:400; sin permiso:403; IDs homónimos de otro gabinete/base no se mezclan | Intenciones generadas por almacenamiento/worker real y consulta persistida independiente del total; sin snapshots técnicos ni texto |
| E2E-05 | GET /intents/{intentId} | 200; identidad, versiones y estado reales de una intención del ámbito | Inexistente o fuera de base:404; sin permiso:403; nunca devolver intención ajena | Transiciones observadas con worker detenido y luego activo; ausencia de rutas físicas y snapshots privados |
| E2E-06 | POST /intents/{intentId}/retry | 202, operationId/statusUrl/Location; failed recuperable vigente queda registrado para ejecución durable; replay equivalente conserva operación | Misma clave con payload distinto o revisión vencida:409; completed/cancelled/obsolete/no recuperable:409; ajeno:404 | Fallo real provocado de proveedor y recuperación controlada; con worker detenido el POST no extrae; al arrancar ejecuta sin jobs duplicados; comando/transición atómicos |
| E2E-07 | POST /backfills | 202 y operación durable de gabinete; worker recorre documentos confirmados, omite extracción vigente y guarda checkpoint | batchSize inválido:400; clave reutilizada con payload distinto:409; permiso insuficiente:403; política pausada conserva operación pausada | Documentos históricos de prueba con archivos físicos; replay devuelve misma operación; reinicio conserva checkpoint, contadores e intenciones sin duplicación |
| E2E-08 | GET /operations/{operationId} | 200; kind, estado, gabinete, revisión, contadores y checkpoint opaco corresponden a la operación real | Inexistente/fuera de base:404; sin permiso:403; no exponer rutas, SQL, payload canónico ni claves privadas | Leer operación de retry y de backfill aceptada/pausada/en ejecución/finalizada según fixture; checkpoint comprobado tras reinicio; GET no despacha |
| E2E-09 | POST /operations/{operationId}/resume | 202/Location; reanudar operación recuperable desde checkpoint con expectedRevision e idempotencia | Estado no recuperable, revisión vencida o payload distinto con misma clave:409; ajena:404; pausa vigente no debe ejecutar trabajo | Pausar/interrumpir backfill real, restaurar condiciones, reanudar y repetir petición; conservar avance y misma operación del replay sin repetir documentos |
| E2E-10 | GET /documents/{documentId}/text | 200; tras almacenamiento/extracción real devolver disponibilidad, versión, fragmentos, archivo lógico y página conocida de PDF escaneado, PDF textual y DOCX | Invisible/ajeno:404; distinguir pending/excluded/partial/failed/unsupported/obsolete; permiso revocado bloquea; OCR apagado conserva lectura autorizada vigente | Texto esperado en fixtures, hashes de originales intactos y referencias enlazadas a extracción exacta; reemplazo del conjunto invalida texto viejo; GET con workers detenidos no altera jobs/intenciones |
| E2E-11 | GET /search | 200; búsqueda literal por gabinete devuelve solo coincidencias autorizadas vigentes; total exacto, orden estable y paginación coherente | Consulta/límites/presupuesto inválidos:400; gabinete sin acceso no revela resultados; comodines escapados y SQL no interpretado | Coincidencias permitidas y denegadas intercaladas, mismo ID en gabinetes/bases distintas, revocación, versión sustituida, OCR apagado y workers detenidos; resultados y total se filtran antes de paginar |

La búsqueda sin documento concreto sobre un gabinete con acceso válido puede devolver 200 con total cero. No usar este caso para ocultar un rechazo de autorización o un fallo de extracción conocido. En lectura directa, documento no visible conserva 404 conforme al contrato anti-enumeración. Las nueve rutas administrativas exigen permiso administrativo; ese permiso no reemplaza la autorización documental de las dos rutas textuales.

## Preparación y controles comunes

- API real en Production, autenticación JWT y serializadores reales; no sustituir servicios, repositorios, workers ni proveedores por mocks en estos flujos.
- MySQL compatible con el despliegue 5.1, almacenamiento físico y motores OCR/Office reales. Se permiten fixtures sintéticos reproducibles; no ejecutar sobre bases de negocio ni usar su contenido documental en evidencias.
- Base(s) y directorios de prueba aislados, gabinete canónico acreditado, actor administrativo y `IdUsuarioDa` diferenciados; permisos de grupo/usuario persistidos y revocados durante la prueba. Si existe ACL fina del origen, probarla antes de conteos; no inventar permisos por documento inexistentes en el despliegue.
- Para cruces de base, dos ámbitos de prueba con metadatos propios y el mismo identificador local; nunca aceptar alias/tenant del body como autoridad. Para gabinete, dos gabinetes con documentos de IDs coincidentes y permisos diferentes.
- Los 11 endpoints deben comprobar autenticación real (401 sin credencial); los 9 administrativos, además 403 sin permiso. Las lecturas textuales deben comprobar denegación por permiso persistido/revocación con el mismo token aún válido, evitando atribuir la revocación a un token nuevo.
- En comandos, distinguir aceptación HTTP de terminación del worker: observar estados durables y esperar con tiempo máximo solo dentro del runner. Detener/reiniciar únicamente el host de prueba. No detener la API local del usuario ni modificar sus configuraciones.
- Causas conocidas/desconocidas, fallo sin excepción, compensación secundaria cuando exista, sanitización antes de truncar y correlación con logs se verifican además mediante pruebas HTTP focales Production de ERR-01..08. No trasladar toda inyección de fallos al E2E ni certificar errores solo por un happy path.
- Limpiar bases/directorios propios y registrar resultado de limpieza aun cuando falle un caso; preservar evidencia sanitizada, hashes de fixtures/originales y commits exactos.

## Evidencia y criterio de cierre

Cada caso E2E-01..11 debe producir un registro con caseId, flowId, verbo/ruta, fixture identificable sin contenido sensible, actor/ámbito de prueba, precondiciones, expected/observed, aserciones, estado passed/failed/skipped, tiempos, requestId y referencia a respuesta HTTP sanitizada. Añadir verificación durable pertinente y hashes/commits del código/runner; los secretos y JWT nunca se guardan. Un resumen puede agrupar varios registros para las variantes del mismo endpoint.

La aprobación exige los 11 casos ejecutados y aprobados, los tres flujos completos y los controles de seguridad/versión/idempotencia/concurrencia aplicables con resultado propio. Un skipped, una fila sin evidencia o un flujo incompleto impide declarar cobertura E2E completa o cerrar SCRUM-453. El baseline de SCRUM-452 y un PASS de OpenSpec no sustituyen esta ejecución. Conservar evidencia bajo `Evidencias/` y enlazarla desde `07-Pruebas.md` y la revisión arquitectónica; sin añadir tareas a CI por esta decisión documental.
