# SCRUM-428 — refinamiento quirúrgico

Fecha: 2026-10-23. Estado: planificación; producto y pruebas funcionales sin modificar. Contexto Jira original: commit `1dd98e835b0ece32be77c77c6428f83a86623d43`. Fuentes/commits/hashes explorados: `evidence/exploration-baseline.json`. Los números de línea son orientación de este checkout; revalidar antes de editar.

## Hallazgos que justifican el cambio

| Punto | Hallazgo observado | Decisión |
|---|---|---|
| Services `WorkflowDocumentRequirementEvaluator.cs:79-102` | Distingue Unsatisfied y configuración; falta/duplicación/indeterminado comparten Code y pierden la razón fina. | D-01: razón interna aditiva, sin lectores ficticios. |
| Services `WorkflowTerminationPreparationResolver.cs:113,187` | Ambos `!Allowed` devuelven Unavailable, sin violaciones. | D-01: corregir sólo esos rechazos Normal/Final. |
| Services `CompleteWorkflowTaskService.cs:56,88,239` | Preparación no tiene violaciones; Failure construye lista vacía. RuleFailure existente sí conserva lista. | Reutilizar resultado y estados, transportar causa desde preparación. |
| Services `Errors/WorkflowTerminationErrors.cs` | Catálogo ya ofrece ConfigurationIncomplete=409 y RuleValidationFailed=422; PreparationUnavailable=503. Fábrica sólo usa estado, omite RuleViolations y Metadata. | D-02/D-03: un catálogo, principal estable y detalles permitidos. |
| API controller y Services mapping | Controller crea GUID HTTP; servicio/eventos usan ClientRequestId como RequestId. Reconstrucciones de comando requieren revisión. | D-04: contexto existente y propiedad server-only, no cambiar identidad/hash. |
| API `Infrastructure/Observability/RequestCorrelationContext.cs` | Existe mecanismo scoped con header validado, TraceIdentifier y respuesta. Su formato difiere del regex de la fábrica Workflow. | Reutilizar y alinear normalización; no generar IDs distintos en capas. |
| Services `CompleteWorkflowTaskService.cs` | Preparación/topología/eventos fuera del try transaccional; catch genérico etiqueta Rollback. | D-03: etapa real y frontera segura, sin engullir cancelación. |
| Repository UoW MySQL/SQL Server | Ambas silencian fallo de rollback para preservar principal. | D-05: conservar principal y añadir secundario observable, sin rediseñar transacción. |
| Rama gestionada `ResolveManagedAsync/MapManagedFailure` | Tiene RESPONSE_REQUIRED/INCOMPLETE/APPROVAL_PENDING; no evalúa requisitos documentales manuales. | Regresión de puntos compartidos, sin imponer nuevas reglas. |
| API DI | Evaluador registrado; no lectores concretos encontrados en módulo. | Ausencia bloqueante correctamente representada; no implementar lectores. |
| React src | Sin matches de endpoint terminaciones/completeWorkflowTask/terminarTarea; helper y Axios compartidos presentes. | Registrar ausencia del consumidor; probar utilidades reales sin afirmar formulario probado. |

No se encontraron AGENTS raíz en los cinco satélites inspeccionados; comprobar archivos anidados antes de implementar. Core y API tienen cambios ajenos preservados. Git de React no permitió obtener SHA bajo el usuario sandbox por ownership: se conservan hashes de archivos leídos y se declara el límite, sin cambiar configuración global.

## Matriz de clasificación y compatibilidad

