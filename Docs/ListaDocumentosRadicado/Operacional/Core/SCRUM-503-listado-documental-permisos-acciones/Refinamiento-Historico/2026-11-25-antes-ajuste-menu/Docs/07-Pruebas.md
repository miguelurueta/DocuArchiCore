# SCRUM-503 — Inventario y plan inicial de verificación

Estado: diseño de pruebas. Ninguna prueba funcional, HTTP, SQL o de mutación ha sido ejecutada para esta implementación.

La revisión posterior de [historial/versiones](09-Historial-Versiones-Permisos.md) sí ejecutó siete consultas SQL de metadatos DA/WF ([009](Evidencias/009-esquema-historial-versiones.json)), sin leer filas de negocio ni modificar datos. Es inspección de esquema; no constituye integración SQL funcional, login o E2E. Casos adicionales de identidad/maestros y permisos propuestos se detallan en el documento 09 y la tarea 6.15.

Tras el usuario informar aplicación de los scripts aprobados, se ejecutaron dos consultas de metadatos DA/WF usando el verificador 02. La [evidencia 015](Evidencias/015-verificacion-metadatos-permisos-aplicados.json) confirma nueve columnas (ocho DA y una WF), tipo INT, NOT NULL y DEFAULT 0. No se consultaron valores de permisos de usuarios, no hubo DDL/DML por el agente ni login/pruebas HTTP/E2E; esta verificación no certifica emisión JWT o autorización funcional.

## Comandos realmente ejecutados

| Comando | Resultado observado | Evidencia |
|---|---|---|
| `npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope SCRUM-503 --format json` | exit 0; modo local_read_only; 0 hallazgos y sin cobertura específica | [002](Evidencias/002-inventario-e2e-scrum503.json) |
| `npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope lista-documentos --format json` | exit 0; 85 referencias: 82 documentales y 3 runners live | [003](Evidencias/003-inventario-e2e-listado.json) |
| `openspec.cmd validate scrum-503-p-be-actualizar-listado-documental-permi --strict` | exit 0; estructura OpenSpec válida, sin aceptación runtime | [004](Evidencias/004-validacion-refinamiento-estatico.json) |

Los archivos JSON se conservaron mediante la misma CLI con `--silent` para capturar JSON completo. El inventario enumera recursos; no ejecuta runners, login, APIs o SQL.

La revisión de enlaces detectó destinos relativos al prompt original dentro del design generado desde Jira. Se rebasaron 19 apariciones en el design local, sin editar el prompt ni la exploración histórica. El checkpoint histórico 004 contrastó enlaces, JSON ilustrativo y hashes de las 28 fuentes y de los dos archivos privados antes de las decisiones posteriores. No certifica los documentos modificados después, no es el validador DOC de Roslyn ni sustituye pruebas de comportamiento.

## Reutilización elegida

Revisión ampliada solicitada por el usuario: [08-Inventario-E2E-Reutilizable.md](08-Inventario-E2E-Reutilizable.md). Se reejecutó la CLI para `SCRUM-503`, `lista-documentos`, `tipolog` y `contexto`; la [evidencia 007](Evidencias/007-inventarios-reutilizacion-e2e.json) conserva salidas completas. El análisis manual incorpora doce runners `.cjs` SCRUM-500 que la herramienta no clasifica, precondiciones, límites de cobertura y cambios necesarios. Estas ejecuciones fueron solo inventarios, no pruebas live.

- `Tools/e2e-agent/test/scrum392ContextoDocumental.live.e2e.test.js`: contexto.
- `Tools/e2e-agent/test/scrum405ListaDocumentosRadicadoOperacional.live.e2e.test.js`: listado operacional; inspeccionado su uso de autenticación/consulta real.
- `Tools/e2e-agent/test/scrum407ListaDocumentosWorkflow.live.e2e.test.js`: contexto Workflow.
- Reutilizar esas bases y los recorridos propios SCRUM-500; extender solo los casos que la semántica de SCRUM-503 requiera. No crear un arnés paralelo por ausencia de coincidencia literal con el ticket.
- Toda E2E real se ejecutará con supervisión del usuario, entorno/casos acordados y resultados esperado/observado. No reutilizar automáticamente documentos reales previos ni modificar concesiones para hacer pasar un caso.
- Los fixtures/dobles contractuales no acreditan un ejecutor real de firma, historial o versiones. Identificar cada resultado por su tipo de ejecución.

## Vacío existente confirmado

`tests/TramiteDiasVencimiento.Tests/ListaDocumentosRadicadosRepositoryIntegrationTests.cs` contiene un Fact vacío con Skip por MySQL/Testcontainers. No acredita integración SQL. Las pruebas unitarias que capturan QueryOptions no reemplazan la lectura independiente de filas y total en dos radicados del mismo gabinete.

## Matriz mínima pendiente

