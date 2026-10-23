## Context

SCRUM-428, TERMINAR-TAREA-WORKFLOW-CORREGIR-PPROP-ERRORES. Endpoint existente: `POST /api/workflow/tareas/{idTarea}/terminaciones`. Contexto original de Jira conservado en el commit de inicialización `1dd98e835b0ece32be77c77c6428f83a86623d43`. Referencias actuales: `refinement.md` y `evidence/exploration-baseline.json`.

El refinamiento original se conserva en refinement.md. Implementación y pruebas ejecutadas: carpeta técnica propia SCRUM-428, con revisión ERR-01..08 y reconstrucción final por manifiesto. No se crean controllers, tablas productivas ni DTOs públicos.

## Goals / Non-Goals

Conservar causa, clasificación y diagnóstico seguro, con correlación uniforme. Mantener autorización, selección manual/gestionada, concurrencia, idempotencia, replay, atomicidad y notificación posterior al commit. Excluir lectores faltantes, nuevas reglas, UI React, preview, DDL y cierre directo de Radicación SCRUM-422. Aplicar ERR-01..08 y OPSXJ_BACKEND_RULES dentro de las convenciones del módulo: DI en extensión modular, no registros nuevos directos en Program.

## Decisions

### D-01 — Transporte tipado documental (RQ-01, RQ-02)

Extender aditivamente `TrustedWorkflowTerminationPreparation` con violaciones y diagnóstico; añadir al final de su enum el estado de incumplimiento, sin renumerar valores. Estos tipos viven hoy en `MiApp.Services/Service/Workflow/Terminar/CompleteWorkflowTaskService.cs`; no moverlos entre ensamblados por esta corrección. Colecciones nuevas vacías por defecto, constructores existentes utilizables.

En los dos rechazos del evaluador de `WorkflowTerminationPreparationResolver`, preservar `Violations`. Precedencia determinista: si hay configuración incompleta, devolver `ConfigurationIncomplete`; de lo contrario incumplimiento reconocido → estado de incumplimiento → `RuleValidationFailed` del servicio. `Allowed=false` sin causa tipada reconocida bloquea como configuración inválida; nunca supone satisfacción. No decidir por textos ni cambiar todos los `Unavailable()` ajenos a este defecto.

Para distinguir lector ausente/duplicado/indeterminado, ampliar el resultado del evaluador con razones internas tipadas: hoy las tres causas comparten Code. Preservar información sin excepción y listas completas en memoria, incluso cuando haya causas mixtas.

### D-02 — Un catálogo público y detalle funcional permitido (RQ-02, RQ-03)

Extender `WorkflowTerminationErrorCatalog` y `WorkflowTerminationErrorResponseFactory`, sin catálogo público paralelo. El primer `errors[]` sigue siendo el descriptor principal. Mantener `message`, `Message`, `UserMessage`, `Type`, Code y MetaStatus del descriptor de cada estado; sólo cambia el descriptor de los rechazos documentales mal clasificados.

Después del primero, permitir hasta seis `AppError` documentales, deduplicados y ordenados por requisito. Code permitido: `WORKFLOW_RULE_VALIDATION_FAILED` o `WORKFLOW_TRANSITION_CONFIGURATION_INCOMPLETE`. Field permitido: `authorization`, `digitalSignatureAuthorization`, `copyStructure`, `assignCaseFile`, `digitalSignature`, `completeStructureCopy`. Textos funcionales controlados por código/requisito; no copiar Message/severity arbitrarios de violaciones ni serializar ConnectorRuleSet, objetos internos, IDs o contenido documental. Detalles desconocidos se omiten sin eliminar el principal. Reutilizar AppError; no modificar MiApp.DTOs.

### D-03 — Diagnóstico aditivo y seguro (RQ-03, RQ-04)

Reutilizar `AppMeta.Metadata`: Stage, Operation, TechnicalCode, TechnicalDetail. Archivo interno propuesto: `MiApp.Models/Models/Workflow/Terminar/WorkflowTerminationDiagnostic.cs`; no es modelo de tabla. Services selecciona descripciones controladas y la fábrica proyecta Metadata. No depender de clases de Expediente ni crear un sanitizador global por este corte.

