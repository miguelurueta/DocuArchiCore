# SCRUM-503 — Inventario y plan inicial de verificación

Estado: diseño de pruebas. Ninguna prueba funcional, HTTP, SQL o de mutación ha sido ejecutada para esta implementación.

## Comandos realmente ejecutados

| Comando | Resultado observado | Evidencia |
|---|---|---|
| `npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope SCRUM-503 --format json` | exit 0; modo local_read_only; 0 hallazgos y sin cobertura específica | [002](Evidencias/002-inventario-e2e-scrum503.json) |
| `npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope lista-documentos --format json` | exit 0; 85 referencias: 82 documentales y 3 runners live | [003](Evidencias/003-inventario-e2e-listado.json) |
| `openspec.cmd validate scrum-503-p-be-actualizar-listado-documental-permi --strict` | exit 0; estructura OpenSpec válida, sin aceptación runtime | [004](Evidencias/004-validacion-refinamiento-estatico.json) |

Los archivos JSON se conservaron mediante la misma CLI con `--silent` para capturar JSON completo. El inventario enumera recursos; no ejecuta runners, login, APIs o SQL.

La revisión de enlaces detectó destinos relativos al prompt original dentro del design generado desde Jira. Se rebasaron 19 apariciones en el design local, sin editar el prompt ni la exploración histórica. El control estático final contrasta enlaces, JSON ilustrativo y hashes de las 28 fuentes y de los dos archivos privados. No es el validador DOC de Roslyn ni sustituye pruebas de comportamiento.

## Reutilización elegida

- `Tools/e2e-agent/test/scrum392ContextoDocumental.live.e2e.test.js`: contexto.
- `Tools/e2e-agent/test/scrum405ListaDocumentosRadicadoOperacional.live.e2e.test.js`: listado operacional; inspeccionado su uso de autenticación/consulta real.
- `Tools/e2e-agent/test/scrum407ListaDocumentosWorkflow.live.e2e.test.js`: contexto Workflow.
- Reutilizar esas bases y los recorridos propios SCRUM-500; extender solo los casos que la semántica de SCRUM-503 requiera. No crear un arnés paralelo por ausencia de coincidencia literal con el ticket.
- Toda E2E real se ejecutará con supervisión del usuario, entorno/casos acordados y resultados esperado/observado. No reutilizar automáticamente documentos reales previos ni modificar concesiones para hacer pasar un caso.
- Los fixtures/dobles contractuales no acreditan un ejecutor real de firma, historial o versiones. Identificar cada resultado por su tipo de ejecución.

## Vacío existente confirmado

`tests/TramiteDiasVencimiento.Tests/ListaDocumentosRadicadosRepositoryIntegrationTests.cs` contiene un Fact vacío con Skip por MySQL/Testcontainers. No acredita integración SQL. Las pruebas unitarias que capturan QueryOptions no reemplazan la lectura independiente de filas y total en dos radicados del mismo gabinete.

## Matriz mínima pendiente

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
| Eliminación | Política RA confirmada; maestro WF frente a UG e identidades; documento principal/sustituto, firmas y expediente; coherencia con DELETE existente. |
| ERR | Causa conocida/desconocida, fallo sin excepción, sanitización antes de truncar, correlación y Production; estabilidad de status/message/Code de cada fachada. |
| LEG/DOC | Inventario incremental de métodos y revisión semántica; diagramas/firmas/casos contra fuentes actuales y reporte local vigente. |

Build, unit/contract/DI, MySQL aislado y E2E quedan pendientes: todavía no hay implementación que validar. Q-01/Q-02/Q-03 y las fuentes/contratos pendientes de historial/versiones condicionan sus casos. No se ha atribuido PASS a la implementación desde el inventario o documentación.