El refinamiento incorpora [criterios CA-01..CA-14 y trazabilidad](13-Plan-Tareas-Y-Aceptacion.md) y [plan de integración frontend](06-Documento-Tecnico-Frontend.md). La negociación ausente/1/2/no soportada, capacidades por fila, configuración/vacío y compatibilidad de handlers se verifican en 6.3/6.10 y en la entrega FE correspondiente. Los ejemplos JSON y la evidencia estática 019 no acreditan esas pruebas; ninguna tarea runtime se cierra durante esta preparación.

Las tareas ejecutables se registran en [tasks.md](../../../../../openspec/changes/scrum-503-p-be-actualizar-listado-documental-permi/tasks.md), 6.7–6.14. Todas permanecen pendientes; la tarea 6.5 completada solo acredita inventario.

| Caso | Tarea | Alcance y evidencia |
|---|---|---|
| E2E-01 | 6.7 | Preparación de runners, entorno/casos reales y supervisión acordados; manifiesto sanitizado de precondiciones. |
| E2E-02 | 6.8 | Login/JWT reales, permisos por módulo y firma nueva, maestros, renovación y denegaciones cruzadas. |
| E2E-03 | 6.9 | Todos los resolutores incluidos y regresiones de alias/GR/Consulta; aislamiento ENLASE, filas y total frente a SQL independiente. |
| E2E-04 | 6.10 | Respuesta real Dynamic UI en ambos modos; contrato compatible con el consumidor. No equivale a E2E de navegador del prompt frontend. |
| E2E-05 | 6.11 | Tipología WF/RA con catálogo/PATCH reales, efectos persistidos y restricciones. Casos y mutaciones sujetos a acuerdo del usuario. |
| E2E-06 | 6.12 | Regresión de eliminación/maestros sobre datos expresamente acordados; separar ejecutores no conectados de E2E reales. |
| E2E-07 | 6.13 | HTTP/diagnóstico Production controlado, compatibilidad y ausencia de escrituras al evaluar/listar; evidencia ERR. |
| E2E-08 | 6.14 | Informe por escenario con esperado/obtenido, resultado y efectos; sin atribuir PASS a inventarios/dobles o casos omitidos. |

No se ejecutan estos casos sin la supervisión solicitada. Los escenarios de fault injection y las mutaciones se limitan al entorno y datos acordados. Los contratos de firma/historial/versiones sin API ejecutora conectada deben verificarse por puertos/dobles, sin presentarlos como operaciones reales ni rebajar la cobertura exigida a las APIs que sí se modifican.

| Grupo | Verificación que deberá ejecutarse |
|---|---|
| Aislamiento H01 | ENLASE y aliases/casing admitidos no cambian contexto; mismas garantías en filas y conteo; consulta/operacional, paginación y scope. |
| Identidad | CanDelete=false conserva SourceModule coherente, gabinete y ID canónicos; no confundir radicado, inventario, editor, fila visual o versión. |
| Contrato Dynamic UI | Todas las opciones autorizadas con descriptor completo, razones y estado de integración; IncludeConfig true/false; sin autorización no hay opción nueva operable. |
| Permisos/JWT | 0/1/perfil ausente, permiso exclusivo por módulo, maestro general sin normal, WF directo y Gestor, JWT firmado/validado y uno/varios perm; renovación real y tokens antiguos sin inferencias. |
| Propiedad | Actor, dueño de archivo, dueño de versión y tarea distintos; maestros por fuente; cambio de propietario entre lectura/ejecución; sin identidad privada en el motivo. |
| Lectura pura | Evaluación no inicia PATCH, SQL/XML de escritura, gestión física o auditoría funcional; fallo técnico distinguido de rechazo conocido. |
| Tipología | WF/RA reales, catálogo→PATCH exacto, null/omisión/positivo, no-op, retirada permitida/prohibida, firmas/expedientes/unicidad y errores; conservar tarea y selección. |
| Ejecución pendiente | Firma/historial/reemplazo/versiones contra puertos de pruebas, cancelación, error y resultado tardío; nunca éxito simulado en producción. H03 antes de conectar PDF real. |
| Eliminación | Verificar CanDelete y descriptor del listado contra el pipeline moderno vigente y su contrato; conservar políticas actuales. No crear esquemas, redefinir reglas o exigir cambios al DELETE. Ejecución real adicional solo sobre casos acordados con supervisión. |
| ERR | Causa conocida/desconocida, fallo sin excepción, sanitización antes de truncar, correlación y Production; estabilidad de status/message/Code de cada fachada. |
| LEG/DOC | Inventario incremental de métodos y revisión semántica; diagramas/firmas/casos contra fuentes actuales y reporte local vigente. |

Build, unit/contract/DI, MySQL aislado y E2E quedan pendientes: todavía no hay implementación que validar. Q-01 añade casos de resolución Producción/DocuArchi/Migración, denegaciones y regresión del alias PRODUCCION→RA y de CONSULTA. Q-02 exige regresión de la regla actual de eliminación RA. Q-03 exige firma propia RA/MIG/COR: denegación por defecto, concesión explícita, aislamiento entre módulos y JWT sin herencia WF/GD, además de emisión en los inicios de sesión utilizados. Las fuentes/contratos de historial/versiones y caracterización de maestros siguen pendientes. No se atribuye PASS de implementación al inventario o documentación.