| Causa | Hoy | Resultado previsto | Evidencia exigida |
|---|---|---|---|
| Requisito incumplido Normal/Final | PREPARATION_UNAVAILABLE / 503 | RULE_VALIDATION_FAILED / 422 | Evaluador→preparación→servicio→HTTP Production, cero efectos. |
| Lector ausente/duplicado/indeterminado | PREPARATION_UNAVAILABLE / 503 | TRANSITION_CONFIGURATION_INCOMPLETE / 409 | Razón técnica distinguible y sin escrituras. |
| Configuración + incumplimiento | Lista perdida / 503 | Configuración principal / 409 | Todas las causas internas preservadas; detalles públicos filtrados. |
| Unavailable ajeno al defecto | PREPARATION_UNAVAILABLE / 503 | Sin cambio | Regresión del catálogo; no reclasificación indiscriminada. |
| Atomicidad no disponible | ATOMICITY_UNAVAILABLE / 503 | Sin cambio | HTTP y comportamiento del cliente. |
| Respuesta requerida/incompleta/aprobación | Códigos específicos / 409 | Sin cambio | Rama gestionada y persistencia sin efectos ante rechazo. |
| Token/versión obsoletos, permisos | Catálogo actual | Sin cambio | Contrato y regresión existente. |
| Causa técnica conocida/desconocida | Genérico o detalle descartado | Mismo Code/HTTP, diagnóstico seguro aditivo | Resultado sin excepción y excepciones antes/durante transacción. |
| Replay | Idempotencia persistida | Misma intención, nueva correlación HTTP | Una transición y efectos no duplicados. |

Prefijos completos están en design.md y catálogo existente; aquí se abrevian sólo para lectura. Nuevos TechnicalCode propuestos no se confunden con Code público. No hay capturas de respuestas corregidas todavía.

## Reutilización y matriz de pruebas

Base: `tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/`.

| Infraestructura existente | Extensión requerida |
|---|---|
| WorkflowDocumentRequirementEvaluatorTests | Seis requisitos, estados, ausente/duplicado/indeterminado, causas mixtas. |
| WorkflowTerminationPreparationResolverTests | Normal/Final, rechazo con causa y ausencia de plan ejecutable. |
| CompleteWorkflowTaskServiceTests | Cero UoW/notificación, causa, fallos sin excepción y antes del try, correlación/replay. |
| WorkflowTerminationErrorResponseFactoryTests | Principal + detalles permitidos; sanitización, Metadata, formatos de correlación. |
| CompleteWorkflowTaskMappingTests / ModelsTests / DtoContractTests | Campo interno no entra al request/hash y reconstrucciones conservan contexto. |
| WorkflowTaskTerminationsControllerTests / DependencyInjectionTests | Mantener regresión; no presentarlas como host HTTP. |
| WorkflowPreviewHostingTests | Reutilizar patrón WebApplicationFactory; nueva suite POST en Production, no reutilizar su entorno Development como evidencia Production. |
| WorkflowTransitionUnitOfWorkTests / SqlServerIntegrationTests | Principal/secundario/cancelación/disposición; separar dobles de proveedor y motor real. |
| WorkflowTerminationMySqlIntegrationTests | Testcontainers o conexión aislada, rollback y consultas reales; sus skips no equivalen a éxito. |
| Tools/e2e-agent runners 379/418/419/421 | API/login reales, éxito Final, modo gestionado, token/replay y clones técnicos. |
| Tools/e2e-agent/src/workflowLiveFixtures.js | Helpers compartidos de consulta, clonado, snapshots, limpieza y residueChecks. |

Comandos ejecutados en refinamiento:

```powershell
openspec.cmd status --change scrum-428-terminar-tarea-workflow-corregir-pprop-e --json
npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope SCRUM-428 --format json
npm.cmd --prefix Tools/e2e-agent run e2e:inventory -- --scope workflow --format json
```

Resultados del inventario: SCRUM-428 sin cobertura específica (0); workflow 826 coincidencias (807 documentación, 19 live_e2e). No significa 19 pruebas ejecutadas ni 826 escenarios cubiertos. El runner específico propuesto reutiliza las piezas anteriores, no crea otro framework.

Comandos previstos para implementación, todavía NO ejecutados:

```powershell
dotnet build DocuArchiCore.sln
dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter FullyQualifiedName~Workflow.Terminar --logger trx
# Tras crear el runner específico y preparar fixtures/host Production:
$env:RUN_SCRUM428_LIVE_E2E='1'
node --test Tools/e2e-agent/test/scrum428WorkflowTerminationErrors.live.e2e.test.js
```

