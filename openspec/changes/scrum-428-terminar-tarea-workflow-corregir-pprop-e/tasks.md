## 1. Baseline y preparación

- [x] 1.1 [S] Registrar commits, estado y archivos inspeccionados. Área/archivos: `evidence/exploration-baseline.json`, `refinement.md`. Origen: D-10, RQ-10. Verificación: hashes de fuentes exploradas y límites del checkout documentados; no constituye prueba runtime.
- [x] 1.2 [S] Inventariar suites y runners reutilizables. Área/archivos: `evidence/e2e-inventory.json`, `refinement.md`. Origen: D-08, RQ-09. Verificación: inventarios locales ejecutados para SCRUM-428 y workflow, sin login ni escrituras de negocio.
- [ ] 1.3 [S] Preparar handoff de cada repo afectado y verificar AGENTS anidados. Área/archivos: `refinement.md`, raíces Models/Repository/Services/Api. Origen: D-10, RQ-11. Verificación: handoff incluye ruta absoluta ERR-01..08, D/RQ, rutas, commits y evidencia requerida.
- [ ] 1.4 [M] Revalidar consumidor y contrato serializado previo al cambio. Área/archivos: API `WorkflowTaskTerminationsController.cs`, React `appResponseError.ts`, `Clienteaxios.ts`. Origen: D-07, RQ-07. Verificación: baseline HTTP/casing/status y resultado de búsqueda del consumidor/reintentos registrados sin afirmar integración inexistente.

## 2. Modelos internos y evaluador

- [ ] 2.1 [S] Añadir correlación opcional al comando interno. Área/archivos: `../MiApp.Models/Models/Workflow/Terminar/CompleteWorkflowTaskModels.cs`. Origen: D-04, RQ-05. Verificación: constructores/consumidores previos compilan sin nuevo campo JSON ni cambio de clave/hash.
- [ ] 2.2 [M] Definir transporte interno seguro de diagnóstico. Área/archivos: `../MiApp.Models/Models/Workflow/Terminar/WorkflowTerminationDiagnostic.cs` propuesto. Origen: D-03, RQ-03. Verificación: el modelo no depende de DTOs/HTTP/proveedor ni serializa excepciones o documentos.
- [ ] 2.3 [M] Conservar razón interna de evaluación documental. Área/archivos: Services `WorkflowDocumentRequirementEvaluator.cs`. Origen: D-01, RQ-01. Verificación: missing, duplicate, indeterminate y unsatisfied son distinguibles sin analizar textos y sin alterar lectores existentes.
- [ ] 2.4 [M] Extender pruebas del evaluador para todas sus razones. Área/archivos: `tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/WorkflowDocumentRequirementEvaluatorTests.cs`. Origen: D-01, RQ-01. Verificación: reglas deshabilitadas no requieren lectores; satisfacción continúa y rechazos conservan razones tipadas, incluidos resultados mixtos.

## 3. Preparación y propagación al servicio

- [ ] 3.1 [S] Añadir estado y propiedades aditivas de preparación. Área/archivos: Services `CompleteWorkflowTaskService.cs` tipos iniciales. Origen: D-01, RQ-01. Verificación: valores anteriores del enum permanecen iguales y constructores existentes reciben colecciones vacías por defecto.
- [ ] 3.2 [M] Corregir rechazo documental de la rama Final. Área/archivos: Services `WorkflowTerminationPreparationResolver.cs` finalRequirementResult. Origen: D-01, RQ-02. Verificación: devuelve incumplimiento o configuración con causa; no PreparationUnavailable por esos casos.
- [ ] 3.3 [M] Corregir rechazo documental de la rama Normal. Área/archivos: Services `WorkflowTerminationPreparationResolver.cs` requirementResult. Origen: D-01, RQ-02. Verificación: misma precedencia y preservación que Final, sin cambiar otros Unavailable ni políticas de destino.
- [ ] 3.4 [M] Probar preparación Normal/Final y precedencia mixta. Área/archivos: `WorkflowTerminationPreparationResolverTests.cs`. Origen: D-01, RQ-02. Verificación: rechazos esperados conservan violaciones; Allowed=false inconsistente bloquea y satisfacción mantiene plan.
- [ ] 3.5 [M] Propagar violaciones y diagnóstico al resultado del servicio. Área/archivos: Services `CompleteWorkflowTaskService.cs` ToServiceStatus y retorno de preparación. Origen: D-01, RQ-01. Verificación: causas llegan a RuleViolations/diagnóstico y no invocan UoW, eventos de escritura ni notificación.
- [ ] 3.6 [M] Clasificar fallos previos a transacción con etapa conocida. Área/archivos: Services `CompleteWorkflowTaskService.cs` replay/preparación/topología/eventos. Origen: D-03, RQ-04. Verificación: excepción conocida/desconocida produce diagnóstico seguro del punto real; cancelación se propaga.

