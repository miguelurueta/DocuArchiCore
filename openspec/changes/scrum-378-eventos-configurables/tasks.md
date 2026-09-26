## 1. Discovery y decisiones previas

- [x] 1.1 [S] Confirmar que SCRUM-378 implementa Prompt 04 sobre eventos configurables seguros para `Workflow/Terminar`, no ejecución de scripts legacy. Área/archivos: `openspec/changes/scrum-378-eventos-configurables/proposal.md`, Jira SCRUM-378. Origen: D-04, RQ-01. Verificación: alcance explícito en propuesta/diseño.
- [x] 1.2 [S] Registrar que D-02 está satisfecha por la semántica de conectores/reglas de Prompt 02 y que SCRUM-378 no reabre esa decisión. Área/archivos: `Docs/Architecture/Workflow/Terminar/Prompt/BackEnd/02-conectores-y-reglas.md`, `design.md`. Origen: D-02, RQ-01. Verificación: referencia documental en diseño.
- [x] 1.3 [S] Registrar que plugins excepcionales quedan deshabilitados hasta aprobación funcional específica. Área/archivos: `design.md`, `09-Riesgos-Y-Compatibilidad.md`. Origen: D-04, RQ-02. Verificación: riesgo/decisión documentada y sin tareas de ejecución dinámica.
- [x] 1.4 [S] Registrar que notificaciones se publican sólo como intención desacoplada/outbox y no usan SMTP/repositorio legacy. Área/archivos: `Docs/Architecture/Workflow/Terminar/Prompt/BackEnd/06-notificaciones-y-outbox.md`, `design.md`. Origen: D-07, RQ-03. Verificación: diseño excluye envío directo de correo.
- [x] 1.5 [S] Confirmar repos impactados y rutas canónicas antes de implementar. Área/archivos: `DocuArchi.Api/Controllers/Workflow/Terminar/`, `MiApp.DTOs/DTOs/Workflow/Terminar/`, `MiApp.Models/Models/Workflow/Terminar/`, `MiApp.Services/Service/Workflow/Terminar/`, `MiApp.Repository/Repositorio/Workflow/Terminar/`, `tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/`. Origen: RQ-04. Verificación: rutas existentes listadas en diseño.

## 2. Especificación OpenSpec

- [x] 2.1 [M] Convertir el spec genérico en requisitos testables para catálogo, eventos previos, outbox posterior, dispatcher, errores y sanitización. Área/archivos: `openspec/changes/scrum-378-eventos-configurables/specs/jira-scrum-378/spec.md`. Origen: RQ-01..RQ-09. Verificación: `openspec.cmd validate scrum-378-eventos-configurables --strict`.
- [x] 2.2 [M] Actualizar `design.md` con estrategia multi-repo compatible, orden de PRs y límites de no-alcance. Área/archivos: `openspec/changes/scrum-378-eventos-configurables/design.md`. Origen: D-02, D-04, D-07, RQ-04. Verificación: diseño identifica repos, rutas, dependencias y gates.
- [x] 2.3 [S] Documentar el modelo lógico de persistencia requerido para catálogo/outbox antes de codificar repositorios. Área/archivos: `design.md`, `Docs/Workflow/Terminar/Core/SCRUM-378-eventos-configurables/03-Cambios-Tecnicos.md`. Origen: RQ-05. Verificación: campos mínimos, índices únicos, lease y backoff definidos.

## 3. Modelos y contratos internos