Etapas permitidas: request, preparation, validation, topology, transaction, notification. Operaciones: bind-request, evaluate-document-requirements, resolve-managed-destination, resolve-topology, reserve-idempotency, close-source, create-state, update-radicacion, write-audit, complete-idempotency, commit, request-notification; publicar sólo el punto realmente conocido. La clasificación técnica no altera el Code público.

| Causa tipada | TechnicalCode propuesto | Detalle controlado |
|---|---|---|
| Incumplimiento | WORKFLOW_DOCUMENT_REQUIREMENT_UNSATISFIED | No se satisface un requisito documental obligatorio. |
| Lector ausente | WORKFLOW_DOCUMENT_READER_MISSING | No está disponible el validador de un requisito obligatorio. |
| Lectores duplicados | WORKFLOW_DOCUMENT_READER_AMBIGUOUS | Hay más de un validador para el requisito. |
| Resultado indeterminado | WORKFLOW_DOCUMENT_REQUIREMENT_INDETERMINATE | No se pudo determinar el cumplimiento del requisito. |
| Resultado inconsistente | WORKFLOW_DOCUMENT_EVALUATION_INVALID | La evaluación no entregó un resultado utilizable. |
| Timeout tipado | WORKFLOW_DEPENDENCY_TIMEOUT | Se agotó el tiempo de espera de una dependencia. |
| Fallo de persistencia tipado | WORKFLOW_PERSISTENCE_FAILED | Falló una operación de persistencia de la terminación. |
| Desconocida | WORKFLOW_UNEXPECTED_FAILURE | Ocurrió un fallo no clasificado al terminar la tarea. |

Esta tabla define valores nuevos propuestos, no salidas ya capturadas. Priorizar razones tipadas; no analizar mensajes del proveedor para detectar causas. Si sólo se conoce una etapa, conservarla sin inventar más precisión. Textos controlados antes del truncado (máximo 300 caracteres de TechnicalDetail), tanto en respuesta como en logs. Prohibir ex.Message/ex.ToString crudos, SQL, rutas, stack, connection strings, tokens y datos personales/documentales.

Los fallos anteriores al try transaccional (replay, preparación, resolución, topología y eventos) también deben producir diagnóstico seguro. Conservar cancelación como cancelación; no etiquetar por defecto todos los fallos como Rollback. Fallos de notificación posteriores al commit mantienen la alarma y el éxito ya confirmado.

### D-04 — Correlación HTTP independiente de intención (RQ-05)

Reutilizar `DocuArchi.Api/Infrastructure/Observability/IRequestCorrelationContext`; resolver una vez en el controller. Registrar TryAddScoped en `WorkflowTerminarServiceCollectionExtensions.cs` si es necesario. El contexto valida X-Correlation-ID, fija TraceIdentifier y header de respuesta. No duplicar mecanismos ni agregar registros directos a Program.

Añadir RequestId opcional/init al comando interno `CompleteWorkflowTaskCommand` en Models; propagar por una clave server-only de `CompleteWorkflowTaskMapping`. No añadirlo al request DTO, `WorkflowIdempotencyKey` ni `CreatePayloadHash`. Para llamadas internas sin HTTP resolver una correlación segura una vez en la frontera del servicio.

Alinear fábrica y contexto: hoy la fábrica acepta 8..96 caracteres sin punto, el contexto 1..128 con punto. No regenerar un ID válido después de escribir logs. Header inseguro no se refleja. Conservar RequestId y CompanyId al reconstruir comandos en `WithServerResolvedOperation`/`WithServerResolvedIntention`.

Reemplazar sólo usos de ClientRequestId que significan correlación en logs y WorkflowEventContext.RequestId. Mantener los que forman intención/idempotencia. Un replay es otra petición HTTP de la misma intención: puede llevar otro RequestId, no otro fingerprint, clave o efecto. No registrar la clave completa.

Registrar RequestId, Stage, Operation, ErrorCode público, MetaStatus y DurationMs del comando, más UsuarioId cuando esté resuelto y sea pertinente; WorkflowUserId debe identificarse como tal, sin asumir equivalencia con usuario de gestión. TechnicalCode/TechnicalDetail sólo controlados. No loguear cuerpos completos, claves o excepciones crudas. Mantener diagnóstico útil en respuesta Production sin exigir salida de consola React.

### D-05 — Rollback secundario sin perder causa principal (RQ-06)

