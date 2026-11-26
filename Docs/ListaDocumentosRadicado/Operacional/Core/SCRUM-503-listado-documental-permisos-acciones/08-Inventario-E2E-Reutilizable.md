# SCRUM-503 — Inventario de E2E existentes y decisión de reutilización

Revisión del 2026-11-25. Inventarios ejecutados en modo `local_read_only` y código inspeccionado estáticamente. No se ejecutaron runners, login, API, SQL, Docker ni lectura de configuración privada. La presencia de una prueba no acredita su ejecución ni un PASS vigente para SCRUM-503.

Antecedentes: [plan de pruebas](07-Pruebas.md), [exploración](../../../../Architecture/ListaDcoumentosRadicado/Exploracion/2026-11-24-exploracion-listado-documentos-permisos-por-modulo.md) y tareas [6.5 y 6.7–6.14](../../../../../openspec/changes/scrum-503-p-be-actualizar-listado-documental-permi/tasks.md). Conservar documentación y resultados históricos; las nuevas evidencias pertenecen a esta carpeta SCRUM-503.

## Descubrimiento automático y sus límites

Se ejecutó `npm.cmd --prefix Tools/e2e-agent run --silent e2e:inventory -- --scope <ámbito> --format json` para cuatro ámbitos. Resultados completos: [007](Evidencias/007-inventarios-reutilizacion-e2e.json).

| Ámbito | Resultado de esta captura |
|---|---|
| `SCRUM-503` | 4 referencias documentales; ningún runner específico detectado. |
| `lista-documentos` | 87 referencias: 84 documentales y 3 runners live. |
| `tipolog` | 204 referencias: 199 documentales y 5 runners live. |
| `contexto` | 1493 referencias: 1463 documentales, 29 runners live y 1 escenario declarado. |

Los ámbitos se solapan: no sumar resultados como pruebas únicas. La búsqueda textual amplia de `contexto` incluye funciones ajenas al listado. El inventario clasifica pruebas `.js` bajo `test/`; no detecta como runners los `run-scrum500-real*.cjs` de la raíz del agente, sus helpers `.cjs` ni las pruebas .NET. Se completó manualmente el inventario de estas fuentes, sin modificar la herramienta.

## Bases prioritarias para extender

| Fuente existente | Cobertura acreditada por inspección | Reutilización / ampliación para SCRUM-503 |
|---|---|---|
| [SCRUM-392 contexto y consulta](../../../../../Tools/e2e-agent/test/scrum392ContextoDocumental.live.e2e.test.js) | Login real, SQL para descubrir casos, GET contexto WF/RA, POST listado, tipo incompatible, radicado WF contradictorio, fuente inválida y ausencia de JWT. Usa `RUN_SCRUM392_CONTEXT_LIVE_E2E=1`. | Reutilizar para E2E-03/04. Parametrizar los casos dirigidos fijos y ampliar a los tres resolutores nuevos, aislamiento ENLASE, filas y total independientes. No usar su selección automática de datos como autorización del usuario. |
| [SCRUM-405 listado operacional](../../../../../Tools/e2e-agent/test/scrum405ListaDocumentosRadicadoOperacional.live.e2e.test.js) | WF/RA positivos, CanDelete, consulta sin borrado, gabinete/radicado contradictorios, scope no admitido, 401 y requestId. Login y lecturas MySQL reales. | Base principal de E2E-03/04: añadir IncludeConfig ambos modos, contexto independiente de CanDelete, descriptores por permiso, alias RA, filtros protegidos y conteo independiente. Su prueba positiva puede aceptar cero filas; SCRUM-503 necesita filas reales para acreditar capacidades. |
| [SCRUM-407 autorización WF](../../../../../Tools/e2e-agent/test/scrum407ListaDocumentosWorkflow.live.e2e.test.js) | Gestión de Respuesta/Inbox, asignación directa, tareas ajenas/grupales, historial que no concede acceso, actividad distinta, 401/403/409 y regresión RA. Snapshot antes/después de estados de tarea; resultado global falla o queda bloqueado si faltan casos. | Base de E2E-03/06/07 para acceso y regresión. Ampliar independencia de acciones, identidad entre módulos y observación de escrituras. El snapshot de tareas no acredita ausencia de toda escritura SQL/XML/física. |