- [x] 3.1 [M] Crear modelos tipados de eventos, fases, capacidades, aprobación y estados de outbox. Área/archivos: `MiApp.Models/Models/Workflow/Terminar/`. Origen: RQ-01, RQ-02, RQ-05. Verificación: build de `MiApp.Models` y tests de invariantes.
- [x] 3.2 [M] Crear contratos de entrada/salida para `BeforeTransitionResult`, violaciones estructuradas, payload mínimo e idempotency key. Área/archivos: `MiApp.Models/Models/Workflow/Terminar/`. Origen: RQ-02, RQ-06. Verificación: tests validan Code/UserMessage y ausencia de secretos/payload documental.
- [x] 3.3 [S] Confirmar si DTOs HTTP cambian; si no cambian, registrar explícitamente que el cliente no envía handler, assembly, tipo ni payload arbitrario. Área/archivos: `MiApp.DTOs/DTOs/Workflow/Terminar/`, `Docs/Workflow/Terminar/Core/SCRUM-378-eventos-configurables/05-Contratos-Api.md`. Origen: RQ-07. Verificación: contrato HTTP sin nuevos campos peligrosos.

## 4. Repositorios y persistencia

- [x] 4.1 [M] Crear contrato de catálogo para resolver eventos aprobados por fase, versión, propietario, capacidades y feature flag. Área/archivos: `MiApp.Repository/Repositorio/Workflow/Terminar/`. Origen: RQ-01, RQ-04. Verificación: tests de evento inexistente/deshabilitado/no aprobado/capacidad inválida.
- [x] 4.2 [M] Crear contrato de outbox para persistir intents dentro de `WorkflowTransitionScope`. Área/archivos: `MiApp.Repository/Repositorio/Workflow/Terminar/`. Origen: RQ-03, RQ-05. Verificación: test asegura que la persistencia requiere scope transaccional.
- [x] 4.3 [M] Implementar reclamación/lease parametrizada para dispatcher con compare-and-swap. Área/archivos: `MiApp.Repository/Repositorio/Workflow/Terminar/`. Origen: RQ-05, RQ-08. Verificación: test de dos workers reclama sólo uno.
- [x] 4.4 [M] Implementar deduplicación por evento, transición, versión e idempotency key. Área/archivos: `MiApp.Repository/Repositorio/Workflow/Terminar/`. Origen: RQ-05, RQ-08. Verificación: test de reintento no duplica integración.
- [x] 4.5 [S] Documentar cualquier consulta Dapper especializada que no use CRUD genérico y justificarla frente a `DapperCrudEngine + QueryOptions`. Área/archivos: `Docs/Workflow/Terminar/Core/SCRUM-378-eventos-configurables/03-Cambios-Tecnicos.md`. Origen: RQ-05. Verificación: revisión arquitectónica sin hallazgo bloqueante.

## 5. Servicios, handlers y dispatcher

- [x] 5.1 [M] Crear `IWorkflowEventCatalog` que valide aprobación, fase, capacidad, feature flag y bloqueo de plugins no aprobados. Área/archivos: `MiApp.Services/Service/Workflow/Terminar/`. Origen: RQ-01, RQ-04. Verificación: tests de rechazo funcional sanitizado.
- [x] 5.2 [M] Crear `IBeforeTransitionHandler` y pipeline previo determinista, sólo lectura y cancellable. Área/archivos: `MiApp.Services/Service/Workflow/Terminar/`. Origen: RQ-02. Verificación: tests de permitido, veto, timeout/error y cero mutaciones.
- [x] 5.3 [M] Crear `IAfterTransitionHandler`, `ICompensableIntegrationHandler` y registry por allowlist, sin reflection ni código enviado por cliente. Área/archivos: `MiApp.Services/Service/Workflow/Terminar/`. Origen: RQ-01, RQ-03, RQ-04. Verificación: tests rechazan handler inexistente y plugin no aprobado.
- [x] 5.4 [M] Crear dispatcher de outbox con ejecución idempotente, reintento, dead-letter y resultado sanitizado. Área/archivos: `MiApp.Services/Service/Workflow/Terminar/`. Origen: RQ-03, RQ-05, RQ-06. Verificación: tests de éxito, fallo retry, dead-letter y cancelación.
- [x] 5.5 [M] Integrar validación `BeforeTransition` en `CompleteWorkflowTaskService` antes de persistir cambios. Área/archivos: `MiApp.Services/Service/Workflow/Terminar/CompleteWorkflowTaskService.cs`. Origen: RQ-02. Verificación: veto deja WF, DA, auditoría, idempotencia y outbox intactos.
- [x] 5.6 [M] Integrar persistencia de intents `AfterTransition` dentro de la transacción existente antes del commit. Área/archivos: `MiApp.Services/Service/Workflow/Terminar/CompleteWorkflowTaskService.cs`, `MiApp.Repository/Repositorio/Workflow/Terminar/WorkflowTransitionUnitOfWork.cs`. Origen: RQ-03, RQ-05. Verificación: transición confirmada inserta outbox una vez; fallo dispatcher no revierte WF/DA.