Las UoW MySQL y SQL Server silencian errores de rollback. Registrar evidencia secundaria segura y transportarla si existe respuesta. Si se introduce un contenedor interno, sólo para fallo secundario: preservar la causa principal y reconocer sus tipos en Services antes de mapear estado. Concurrencia/negocio no se transforman en UnexpectedFailure por el contenedor. OperationCanceledException mantiene su semántica; registrar el secundario sin convertir cancelación en resultado de negocio.

Publicar RollbackFailed=true y código secundario controlado cuando esté disponible; diferenciarlo del TechnicalCode primario. No afirmar rollback exitoso si falló ni sustituir la causa al disponer recursos. Reutilizar sesiones/una conexión/transacción existentes. No crear compensaciones ni cambiar Dapper/SQL. Verificar ambos proveedores y la disposición de recursos.

### D-06 — Rechazo previo sin efectos (RQ-01, RQ-06)

Normal/Final salen antes de topología/UoW ante rechazo documental. Lecturas de replay existentes pueden ocurrir, pero no reserva de idempotencia, estados, sucesoras, auditoría de éxito, outbox ni notificación. Rama gestionada no ejecuta hoy el evaluador documental: conservar su comportamiento y sus códigos RESPONSE_REQUIRED/INCOMPLETE/APPROVAL_PENDING. No introducir reglas documentales nuevas en esa rama.

### D-07 — Contrato y consumidor observados (RQ-07)

Cambio observable documental: la matriz de requisitos pasa de 503 a 409/422. La ampliación D-11/RQ-12 también corrige el fallo técnico de la segunda resolución de conectores: ResolveAsync antes devolvía [] y el servicio lo presentaba como ConnectorUnavailable/409; ahora conserva la causa y devuelve UnexpectedFailure/500 con diagnóstico. Su único consumidor runtime encontrado es este comando; preview usa ResolveSelectionAsync y conserva su contrato. Mantener los demás HTTP/Code, request, éxito/replay y significado de message. No alterar 401 del middleware.

`Program.cs` configura PropertyNamingPolicy=null: conservar raíz success/message/data/errors/meta, miembros de AppError/AppMeta PascalCase y claves Metadata explícitas. Confirmar por HTTP serializado, no sólo leyendo DTOs.

No se encontró consumidor React del POST en `D:/imagenesda/React/DocuArchiCore.react/src`. El helper real `shared/api/appResponseError.ts` lee primer UserMessage, Code y RequestId, con soporte Pascal/camel. `api/Clienteaxios.ts` rechaza errores sin reintento automático; en Development 409 se registra como warning, 422/503 como error. Esto no acredita política de reintento de un formulario de terminación inexistente en el checkout.

Revisar de nuevo el consumidor al implementar; probar helper/cliente reales con respuestas capturadas sin modificar producto React. Si aparece un consumidor del POST, inventariar sus decisiones y probarlas. Declarar la ausencia en documentación, no inventar integración de UI ni prometer consola Production.

### D-08 — Reutilización de pruebas y E2E real (RQ-08, RQ-09)

Extender suites canónicas identificadas en refinement.md. Añadir host del POST reutilizando patrón WebApplicationFactory<DocuArchiApi::Program>, con Production, autenticación controlada explícita, JSON real y logger capturado. El host actual de preview usa Development; una llamada directa al controller no lo sustituye.

E2E en `Tools/e2e-agent/test/scrum428WorkflowTerminationErrors.live.e2e.test.js` (propuesto), reutilizando auth, httpClient, workflowLiveFixtures.js, mysqlQuery.ps1/mysqlExecute.ps1 y runners 379/418/419/421. Activación explícita, API/login reales y registros propios/clones técnicos. Snapshots y consultas antes/después, limpieza por IDs propios y verificación de residuos. No cerrar tareas productivas ni modificar conectores compartidos; configuración de requisitos sólo en fixtures aislados.

Límite: no se identificaron lectores concretos registrados. Unsatisfied/duplicado/indeterminado se prueban con lectores controlados en integración HTTP, identificados como dobles. E2E real verifica lector ausente, éxito sin requisitos habilitados, replay y rama gestionada según datos disponibles. No crear lectores productivos ficticios. Si aparece un lector real antes de implementar, ampliar cobertura; mientras no exista, no afirmar validación documental productiva completa. Docker/Testcontainers con registros reales es integración real; los dobles no lo son. Infraestructura faltante bloquea aceptación, no se convierte en PASS.

