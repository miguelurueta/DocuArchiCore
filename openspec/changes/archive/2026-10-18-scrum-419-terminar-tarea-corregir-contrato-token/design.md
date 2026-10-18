## Context

- Jira: SCRUM-419 — TERMINAR-TAREA-CORREGIR-CONTRATO-TOKEN.
- Preview actual: `WorkflowTransitionPreviewDto.TokenVersion` es `string` y `ConsultarTransicionesDisponiblesService.CreateOpaqueToken` calcula SHA-256 de `StateId`, tarea, ruta y actividad.
- Ejecución actual: request y comando usan `long`; preparación y repositorio transaccional comparan ese valor contra `StateId`.
- Política de Radicación y destino gestionado ya modelan `TokenVersion` como `long`, lo exigen positivo y lo alimentan desde `task.StateId`.
- `managedDestinationPreview.previewToken`, `tokenVersion` e `Idempotency-Key` son mecanismos distintos.

## Goals / Non-Goals

**Goals**

- Hacer transportable sin conversión el `tokenVersion` del preview al POST.
- Mantener una única semántica: `tokenVersion = StateId` activo y seleccionado.
- Fallar cerrado si el preview no obtiene un `StateId` positivo.
- Conservar autorización, pertenencia, conectores, idempotencia y bloqueo transaccional.
- Restaurar la semántica física legacy del responsable interno requerida para completar la E2E real sin enrutar hacia un tercero externo con identificador coincidente.

**Non-Goals**

- No cambiar el POST a string ni aceptar contrato dual.
- No rediseñar la transacción ni la resolución Ruta/Flujo; se permite únicamente corregir la columna fuente comprobada de `ResponsibleUser`.
- No implementar frontend, `CloseRadication` ni ejecución nueva de destino gestionado.
- No añadir fingerprint alternativo sin consumidor aprobado.

## Decisions

### D-01 — Versión canónica

`tokenVersion` será el `StateId` positivo del único estado Workflow activo y seleccionado. Su tipo .NET será `long` y su representación JSON será `number`.

### D-02 — Corrección focal del preview

El DTO de preview cambia a `long`; el servicio asigna `task.StateId`, valida `StateId > 0` y elimina `CreateOpaqueToken` y sus imports si quedan sin consumidores. No cambia la resolución de identidad, propietario, Ruta/Flujo ni conectores.

### D-03 — Ejecución preservada

`CompleteWorkflowTaskRequestDto`, `CompleteWorkflowTaskCommand`, `WorkflowTerminationPreparationResolver` y `WorkflowTaskTransitionRepository` conservan `long` y la comparación contra `StateId`. Solo se agregan pruebas de continuidad/regresión salvo hallazgo comprobado.

La E2E con el radicado `2600506700066` comprobó un hallazgo: `WorkflowVirtualDestinationRepository` interpreta nominalmente `Remit_Dest_Interno_id_Remit_Dest_Int`, aunque la persistencia legacy y el escritor moderno guardan el responsable interno en `Destinatario_Externo_id_Dest_Ext`. La corrección se limita a esa lectura para `ResponsibleUser`; no aplica fallback entre columnas ni modifica `FilingResponsibleUser`.

### D-04 — Fallo cerrado

Un `StateId <= 0`, ausente, ambiguo u obsoleto no produce preview ejecutable ni escritura. Se reutilizan los estados tipados existentes; no se expone una excepción técnica.

### D-05 — Política de Radicación alineada

`RadicationCompletionWorkflowDto`, `WorkflowTerminationPolicyResolution` y `WorkflowManagedDestinationResolution` conservan `long` positivo proveniente del estado Workflow real. El gateway temporal no fabrica versiones.

### D-06 — Separación de mecanismos

`tokenVersion` controla concurrencia; `managedDestinationPreviewToken` protege la intención/destino; `Idempotency-Key` identifica el intento. Ninguno sustituye a autenticación o autorización.

### D-07 — Compatibilidad y despliegue

El response del preview cambia de string a número sin fallback legacy. Antes de publicar se repite la búsqueda de consumidores, se valida OpenAPI y se documenta el breaking change. Si aparece un consumidor externo real, el despliegue se bloquea hasta coordinarlo.

