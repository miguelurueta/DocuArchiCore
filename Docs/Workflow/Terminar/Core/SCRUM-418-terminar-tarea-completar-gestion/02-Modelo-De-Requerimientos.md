# Modelo de requerimientos y casos de uso

## Actores

- Usuario autenticado de Gestión que posee la tarea Workflow activa.
- Responsable interno de la respuesta, relacionado con un usuario, grupo y actividad Workflow.
- Operador de soporte, que consulta auditoría e idempotencia sin alterar la transición.

## UC-01 — consultar política de terminación gestionada

| Campo | Detalle implementado |
|---|---|
| Actor | Usuario autenticado propietario del estado de Radicación y de la tarea Workflow |
| Endpoint | `GET /api/radicacion/estados/{idEstadoRadicado}/politica-terminacion` |
| Participantes | `RadicationCompletionPolicyController.GetPolicy`, `RadicationCompletionPolicyService.GetAsync`, `WorkflowTerminationPolicyGateway.ResolveAsync`, `WorkflowManagedDestinationPolicyResolver.ResolveAsync`, `WorkflowManagedDestinationResolver.ResolveAsync` |
| Precondiciones | Feature `RADICACION_TERMINATION_POLICY` activo; claims `defaulalias`, `usuarioid` y `defaulaliaswf`; estado de Radicación `0`; tarea activa única y propiedad coincidente |
| Flujo principal | Obtiene el registro; clasifica `WorkflowManagedDestination`; resuelve radicado, respuesta única, requisitos, aprobaciones y destino; emite token Data Protection con TTL; devuelve etiqueta segura y URI canónica |
| Alternos | `CloseRadication` devuelve política de cierre; `WorkflowConnectorSelection` devuelve URI del preview manual |
| Errores | Flag apagado, claims inválidos, registro no disponible, tarea ausente/ambigua/no propia, respuesta ausente/ambigua/incompleta, aprobación pendiente o destino inválido fallan cerrados |
| Resultado | `AppResponses<RadicationCompletionPolicyDto>`; la consulta no escribe en Workflow ni Radicación |

Regla precisa: `RequiresConfirmation` y la consulta de aprobación pendiente sólo se exigen cuando `response.InternalResponsibleId == request.ManagementUserId`. En todos los casos se exige radicado de respuesta y, según configuración, documento y envío físico.

## UC-02 — confirmar terminación gestionada

| Campo | Detalle implementado |
|---|---|
| Actor | Usuario autenticado que conserva la propiedad de la tarea |
| Endpoint | `POST /api/workflow/tareas/{idTarea}/terminaciones` |
| Participantes | `WorkflowTaskTerminationsController.CompleteAsync`, `WorkflowTerminationPreparationResolver.ResolveAsync`, `CompleteWorkflowTaskService.CompleteAsync` y repositorios transaccionales |
| Precondiciones | Header `Idempotency-Key`; `tokenVersion`, `policyVersion` y `managedDestinationPreviewToken`; claims `IdUsuarioWorkflow`, `emp`, `defaulaliaswf`, `usuarioid`, `defaulalias`; topología MySQL atómica elegible |
| Flujo principal | Valida forma exclusiva gestionada; busca replay; valida token; recalcula resolución/fingerprint; resuelve transición `0 -> 2`; abre UoW; reserva idempotencia; bloquea estado; cierra origen; crea sucesor; actualiza Radicación; registra auditoría; completa idempotencia; commit |
| Alternos | Replay idéntico retorna el resultado canónico sin crear filas nuevas; el adaptador puede completar únicamente vínculos técnicos nulos/cero de una respuesta legacy |
| Errores | Token vencido/manipulado, fingerprint cambiado, topología no atómica, concurrencia, clave reutilizada con otro payload o cardinalidad distinta de uno producen error y rollback |
| Resultado | HTTP 200 con `AppResponses<CompleteWorkflowTaskResponseDto>` y `meta.status=completed` o `replayed` |

## UC-03 — conservar terminación manual por conector

| Campo | Detalle implementado |
|---|---|
| Actor | Usuario Workflow autenticado |
| Endpoint | El mismo `POST /api/workflow/tareas/{idTarea}/terminaciones` |
| Precondiciones | `tokenVersion`, `idConector` e idempotencia; `policyVersion` y token gestionado ausentes |
| Flujo | La preparación resuelve el conector, reglas, destino y operación Normal/Final existentes |
| Resultado | Contrato previo preservado; esta rama puede usar eventos, outbox y notificación según la configuración del conector |
| Límite SCRUM-418 | Se verificó como regresión, pero no se rediseñó |

## UC-04 — replay idempotente

El cliente repite UC-02 o UC-03 con la misma clave y el mismo hash. `CompleteWorkflowTaskService` consulta primero el resultado `COMPLETED`; si existe, lo retorna aun cuando la tarea ya esté cerrada o el preview gestionado haya expirado. La misma clave con hash distinto retorna conflicto.

## Postcondiciones de UC-02

- exactamente un estado origen cerrado y una sucesora activa;
- `ra_rad_estados_modulo_radicacion.estado = 2`;
- auditoría `ManagedDestination` con `ConnectorId = null`;
- idempotencia `COMPLETED` con resultado canónico;
- campos funcionales de `ra_respuesta_radicado` intactos; sólo se completan vínculos técnicos legacy cuando estaban ausentes.