### D-09 — Documentación y evidencia por SCRUM (RQ-10, RQ-11)

Carpeta exclusiva `Docs/Workflow/Terminar/Core/SCRUM-428-propagacion-diagnostico-errores/`, enlazando 376/377/379/418/419/421. Entregar README, 01-Resumen, 02-Modelo-De-Requerimientos, 03-Cambios-Tecnicos, 04-Funciones, 05-Contratos-Api (catálogo Code y matriz antes/después), 06-Documento-Tecnico-Frontend, 07-Pruebas, 08-Observabilidad, 09-Riesgos-Y-Compatibilidad, diagramas de secuencia/clases y evidencias sanitizadas. Ejemplos propuestos separados de capturas reales.

`architecture-review.json.apiErrorReview`: scope existing_api_errors, razón y exactamente ERR-01..08. Sólo aprobar con explicación, código/prueba/resultado y hashes SHA256 vigentes, comandos ejecutados, resultados y commits revisados. Planificación permanece pendiente. Build, prompt-review y OpenSpec no son aceptación runtime.

### D-10 — Handoff y publicación (RQ-10, RQ-11)

Antes de editar revisar AGENTS raíz/anidados de cada área. Cada handoff incluye D/RQ, rutas, evidencia, commits y enlace absoluto a `D:/imagenesda/GestorDocumental/DocuArchiCore/DocuArchiCore/Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md`; AGENTS del coordinador no se hereda. Sin migración general de APIs.

Models → Repository → Services → API → Core, con adiciones/defaults compatibles y PRs sólo donde haya diff. Reconstrucción final fija SHAs reales; baselines explorados no equivalen a implementación. Si no se puede mantener compilación/contrato entre pasos, revisar estrategia antes de publicar. No usar revisión o manifest de planificación como prueba de código definitivo.

### D-11 — Ningún fallo sin descripción ni pérdida de causa de persistencia (RQ-12)

Todos los resultados fallidos de este comando y sus dependencias de consulta/registro deben tener Code estable y descripción funcional no vacía; el diagnóstico debe describir la operación fallida y la causa tipada conocida de forma segura. TechnicalDetail no puede ser null, vacío, un código repetido ni solamente «Error». Si el proveedor no entrega causa, explicar esa limitación y la operación fallida sin inventar una causa específica. message conserva su significado actual; no se usa para volcar excepciones. Algunos textos del catálogo vigente contienen caracteres deteriorados: restaurar legibilidad, conservando significado/Code/HTTP y verificando comparaciones literales del consumidor antes de cambiar message.

Reutilizar `QueryResult<T>.Cause` (internal, ya presente en Repository), ErrorKind/ErrorCode y ValidationErrors cuando existan. `DapperCrudEngine.GetAllAsync` y SetFailure transaccional ya preservan Cause. No ampliar su visibilidad pública, serializarla o reemplazar el motor para acceder a ella. Los adaptadores de Repository deben capturar ese contexto en una excepción/resultado interno tipado que conserve la causa; Services publica sólo su proyección controlada. No copiar result.Message/ErrorMessage crudos al log o respuesta.

Auditar todos los accesos efectivamente alcanzados por el POST: preparación/tarea, identidad/permisos compartidos, conectores, actividad/final, grupos/usuarios, destino virtual/gestionado, Radicación, idempotencia, estado, auditoría y consultas de notificación. `WorkflowPreviewRepositories` se incluye sólo en funciones compartidas invocadas por este comando; no rediseñar el endpoint GET preview. `TransitionConnectorResolver` actualmente captura Exception y devuelve UnexpectedFailure sin contexto: esa frontera también debe preservar diagnóstico. Los helpers de conversión que devuelven 0 se revisan como datos inválidos tipados, no se confunden automáticamente con fallo SQL.

Escrituras: DapperCrudWorkflowTransitionStores (estado, cierre, Radicación, enlace de respuesta, auditoría, reserva/completado de idempotencia); lectores directos MySQL/SQL Server deben envolver excepciones por tipo y operación sin ocultarlas. Al usar funciones compartidas, probar también sus consumidores anteriores. Sin SQL/DDL nuevo ni migración global del engine.