Los runners 405/407 no tienen una guarda opt-in equivalente a la de 392: no lanzar `npm test` o todo `node --test` para hacer este inventario. Su reporte actual escribe en `Tools/e2e-agent/reports/scrum-405-*` y `scrum-407-*`; adaptar destino/identidad para conservar una corrida SCRUM-503 separada sin sobrescribir historia.

## Catálogo de tipologías: regresión complementaria

| Fuente | Uso y límite |
|---|---|
| [SCRUM-303](../../../../../Tools/e2e-agent/test/scrum303TipologiasDocumentales.live.e2e.test.js) | Catálogo real e IDs públicos canónicos, autenticación y datos no vacíos. Guarda `RUN_SCRUM303_LIVE_E2E=1`; complementar E2E-05, no sustituye PATCH. |
| [SCRUM-393](../../../../../Tools/e2e-agent/test/scrum393TipologiasObligatorias.live.e2e.test.js) | Compatibilidad legado/V2, obligatorio/único y resolución por contexto. Guarda `RUN_SCRUM393_LIVE_E2E=1`. No confundir lectura de GR con soporte de escritura en el PATCH WF/RA. |
| [Resolver de contexto SCRUM-304](../../../../../Tools/e2e-agent/test/tipologiasContextoResolver.live.e2e.test.js) | Consulta real de catálogo por referencias de contexto y errores de entrada; exige fixtures para escenarios obligatorios. Guarda `RUN_TIPDOC_CONTEXT_LIVE_E2E=1`; es catálogo, no el resolver de acceso documental ni una prueba de actualización. |

Los buscadores de catálogo recorren rangos de IDs: acotar y elegir datos con el usuario antes de ejecutar; no asumir disponibilidad de fixtures por encontrar estos archivos.

## SCRUM-500: doce runners concretos de tipología

Runners `.cjs` existentes, omitidos por la clasificación automática. Base para E2E-05; auxiliares de lectura, hashes, snapshots, auditoría e inspección XML son aprovechables. Las identidades, documentos, estados previos, host y manifiestos están vinculados al cierre SCRUM-500; requieren adaptación al entorno/commits/casos acordados y evidencia SCRUM-503. No desactivar las guardas para hacer pasar una prueba.

| Runner en `Tools/e2e-agent/` | Caso existente |
|---|---|
| `run-scrum500-real-ra.cjs` | Cambio RA sin expediente. |
| `run-scrum500-real-ra-expediente.cjs` | Cambio RA con expediente, índices y XML. |
| `run-scrum500-real-workflow-expediente.cjs` | Cambio WF con expediente, clasificación persistida, auditoría y XML. |
| `run-scrum500-real-workflow-cross-series.cjs` | Cambio WF entre series/subseries. |
| `run-scrum500-real-radicacion-noop.cjs` | No-op RA. |
| `run-scrum500-real-workflow-noop.cjs` | No-op WF. |
| `run-scrum500-real-radicacion-denied-carolina.cjs` | Denegación RA por permiso. |
| `run-scrum500-real-workflow-denied.cjs` | Denegación WF por permiso. |
| `run-scrum500-real-document-missing.cjs` | Documento inexistente. |
| `run-scrum500-real-documento-firmado.cjs` | Documento firmado. |
| `run-scrum500-real-expediente-cerrado.cjs` | Expediente cerrado. |
| `run-scrum500-real-withdrawal-required.cjs` | Retirada de tipología obligatoria rechazada. |

La inspección de argumentos muestra fases `check`/`preflight` y ramas de ejecución supervisada. Esas fases también pueden iniciar login y consultas; no se invocaron aquí. `--supervised` es una guarda técnica, no sustituye supervisión real. Los scripts auxiliares de preparación de firma/expediente temporal no son casos E2E de lectura ni quedan autorizados por este inventario.

## Fuentes complementarias y exclusiones