### D-08 — Topología multi-repo

Estrategia `multi_repo_compatible_sequence`: `MiApp.DTOs` y `MiApp.Repository` pueden integrarse independientemente; `MiApp.Services` depende de DTOs; `DocuArchiCore` integra después de Services y Repository para pruebas/documentación/evidencia. Models y API permanecen en revisión de regresión.

### D-09 — Verificación proporcional al riesgo

Se exigen pruebas de contrato JSON/OpenAPI, servicio de preview, continuidad preview → preparación, rechazo obsoleto, bloqueo transaccional y E2E real controlada. La E2E no se ejecuta contra producción ni deja una tarea mutada sin limpieza/compensación.

### D-10 — Semántica física del responsable interno

Para `USUARIORESPONSABLE`, la fuente autoritativa compatible con producción es `Destinatario_Externo_id_Dest_Ext`, pese a su nombre físico. `RegistroPlantillaBuilder` y `CamposRadicacionRequestMap` preservan deliberadamente esa inversión histórica. El valor se resuelve exclusivamente contra `remit_dest_interno.id_Remit_Dest_Int`; `Remit_Dest_Interno_id_Remit_Dest_Int` representa el tercero externo en este contrato físico y nunca se usa como fallback. La corrección debe revalidar Ruta y Flujo y rectificar la evidencia previa de SCRUM-410 que certificó una colisión numérica.

## Data Flow

```text
GET preview
  -> tarea activa seleccionada
  -> StateId > 0
  -> tokenVersion: number
  -> cliente conserva el valor
POST terminaciones
  -> request long
  -> preparación vuelve a leer StateId
  -> autorización + pertenencia + conector
  -> repositorio bloquea estado activo
  -> compara el mismo StateId
  -> ejecuta o rechaza por conflicto/cierre
```

## Risks / Trade-offs

- Es un breaking change de serialización para consumidores que esperen string; se mitiga con auditoría y OpenAPI.
- Exponer `StateId` no concede autorización: todos los controles actuales permanecen obligatorios.
- Una tarea puede cambiar entre preview y POST; ese es el caso esperado de concurrencia obsoleta y debe rechazarse.
- El `workspace:doctor` actual reporta un falso positivo de catálogo sobre referencias del proyecto; el build completo sí aprobó y el hallazgo se registrará separado de la evidencia funcional.
- Registros donde ambos identificadores coinciden con filas internas pueden haber producido destinos incorrectos sin error; por eso la prueba debe verificar la columna consultada y el usuario Workflow resultante, no sólo HTTP 200.

## Rollback

Revertir coordinadamente Services y DTOs al contrato anterior. No mantener simultáneamente hash y número bajo el mismo endpoint. Si existe un consumidor externo, detener despliegue y acordar versionamiento explícito antes de cualquier rollback contractual.

## PR Composition Strategy

Strategy: multi_repo_compatible_sequence

Topology template: none

Allowed topology templates:
- none
- dto-service-api-core

Allowed values:
- docs_only
- single_repo
- multi_repo_independent
- multi_repo_compatible_sequence
- multi_repo_breaking_sequence

Final integration PR: DocuArchiCore coordinator PR

Full reconstruct policy: final_pr_only

PR Plan:

| Order | Repo | PR Type | Validation Mode | Depends On | Merge Gate |
|---|---|---|---|---|---|
| 1 | MiApp.DTOs | implementation | repo_build | none | DTO `TokenVersion` compila como `Int64` y serializa como JSON number |
| 2 | MiApp.Services | implementation | repo_build | MiApp.DTOs merged | Preview publica exactamente `task.StateId`; hashes gestionados permanecen intactos |
| 3 | MiApp.Repository | implementation | repo_build | none | `ResponsibleUser` usa la fuente física autoritativa, sin fallback; build focal aprobado |
| 4 | DocuArchiCore | final_integration | full_reconstruct | MiApp.DTOs, MiApp.Services y MiApp.Repository merged | Contratos, OpenSpec, documentación, suites focales, E2E real y revisión arquitectónica aprobados |