## 4. Fábrica HTTP y sanitización

- [ ] 4.1 [M] Proyectar diagnóstico controlado en Metadata existente. Área/archivos: Services `Errors/WorkflowTerminationErrors.cs`. Origen: D-03, RQ-03. Verificación: Stage/Operation/TechnicalCode/TechnicalDetail se construyen con valores permitidos, conservando descriptor principal y message.
- [ ] 4.2 [M] Proyectar detalles documentales permitidos después del principal. Área/archivos: Services `WorkflowTerminationErrorResponseFactory`. Origen: D-02, RQ-03. Verificación: máximo seis detalles únicos/estables, Code/Field/textos permitidos y ningún modelo interno publicado.
- [ ] 4.3 [M] Probar sanitización previa al truncado y contrato de fábrica. Área/archivos: `WorkflowTerminationErrorResponseFactoryTests.cs`. Origen: D-02, D-03, RQ-04. Verificación: payloads extensos/sensibles no se reflejan en respuesta/logs; se conserva primer error y límite de 300 caracteres.

## 5. Correlación y mapping

- [ ] 5.1 [S] Registrar contexto de correlación en DI Workflow. Área/archivos: API `WorkflowTerminarServiceCollectionExtensions.cs`. Origen: D-04, RQ-05. Verificación: resolución scoped única y sin duplicados, sin registros directos nuevos en Program.
- [ ] 5.2 [M] Resolver RequestId una vez en el controller y mapearlo como dato server-only. Área/archivos: API `WorkflowTaskTerminationsController.cs`, Services `CompleteWorkflowTaskMapping.cs`. Origen: D-04, RQ-05. Verificación: comando recibe el ID HTTP y payload hash/request DTO permanecen iguales.
- [ ] 5.3 [M] Alinear normalización de RequestId con el contexto existente. Área/archivos: Services `WorkflowTerminationErrorResponseFactory`, API `RequestCorrelationContext.cs` como referencia. Origen: D-04, RQ-05. Verificación: ID válido con punto o longitud extrema no se regenera y candidato inseguro no se refleja.
- [ ] 5.4 [M] Corregir correlación de logs y eventos del comando. Área/archivos: Services `CompleteWorkflowTaskService.cs`, WithServerResolvedOperation/Intention y CreateEventContext. Origen: D-04, RQ-05. Verificación: logs usan RequestId, reconstrucciones conservan CompanyId/RequestId y no registran clave completa.
- [ ] 5.5 [M] Probar mapping, DI e independencia del replay. Área/archivos: `CompleteWorkflowTaskMappingTests.cs`, `WorkflowTerminarDependencyInjectionTests.cs`, `CompleteWorkflowTaskServiceTests.cs`. Origen: D-04, RQ-05. Verificación: misma clave/payload con RequestId distintos conserva una intención y un efecto; respuesta y logs se correlacionan.

## 6. Error principal y rollback secundario

- [ ] 6.1 [M] Preservar evidencia secundaria en UoW MySQL. Área/archivos: Repository `WorkflowTransitionUnitOfWork.cs`. Origen: D-05, RQ-06. Verificación: fallo de rollback queda diferenciado sin sustituir principal ni alterar conexión/transacción.
- [ ] 6.2 [M] Preservar evidencia secundaria en UoW SQL Server. Área/archivos: Repository `SqlServerWorkflowTransitionUnitOfWork.cs`. Origen: D-05, RQ-06. Verificación: conserva la misma semántica principal/secundaria y cancelación que MySQL.
- [ ] 6.3 [M] Mapear causa primaria y secundaria en el servicio. Área/archivos: Services `CompleteWorkflowTaskService.cs` catches transaccionales. Origen: D-05, RQ-06. Verificación: concurrencia/negocio conservan su Code y Metadata distingue rollback fallido; no se afirma rollback exitoso.
- [ ] 6.4 [M] Probar principal/secundario, cancelación y disposición por proveedor. Área/archivos: `WorkflowTransitionUnitOfWorkTests.cs`, `CompleteWorkflowTaskServiceTests.cs`, suite SQL Server existente. Origen: D-05, RQ-06. Verificación: fallo de escritura+rollback no oculta causa; OperationCanceledException sigue siendo cancelación y recursos se liberan.

