# Casos de uso implementados

Actor primario: usuario Workflow autenticado. Sistemas participantes: API, base Workflow y, solo si la preparación Normal lo requiere, base DA en una topología atómica admitida.

## UC-01 — Terminar mediante conector final

- Precondiciones: JWT autorizado; claim `IdUsuarioWorkflow` entero positivo; `idTarea`, `tokenVersion`, `idConector` e `Idempotency-Key` válidos; un estado activo seleccionado por el usuario; un conector autorizado; exactamente una actividad final por ruta; requisitos documentales aprobados; `RadicacionActivityState == 0`; topología admitida.
- Flujo principal: `WorkflowTaskTerminationsController.CompleteAsync` valida y mapea; `WorkflowTerminationPreparationResolver.ResolveAsync` obtiene tarea/conector, resuelve la final única y clasifica Final; `CompleteWorkflowTaskService.CompleteAsync` valida eventos previos y abre UoW; reserva idempotencia, bloquea y cierra por CAS, inserta el estado final con la misma tarea, audita, crea/persiste intents posteriores, completa idempotencia y confirma.
- Resultado: HTTP 200, `tipo=Final`, `idTareaSucesora=null`, `idEstadoCreado` no nulo; el estado final carece de usuario y grupo y tiene contexto de flujo en cero.
- Alternativas/errores: final ausente o ambigua → 422; requisitos no satisfechos/preparación no disponible → 503 según la traducción actual; acceso → 403; tarea inactiva → 404; conector/concurrencia/idempotencia → 409; evento inválido → 422; topología → 503; fallo inesperado → 500 y rollback.

## UC-02 — Terminar mediante conector Normal

- Precondiciones: iguales a UC-01, salvo que el destino no coincide con la actividad final y se resuelve un destino ordinario/virtual válido.
- Flujo: comparte controller, preparación y transacción; crea el estado destino mediante el adaptador histórico y actualiza DA si el plan confiable lo requiere.
- Resultado: HTTP 200, `tipo=Normal`, `idTareaSucesora` e `idEstadoCreado` identifican el estado creado.
- Condición actual relevante: el resolver exige una actividad final única aun para continuar por Normal, porque `ResolveFinalByRouteAsync` se ejecuta antes de clasificar el conector.

## UC-03 — Reproducir una terminación idempotente

- Precondición: misma clave compuesta servidor (`tarea`, usuario, operación resuelta y `Idempotency-Key`) y mismo hash del body normalizado.
- Flujo: el servicio recupera el resultado canónico completado; si la tarea ya no está activa intenta replay para las operaciones Normal y Final.
- Resultado: HTTP 200 con `meta.status=replayed`, sin crear otro estado.
- Alternativa: misma clave con payload diferente → 409 `WORKFLOW_IDEMPOTENCY_KEY_REUSED_WITH_DIFFERENT_PAYLOAD`.

## UC-04 — Rechazar solicitud no ejecutable

- Incluye request/claim inválido, tarea inexistente o inactiva, selección no autorizada, conector ausente, reglas incumplidas, final ausente/ambigua, veto/configuración de evento, topología no atómica y conflicto de concurrencia.
- Resultado: `AppResponses<T>` sanitizado con código estable, `UserMessage` y `requestId`; no expone SQL, conexión, stack trace ni texto de excepción.
- Atomicidad: si el fallo ocurre dentro de la UoW, se revierte el cierre, estado creado, DA, auditoría, outbox e idempotencia.

## Limitación verificada

El DTO y el controller aceptan formalmente selección gestionada (`policyVersion` + `managedDestinationPreviewToken` sin `idConector`), pero el resolver concreto actual exige selección manual y devuelve `PreparationUnavailable` para la gestionada. No se documenta como capacidad operativa.

Decisiones archivadas: [design.md](../../../../../openspec/changes/archive/2026-10-01-scrum-379-conectores-finales/design.md), [delta spec](../../../../../openspec/changes/archive/2026-10-01-scrum-379-conectores-finales/specs/jira-scrum-379/spec.md) y [spec canónica](../../../../../openspec/specs/jira-scrum-379/spec.md).