## 6. API, errores, DI y observabilidad

- [x] 6.1 [S] Registrar DI nueva únicamente en `WorkflowTerminarServiceCollectionExtensions.cs`, sin `BuildServiceProvider` ni registros en `Program.cs`. Área/archivos: `DocuArchi.Api/Infrastructure/DependencyInjection/WorkflowTerminarServiceCollectionExtensions.cs`. Origen: RQ-04. Verificación: test DI de resolución de catálogo/outbox/dispatcher.
- [x] 6.2 [M] Ampliar catálogo/factory de errores de Workflow/Terminar con códigos de eventos y sanitización. Área/archivos: `MiApp.Services/Service/Workflow/Terminar/Errors/`, `DocuArchi.Api/Controllers/Workflow/Terminar/`. Origen: RQ-06, RQ-07. Verificación: tests no exponen `ex.Message`, SQL, rutas, secretos ni stack trace.
- [x] 6.3 [S] Confirmar si el controller existente requiere cambios de contrato; si cambia, mantener `[ApiController]`, `[Authorize]`, `AppResponses<T>` y Swagger/OpenAPI. Área/archivos: `DocuArchi.Api/Controllers/Workflow/Terminar/WorkflowTaskTerminationsController.cs`. Origen: RQ-07. Verificación: contract/controller tests para 200, 400, 401, 403, 404, 409, 422, 500 según aplique.
- [x] 6.4 [M] Emitir logs/telemetría estructurada para `BeforeValidate`, `OutboxPersist`, `OutboxClaim`, `Dispatch`, `Retry`, `DeadLetter`, `Compensate`. Área/archivos: `MiApp.Services/Service/Workflow/Terminar/`, documentación de observabilidad. Origen: RQ-06, RQ-09. Verificación: tests/verificación documental de campos seguros.

## 7. Documentación técnica

- [x] 7.1 [S] Crear o actualizar documentación canónica de SCRUM-378 sin duplicar SCRUM-376/SCRUM-377. Área/archivos: `Docs/Workflow/Terminar/Core/SCRUM-378-eventos-configurables/`. Origen: RQ-09. Verificación: carpeta contiene documentos requeridos.
- [x] 7.2 [M] Documentar matriz legacy → política nueva para `PRETERMINARACTIVIDAD`, `TERMINARACTIVIDAD` y `FINALIZAR`. Área/archivos: `Docs/Workflow/Terminar/Core/SCRUM-378-eventos-configurables/03-Cambios-Tecnicos.md`. Origen: RQ-01, RQ-04. Verificación: cada caso indica handler tipado, regla declarativa, retiro o bloqueo.
- [x] 7.3 [M] Documentar funciones públicas, parámetros, retorno, errores, autorización, lecturas/escrituras, fase y reintentos. Área/archivos: `Docs/Workflow/Terminar/Core/SCRUM-378-eventos-configurables/04-Funciones.md`. Origen: RQ-02..RQ-07. Verificación: revisión documental cubre catálogo, before, outbox y dispatcher.
- [x] 7.4 [M] Crear diagramas de casos de uso, secuencia, estados y clases para eventos/outbox. Área/archivos: `Docs/Workflow/Terminar/Core/SCRUM-378-eventos-configurables/Diagramas/`. Origen: RQ-03, RQ-05, RQ-09. Verificación: diagramas reflejan commit antes de dispatch y no rollback por fallo posterior.