## 7. HTTP integrado y compatibilidad

- [ ] 7.1 [M] Añadir host del POST en Production reutilizando WebApplicationFactory. Área/archivos: `tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/WorkflowTerminationErrorHostingTests.cs` propuesto, patrón `WorkflowPreviewHostingTests.cs`. Origen: D-08, RQ-08. Verificación: POST atraviesa routing/autorización/serializador reales, con autenticación de prueba declarada y logs capturados.
- [ ] 7.2 [M] Ejecutar matriz HTTP de requisitos y causas técnicas. Área/archivos: host anterior. Origen: D-01, D-03, RQ-02, RQ-08. Verificación: unsatisfied=422 y missing/duplicate/indeterminate=409, con detalles seguros en Production y cero escrituras; lectores controlados identificados como dobles.
- [ ] 7.3 [M] Verificar correlación y datos sensibles por HTTP/logs. Área/archivos: host anterior. Origen: D-03, D-04, RQ-04, RQ-05. Verificación: header/meta/logs coinciden incluso replay; secretos/SQL/rutas/textos extensos y clave completa no aparecen.
- [ ] 7.4 [M] Ejecutar regresión de contratos existentes. Área/archivos: suites `WorkflowTaskTerminationsControllerTests`, `CompleteWorkflowTaskServiceTests`, `WorkflowManagedDestinationResolverTests`, `WorkflowManagedResponseEvaluatorTests`. Origen: D-06, D-07, RQ-07. Verificación: permisos, token obsoleto, selección, códigos de respuesta requerida/incompleta/aprobación, atomicidad, éxito y replay conservan contrato.
- [ ] 7.5 [M] Verificar helper/cliente React con respuestas capturadas. Área/archivos: React `shared/api/appResponseError.ts`, `api/Clienteaxios.ts`, evidencia propia SCRUM-428. Origen: D-07, RQ-07. Verificación: funciones reales conservan primer UserMessage/Code/RequestId y rechazo 409/422/503; documentar ausencia del consumidor POST sin atribuirle reintentos no observados.

## 8. Persistencia y E2E reales

- [ ] 8.1 [S] Comprobar precondiciones del entorno aislado. Área/archivos: `Tools/e2e-agent`, fixture MySQL/Testcontainers existente y host Production. Origen: D-08, RQ-09. Verificación: login real, proveedor, esquema y propiedad de fixtures disponibles, sin imprimir secretos ni cerrar tareas productivas.
- [ ] 8.2 [M] Preparar fixtures propios reutilizando infraestructura Workflow. Área/archivos: `Tools/e2e-agent/src/workflowLiveFixtures.js`, patrones runners 379/418/419/421. Origen: D-08, RQ-09. Verificación: IDs/conectores de prueba aislados, snapshots reproducibles y limpieza comprobable sin alterar configuración compartida.
- [ ] 8.3 [M] Añadir runner live específico con activación explícita. Área/archivos: `Tools/e2e-agent/test/scrum428WorkflowTerminationErrors.live.e2e.test.js`, `package.json`. Origen: D-08, RQ-09. Verificación: utiliza auth/httpClient/MySQL existentes y no simula respuestas aprobadas ni requiere habilitación implícita.
- [ ] 8.4 [M] Ejecutar E2E real de lector ausente y ausencia de escrituras. Área/archivos: runner SCRUM-428. Origen: D-06, D-08, RQ-02, RQ-06, RQ-09. Verificación: POST=409 en API real y consultas antes/después muestran origen/estados/sucesoras/auditoría/idempotencia/outbox sin cambios.
- [ ] 8.5 [M] Ejecutar E2E real de éxito Normal/Final y replay. Área/archivos: runner SCRUM-428 y patrón SCRUM-379. Origen: D-04, D-08, RQ-05, RQ-09. Verificación: sin reglas habilitadas se confirma persistencia esperada y replay con otra correlación no duplica efectos.
- [ ] 8.6 [M] Ejecutar regresión gestionada con persistencia real. Área/archivos: runner SCRUM-428 y SCRUM-418. Origen: D-06, D-08, RQ-07, RQ-09. Verificación: rechazos RESPONSE_* mantienen Code/HTTP y cero efectos; si fixture no existe registrar bloqueo sin PASS ficticio.
- [ ] 8.7 [M] Ejecutar regresión de rollback con MySQL real y verificar residuos E2E. Área/archivos: `WorkflowTerminationMySqlIntegrationTests.cs`, runner SCRUM-428. Origen: D-05, D-08, RQ-06, RQ-09. Verificación: fallo de escritura revierte datos y todas las filas propias de cada escenario se limpian; separar pruebas SQL Server ejecutadas de no ejecutadas.