Distinguir tres resultados: consulta exitosa sin filas, incumplimiento funcional y operación de base de datos fallida. Success=false nunca se convierte en [], null, false o «no encontrado» como si la consulta hubiera sido exitosa. Cero filas después de Success=true mantiene las reglas existentes. Reserva duplicada de idempotencia es una excepción funcional intencional: sólo DuplicateKey en la reserva permite retornar null para releer/resolver la intención; otros fallos no se absorben. AffectedRows=0 bajo escritura condicional conserva concurrencia; multiplicidad inválida se describe como incumplimiento del contrato de persistencia sin fingir error del proveedor.

Mantener los Code/HTTP públicos anteriores para errores técnicos ajenos a la reclasificación documental; enriquecer su diagnóstico, sin transformarlos en ausencia de datos o incumplimiento del usuario. Clasificar proveedor por tipo/Number/SQLState disponibles: duplicidad, restricción relacional, objeto/columna inexistente, permisos, timeout/bloqueo o conexión, según corresponda y sin nombres físicos/SQL/valores. Conservar el contexto original interno para diagnóstico; no deducir por textos. Un fallback controlado sólo es válido si no existe causa más precisa disponible. Los TechnicalCode y operaciones específicos de lectura/escritura propuestos en 05-Contratos-Api.md amplían la lista de D-03 y tienen prioridad sobre el fallback genérico de persistencia.

Pruebas deben inducir resultados fallidos SIN excepción del motor y excepciones de lectura/escritura, hasta HTTP/logs. Confirmar que Cause disponible no desaparece en wrapper, resolver, servicio o fábrica, y que no se expone cruda. Lo mismo aplica a fallos posteriores al commit: mantener éxito con alarma de notificación y describir la alarma, sin afirmar que falló la escritura confirmada.

### D-12 — Catálogo documentado y verificable (RQ-13)

Crear ahora `Docs/Workflow/Terminar/Core/SCRUM-428-propagacion-diagnostico-errores/05-Contratos-Api.md` con catálogo público extraído del código vigente y diagnóstico técnico propuesto, claramente separados. Cada Code público debe tener significado, HTTP, descripción funcional, acción recomendada y origen; cada TechnicalCode debe describir causa/operación y su relación con el error principal. Añadir escenarios de registro/consulta, concurrencia, idempotencia, datos vacíos, rollback y alarma post-commit.

La implementación debe actualizar el catálogo con las salidas realmente capturadas y pruebas de consistencia: todos los códigos emitidos del comando y detalles/advertencias documentales cuentan con descripción no vacía y entrada documentada; no basta añadir un código genérico para aprobar cobertura. Mantener fuente runtime única en el catálogo/fábrica existentes, sin generar un segundo catálogo ejecutable desde Markdown. Nuevos valores técnicos quedan propuestos hasta implementarlos. El catálogo distingue 401 del middleware (sin cambiar su contrato aquí) de errores AppResponses propiedad del comando y de alarmas de éxito.

## Risks / Trade-offs

- Configuración precede incumplimiento en causas mixtas; código desconocido bloquea sin falsa precisión.
- Correlación puede romperse por formatos distintos aun con ID seguro; probar header, respuesta y logs.
- Contenedores de rollback pueden cambiar catches y cancelación; cubrir por proveedor.
- Sin consumidor POST localizado ni lectores reales: no acreditar formularios o validaciones productivas ausentes.
- E2E, Production y regresiones de implementación quedan pendientes; infraestructura se comprobará al implementar.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Topology template: none

Final integration PR: DocuArchiCore

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.Models | bridge | repo_build | none | adiciones internas compatibles |
| 2 | MiApp.Repository | implementation | repo_build | MiApp.Models | causa de lecturas/escrituras y rollback secundario por proveedor |
| 3 | MiApp.Services | implementation | repo_build | MiApp.Models, MiApp.Repository | causa tipada, diagnóstico y regresión |
| 4 | DocuArchi.Api | consumer | repo_build | MiApp.Services | HTTP Production, correlación y DI |
| 5 | DocuArchiCore | final_integration | full_reconstruct | MiApp.Models, MiApp.Repository, MiApp.Services, DocuArchi.Api | pruebas reales, compatibilidad, docs y revisión ERR-01..08 |
