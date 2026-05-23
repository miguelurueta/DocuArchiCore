## Context

- Jira issue key: `SCRUM-213`
- Jira summary: `ACTUALIZA-INCONSISTENCIA-API-SOLICITA-ESTRUCTURA-RESPUESTA`
- Jira URL: `https://contasoftcompany.atlassian.net/browse/SCRUM-213`

## Context Reference

- `openspec/context/multi-repo-context.md`
- `openspec/context/OPSXJ_BACKEND_RULES.md`

## Problem Statement

La consulta `GET /api/GestionCorrespondencia/solicita-estructura-respuesta-id-tarea?idTareaWf={long}` puede retornar vacío cuando `ra_respuesta_radicado.ID_TAREA_WF` está `NULL` o `0`, aunque la relación real sí exista por `RADICADO` en workflow. El backend necesita corregir esta inconsistencia en línea, sin romper contrato ni crear endpoint nuevo.

## Design Goals

- Mantener endpoint y contrato actuales (`AppResponses<List<RaRespuestaRadicado>>`).
- Aplicar fallback controlado usando `ISolicitaGabineteRadicadoWorkflowService`.
- Sincronizar `ID_TAREA_WF` por `RADICADO` sólo para filas incompletas (`NULL`/`0`).
- Reconsultar por `ID_TAREA_WF` únicamente cuando el update impacta filas.
- Mantener observabilidad y manejo de errores controlado en todas las capas.
- Estandarizar documentación técnica en `Docs/GestionCorrespondencia/SolicitaEstructuraRespuesta/`.

## Non-Goals

- No crear endpoint de update.
- No cambiar DTOs públicos de respuesta.
- No modificar reglas funcionales de endpoints workflow ya existentes.
- No ejecutar sincronización masiva fuera del flujo de consulta puntual.

## Current Architecture (Baseline)

- Controller:
  - `DocuArchi.Api/Controllers/GestionCorrespondencia/GestionRespuesta/SolicitaEstructuraRespuestaIdTareaController.cs`
- Service:
  - `MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/ServiceSolicitaEstructuraRespuesta.cs`
- Repository:
  - `MiApp.Repository/Repositorio/GestionCorrespondencia/GestionRespuesta/SolicitaEstructuraRespuestaIdTareaRepository.cs`
- Workflow service de soporte:
  - `MiApp.Services/Service/Workflow/RutaTrabajo/SolicitaGabineteRadicadoWorkflowService.cs`
- Workflow repository de soporte:
  - `MiApp.Repository/Repositorio/Workflow/RutaTrabajo/SolicitaGabineteRadicadoWorkflowRepository.cs`

## Proposed Flow

1. Controller valida claim `defaulalias` y `idTareaWf > 0`.
2. Service ejecuta consulta primaria por `ID_TAREA_WF`.
3. Si hay datos: retorna flujo actual (`success=true`, `message="YES"`).
4. Si no hay datos:
   - Invoca `ISolicitaGabineteRadicadoWorkflowService.SolicitaPorIdTareaWorkflowAsync(...)`.
   - Si no resuelve radicado válido: retorna flujo vacío estándar.
   - Si resuelve radicado:
     - Llama sincronización técnica en repository.
     - Si `RowsAffected > 0`, reconsulta por `ID_TAREA_WF`.
     - Si `RowsAffected == 0`, no reconsulta y mantiene flujo vacío estándar.
5. Ante excepción controlada: retorna `success=false` con `errors`.

## Service Design

`ServiceSolicitaEstructuraRespuesta` orquesta:

- Consulta primaria.
- Evaluación de respuesta vacía.
- Fallback workflow (reuso, sin duplicar queries workflow).
- Invocación de sincronización técnica.
- Reconsulta condicional.
- Normalización final de `message`, `data`, `meta` y `errors`.

## Repository Design

El repository principal agrega un método técnico:

- `Task<UpdateIdTareaWfResult> ActualizaIdTareaWfPorRadicadoAsync(long idTareaWf, string radicado, string defaultDbAlias);`

Resultado técnico esperado:

```csharp
public sealed class UpdateIdTareaWfResult
{
    public bool Success { get; init; }
    public int RowsAffected { get; init; }
    public string? ErrorMessage { get; init; }
}
```

Reglas del método:

- Validar `idTareaWf`, `radicado`, `defaultDbAlias`.
- Ejecutar actualización sólo sobre filas con `ID_TAREA_WF` inconsistente (`NULL`/`0`).
- No retornar `AppResponses<bool>` desde repository para este método técnico.

SQL objetivo:

```sql
UPDATE ra_respuesta_radicado
SET ID_TAREA_WF = @idTareaWf
WHERE RADICADO = @radicado
  AND (ID_TAREA_WF IS NULL OR ID_TAREA_WF = 0);
```

## Data Access Rules

- Todo acceso debe usar `DapperCrudEngine` + `QueryOptions`.
- Prohibido `QueryAsync/ExecuteAsync` directo en este fix.
- Prohibido SQL concatenado/interpolado.

## Error Handling and Observability

- `try/catch` obligatorio en Controller, Service y Repository.
- No exponer stacktrace en response.
- Logs estructurados:
  - `Information`: inicio, fallback aplicado, sincronización ejecutada, reconsulta ejecutada.
  - `Warning`: sin datos iniciales, fallback sin radicado, update `RowsAffected = 0`.
  - `Error`: excepción en workflow, sincronización o reconsulta.
- Campos mínimos de log:
  - `requestId`, `alias`, `idTareaWf`, `radicadoResolved`, `fallbackApplied`, `syncAttempted`, `syncRowsAffected`, `requeryExecuted`, `durationMs`.

## Testing Strategy

- Service unit tests:
  - Consulta primaria con datos.
  - Primaria vacía + fallback con radicado + update con filas + reconsulta con datos.
  - Primaria vacía + fallback sin radicado.
  - Primaria vacía + fallback con radicado + update 0 filas.
  - Excepción de workflow/repository.
- Repository unit tests:
  - Alias vacío.
  - `idTareaWf <= 0`.
  - Radicado vacío.
  - Update exitoso.
  - Update sin impacto.
  - Excepción de acceso a datos.
- Contract/API tests:
  - Mantener `status code` y contrato JSON existente.
  - Caso vacío sigue `success=true` con `data=[]`.

## Documentation Outputs

Actualizar/crear en `Docs/GestionCorrespondencia/SolicitaEstructuraRespuesta/`:

- `09-BE-ApiSolicitaEstructuraRespuestaIdTarea.md`
- `SCRUM-212-FIX-Implementacion-Detallada.md`
- `SCRUM-212-FIX-Integracion-Frontend.md`
- `SCRUM-212-FIX-Pruebas.md`
- `SCRUM-213-Observabilidad.md`
- `SCRUM-213-Metadata.md`

Regla: eliminar referencias internas a rutas anteriores en `Docs/Architecture/GestionCorrespondencia/...` para este flujo.

## Approach

- Convertir requerimientos del issue en deltas OpenSpec testeables.
- Mantener alineación con `OPSXJ_BACKEND_RULES`.
- Priorizar compatibilidad backward del endpoint.
- Validar con `openspec validate scrum-213-actualiza-inconsistencia-api-solicita-es`.