| Fuente | Decisión |
|---|---|
| [SCRUM-472 preparación de respuesta](../../../../../Tools/e2e-agent/test/scrum472PreparacionRespuesta.live.e2e.test.js) | Aprovechar patrón de login, contexto COR autorizado, recarga estable, 401/409 y snapshot acotado sin reasignación. No acredita permiso de firma COR sobre archivos; su salida actual apunta a documentación SCRUM-472 y debe separarse. Guarda `RUN_SCRUM472_LIVE_E2E=1`. |
| [SCRUM-428 diagnóstico HTTP](../../../../../Tools/e2e-agent/test/scrum428WorkflowTerminationErrors.live.e2e.test.js) | Reutilizar el patrón de API Production, autenticación real y MySQL desechable para E2E-07. Sus fixtures/fallos pertenecen a terminaciones WF y deben adaptarse al listado; no ejecutar DDL/fault injection en bases compartidas. Guarda `RUN_SCRUM428_LIVE_E2E=1`. Distinguir registros sintéticos aislados de prueba operacional con datos del usuario. |
| [SCRUM-490 ciclo documental](../../../../../Tools/e2e-agent/test/scrum490ContextoDocumental.live.e2e.test.js) | No reutilizar la suite completa: crea documentos y ejecuta un ciclo ajeno al alcance actual. Solo considerar captura HTTP/reconciliación como referencia; no añadir altas ni modificaciones de almacenamiento. Usa argumento `--live`. |
| [.NET HTTP SCRUM-500](../../../../../tests/TramiteDiasVencimiento.Tests/TipologiasDocumentalesActualizacionHttpTests.cs) | Base complementaria de contrato serializado, JWT y diagnóstico Production. Tiene dependencias de prueba; no presentarla como E2E operacional con datos reales. |
| [.NET inicio/permisos MySQL](../../../../../tests/TramiteDiasVencimiento.Tests/TipologiasDocumentalesActualizacionInicioSesionMySqlTests.cs) | Complementar E2E-02 con perfil, builder y token en entorno aislado. No sustituye login operativo real ni cubre aún las tres concesiones de firma nuevas. |
| [.NET borrado DB](../../../../../tests/TramiteDiasVencimiento.Tests/StorageDeleteDbIntegrationTests.cs) | Referencia de integración para preparar E2E-06; no prueba por sí sola DELETE HTTP con el actor y reglas del caso acordado. |
| [Integración SQL del listado](../../../../../tests/TramiteDiasVencimiento.Tests/ListaDocumentosRadicadosRepositoryIntegrationTests.cs) | Método vacío con `Fact(Skip=...)`; cobertura pendiente, no reutilizable como prueba que ya verifica aislamiento SQL. |

## Vacíos que la reutilización no resuelve

- E2E-02: nuevas firmas RA/MIG/COR, permisos granulares de versiones, maestros y emisión/renovación desde todos los inicios utilizados. Los decodificadores JWT de los runners leen payload; no sustituyen comprobación criptográfica. Complementar validación de firma/issuer/audience y aceptación HTTP autenticada.
- E2E-03: resolutores propios PR/DA/MIG, contradicciones y denegaciones; alias PRODUCCION→RA; ataque ENLASE/casing con contraste de filas y total.
- E2E-04: nuevas capacidades/descriptores, motivos seguros, independencia de CanDelete y ambos modos IncludeConfig. Prueba de navegador del consumidor es parte del prompt frontend separado.
- E2E-05: recomponer los casos concretos SCRUM-500 sin reutilizar automáticamente sus documentos ni reiniciar estados reales. Conservar PATCH limitado a WF/RA.
- E2E-06: autorizar los casos destructivos específicos de DELETE y completar política WF; ausencia de una E2E HTTP de borrado en esta selección no demuestra que no exista en todo el repositorio.
- E2E-07: diagnóstico del listado y ausencia de escrituras más allá de snapshots limitados. Contratos de firma/historial/versiones no conectados se comprueban por sus puertos, no como ejecución real de esas acciones.
- E2E-08: manifiesto de entorno/commits, consentimiento y supervisión, petición/respuesta sanitizadas, esperado/obtenido y efectos aplicables. Todo pendiente hasta ejecutar después de implementar.

Decisión: extender las tres bases de contexto/listado, reutilizar selectivamente catálogos y casos SCRUM-500 y adaptar el patrón aislado de errores. No crear otro arnés de autenticación/HTTP/MySQL ni ejecutar indiscriminadamente todas las suites. Inventario de fuentes, hashes y límites de esta revisión: [008](Evidencias/008-fuentes-inventario-reutilizacion-e2e.json).