## 8. Pruebas automatizadas y E2E

- [x] 8.1 [M] Agregar pruebas unitarias de catálogo, capacidades, aprobación, plugin deshabilitado y payload mínimo. Área/archivos: `tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/`. Origen: RQ-01, RQ-04. Verificación: `dotnet test` focal.
- [x] 8.2 [M] Agregar pruebas de `BeforeTransition`: permitido, veto, timeout/error y cero mutaciones. Área/archivos: `tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/`. Origen: RQ-02. Verificación: `dotnet test` focal.
- [x] 8.3 [M] Agregar pruebas de outbox transaccional: fila escrita antes de commit y no escrita cuando no hay eventos. Área/archivos: `tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/`. Origen: RQ-03, RQ-05. Verificación: `dotnet test` focal/integración.
- [x] 8.4 [M] Agregar pruebas de dispatcher: lease concurrente, retry, dead-letter, cancelación y deduplicación. Área/archivos: `tests/TramiteDiasVencimiento.Tests/Workflow/Terminar/`. Origen: RQ-05, RQ-08. Verificación: `dotnet test` focal.
- [x] 8.5 [S] Ejecutar inventario E2E antes de decidir escenario end-to-end. Área/archivos: `Tools/e2e-agent/`, `Docs/Workflow/Terminar/Core/SCRUM-378-eventos-configurables/07-Pruebas.md`. Origen: RQ-09. Verificación: `npm.cmd --prefix Tools/e2e-agent/ run e2e:inventory -- --scope SCRUM-378 --format json`.
- [x] 8.6 [M] Ejecutar build y tests focales de proyectos impactados. Área/archivos: solución/repos impactados. Origen: RQ-09. Verificación: comandos reales y conteo de pruebas documentados.
- [x] 8.7 [M] Corregir paridad legacy de transición normal: cerrar el estado activo y crear el estado sucesor en `estados_tarea_workflow` usando el mismo `Inicio_Tareas_Workflow_id_Tarea`, sin crear una nueva fila en `inicio_tareas_workflow`; completar duraciones legacy y ajustar E2E. Área/archivos: `MiApp.Repository/Repositorio/Workflow/Terminar/`, `MiApp.Services/Service/Workflow/Terminar/`, `Tools/e2e-agent/test/scrum378EventosConfigurablesWorkflow.live.e2e.test.js`. Origen: evidencia E2E SCRUM-378 y `ClassWorkflow.vb`. Verificación: tests focales y E2E mutante validan nuevo estado activo bajo la misma tarea.

## 9. Revisión, publicación y cierre

- [x] 9.1 [S] Ejecutar `openspec.cmd validate scrum-378-eventos-configurables --strict` después de cada actualización de artefactos. Área/archivos: OpenSpec. Origen: RQ-09. Verificación: salida válida.
- [x] 9.2 [M] Ejecutar revisión arquitectónica contra `backend-architecture-review` y registrar evidencia ligada al HEAD. Área/archivos: `architecture-review.json`, PRs. Origen: RQ-06, RQ-09. Verificación: sin hallazgos bloqueantes.
- [x] 9.3 [M] Publicar mediante `opsxj:orchestrate:publish` sólo con build/tests/revisión/documentación vigentes. Área/archivos: `Tools/jira-open/`, PR coordinador. Origen: RQ-09. Verificación: publish exitoso; PR coordinador `https://github.com/miguelurueta/DocuArchiCore/pull/632` y ventana `-TemporaryPublicRepos` restaurada a privado. <!-- opsxj:post-publish -->
- [x] 9.4 [S] Entregar resumen final con archivos por repo, pruebas, documentación, riesgos residuales y decisiones pendientes. Área/archivos: respuesta final/Jira/PR. Origen: RQ-09. Verificación: checklist consolidado en documentación, evidencia de PR y respuesta final del agente. <!-- opsxj:post-publish -->