Un lector Unsatisfied controlado en host Production acredita propagación HTTP, no evaluación con lector productivo inexistente. E2E con lector ausente y MySQL reales sí acredita clasificación y ausencia de efectos de ese caso. No habilitar reglas artificialmente satisfechas en producción para completar la matriz. No realizar pruebas de carga: no aportan verificación primaria al defecto; retries/replay sí están en alcance. Si fallan infraestructura o datos propios, registrar bloqueo reproducible, no ejecutar contra tareas productivas.

## Evidencia y handoff

Aplicabilidad: `existing_api_errors`, ERR-01..ERR-08 completos. En cada satélite incluir el enlace resuelto `D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore/Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md`, decisiones/requisitos asignados, archivos del PR, pruebas/comandos reales, hashes, commits y límites. No inferir herencia de AGENTS.

| Repo | D/RQ primarios | Resultado revisable |
|---|---|---|
| Models | D-03/04, RQ-03/05 | Tipos internos aditivos y consumidores compilables. |
| Repository | D-05/11, RQ-06/12 | Causa de consultas/escrituras y secundario de rollback sin cambio de SQL. |
| Services | D-01..06/11/12, RQ-01..06/12/13 | Propagación, descripciones, catálogo/fábrica, logs y cancelación. |
| API | D-04/07/08, RQ-05/07/08 | Contexto HTTP, mapping y host Production del mismo endpoint. |
| Core | D-07..12, RQ-07..13 | Suites, E2E, catálogo documental, contrato consumidor, docs propias e integración. |

Dependencias nativas del PR Plan se resuelven como baselines main de desarrollo; nunca como implementación SCRUM-428 ya terminada. Antes de publicar actualizar SHAs definitivos y evidencia; no reutilizar una revisión arquitectónica aprobada de otro SCRUM.

## Ampliación solicitada: ningún error sin descripción

La auditoría de consultas/registros confirma que `QueryResult.Cause` ya existe y se carga en GetAllAsync y SetFailure transaccional del motor. El defecto está en varios adaptadores que descartan Cause, envuelven sólo Message o arrojan una excepción genérica. TransitionConnectorResolver también pierde contexto en su catch. Evidencia con hashes: `evidence/database-error-audit.json`.

Esto amplía la corrección de Repository más allá del rollback: auditar consultas de tarea/identidad/conectores/actividad/destino/Radicación/idempotencia y registros de estado/cierre/auditoría/enlaces/idempotencia. Incluir notificación sin alterar su naturaleza posterior al commit. Mantener las funciones compartidas de consulta sin migrar GET preview ni modificar el motor global.

No equiparar consulta fallida con éxito sin filas. El caso DuplicateKey de reserva idempotente y las actualizaciones condicionales de cero filas tienen semántica propia y no deben romperse. Conservar la causa original interna no autoriza publicar Message/ErrorMessage crudos. Los errores técnicos conocidos deben describirse por operación y causa tipada, sin datos sensibles; el fallback sólo corresponde a causa realmente desconocida.

Se creó el catálogo técnico propio `Docs/Workflow/Terminar/Core/SCRUM-428-propagacion-diagnostico-errores/05-Contratos-Api.md`: 20 códigos públicos/HTTP/MetaStatus extraídos del catálogo runtime, descripciones legibles y acciones; 25 códigos técnicos propuestos separados del código ya implementado. Se detectaron caracteres deteriorados en descripciones runtime; restaurar su legibilidad queda pendiente, con verificación de consumidores antes de cambiar literales de message.

Tareas nuevas: 4.4..4.14 y 9.6. Son 59 tareas en total (2 de exploración completas, 57 pendientes), trazadas a D-01..12 y RQ-01..13. Código de producto sigue sin cambios y pruebas funcionales no ejecutadas.

## Criterio de salida del refinamiento

Diseño D-01..12 y requisitos RQ-01..13 trazados a tareas atómicas; impacto real por repo y orden explícito; catálogo/documentación técnica propia; pruebas reales y limitaciones definidas. Validación OpenSpec estricta, consistencia documental de códigos y auditoría de cobertura se registran en `evidence/refinement-validation.json`. Esa validación acredita los artefactos, no la corrección del error.