## 9. Documentación técnica de esta implementación

- [ ] 9.1 [S] Documentar resumen, requerimientos y cambios por repositorio. Área/archivos: `Docs/Workflow/Terminar/Core/SCRUM-428-propagacion-diagnostico-errores/{README,01-Resumen,02-Modelo-De-Requerimientos,03-Cambios-Tecnicos}.md`. Origen: D-09, RQ-10. Verificación: enlaces a cortes previos y matriz D/RQ reflejan sólo SCRUM-428.
- [ ] 9.2 [M] Documentar funciones y contratos con significado de Code. Área/archivos: carpeta propia `04-Funciones.md`, `05-Contratos-Api.md`. Origen: D-02, D-09, RQ-03, RQ-10. Verificación: parámetros/retornos, matriz causa→Code/HTTP, Metadata y capturas reales están distinguidos de ejemplos propuestos.
- [ ] 9.3 [S] Documentar compatibilidad del consumidor y límites. Área/archivos: carpeta propia `06-Documento-Tecnico-Frontend.md`, `09-Riesgos-Y-Compatibilidad.md`. Origen: D-07, D-09, RQ-07, RQ-10. Verificación: explica cambio observable 503→409/422, primer error, reintentos realmente observados y consumidor/lectores ausentes.
- [ ] 9.4 [M] Registrar pruebas ejecutadas, observabilidad y evidencia sanitizada. Área/archivos: carpeta propia `07-Pruebas.md`, `08-Observabilidad.md`, `evidencias/`. Origen: D-08, D-09, RQ-08, RQ-09, RQ-10. Verificación: comando/entorno/commits/IDs propios/resultado y limitaciones por escenario, incluyendo snapshots y correlación; ningún pendiente como passed.
- [ ] 9.5 [S] Dibujar secuencia y clases finales del transporte de errores. Área/archivos: carpeta propia `Diagramas/01-Secuencia.md`, `Diagramas/02-Clases.md`. Origen: D-09, RQ-10. Verificación: diagramas coinciden con tipos/capas reales y distinguen correlación de idempotencia.

## 10. Revisión e integración

- [ ] 10.1 [M] Ejecutar build y suites focales de los proyectos afectados. Área/archivos: proyectos Models/Repository/Services/Api y `tests/TramiteDiasVencimiento.Tests`. Origen: D-08, D-10, RQ-08, RQ-11. Verificación: resultados reales registrados y fallos/skips explicados, sin considerar compilación como aceptación E2E.
- [ ] 10.2 [M] Completar revisión arquitectónica del código definitivo. Área/archivos: `architecture-review.json.apiErrorReview`. Origen: D-09, D-10, RQ-11. Verificación: exactamente ERR-01..08 con explicación, código/prueba/resultado SHA256 vigente, comandos ejecutados y commits revisados; pendientes bloquean aprobación.
- [ ] 10.3 [M] Sincronizar dependencias y reconstruir integración con SHAs definitivos. Área/archivos: `sync.md`, `orchestration-state.json`, `build-manifest.json`. Origen: D-10, RQ-11. Verificación: manifest reconstruye el conjunto revisado en el orden del PR Plan, sin dependencias supuestamente implementadas desde baselines explorados.
- [ ] 10.4 [S] Publicar según gates nativos y entregar pruebas/documentación/riesgos. Área/archivos: flujo `opsxj:orchestrate:publish`. Origen: D-10, RQ-11. Verificación: PRs asociados y validaciones reales trazables; no cerrar ni archivar antes de cumplir el flujo. <!-- opsxj:post-publish -->
