# SCRUM-419 — Inventario y evidencia técnica

## Contrato corregido

| Operación | Antes | Contrato final | Propósito |
|---|---|---|---|
| `GET /api/workflow/tareas/{idTarea}/transiciones` | `tokenVersion` string SHA-256 | `tokenVersion` JSON number `Int64`, igual al `StateId` activo | Concurrencia optimista |
| `POST /api/workflow/tareas/{idTarea}/terminaciones` | `tokenVersion` `Int64` | Sin cambio: recibe exactamente el valor del GET | Relectura y comparación antes y bajo bloqueo |
| Política de Radicación | `tokenVersion` `Int64` | Sin cambio: propaga `task.StateId` | Misma versión canónica |

El cambio incompatible está limitado al response del GET. No se admite transición temporal `string|number` ni alias alternativo.

## Clasificación de usos

| Símbolo/uso | Clasificación | Acción |
|---|---|---|
| `WorkflowTransitionPreviewDto.TokenVersion` | Preview manual obsoleto | `string` → `long` |
| `ConsultarTransicionesDisponiblesService.CreateOpaqueToken` | Hash obsoleto del preview manual | Eliminado; ahora asigna `task.StateId` |
| DTO/comando del POST | Concurrencia canónica | Preservados como `long` |
| `WorkflowTerminationPreparationResolver` | Comparación previa | Preserva `task.StateId == command.TokenVersion` |
| `WorkflowTaskTransitionRepository.LockActiveAsync` | Comparación transaccional | Preserva comparación bajo bloqueo |
| DTO/resolvers de política de Radicación | Concurrencia canónica | Preservan `task.StateId` |
| `ManagedDestinationPreviewTokenService` | Preview gestionado protegido | Sin cambio; string opaco independiente |
| `WorkflowManagedDestinationFingerprint` | Integridad de snapshot gestionado | Sin cambio |
| `WorkflowPayloadHash` | Idempotencia del POST | Sin cambio |

Búsqueda reproducible:

```text
rg -n -S "TokenVersion|tokenVersion|CreateOpaqueToken|WorkflowPayloadHash|WorkflowManagedDestinationFingerprint|ManagedDestinationPreviewTokenService|SHA256" DTOs Models Service Repositorio Controllers
```

Los demás SHA-256 del sistema (archivos, correo, autenticación y contenido) no pertenecen a este contrato y no fueron modificados.

## Consumidores

La auditoría sobre `DocuArchiCore.Front`, excluyendo backend, `node_modules` y `dist`, no encontró consumidor React productivo del GET ni modelo generado con `tokenVersion`. Los consumidores comprobados son pruebas, E2E, OpenAPI y documentación.

```text
rg -n -S --glob '!DocuArchiCore/**' --glob '!node_modules/**' --glob '!dist/**' "workflow/tareas/.*/transiciones|tokenVersion|TokenVersion|managedDestinationPreviewToken" .
```

## Composición multi-repo

Orden compatible: `MiApp.DTOs` → `MiApp.Services` → `MiApp.Repository` → `DocuArchiCore`. Repository sí contiene un cambio productivo focal: la resolución de `ResponsibleUser` lee el responsable interno desde la columna física histórica `Destinatario_Externo_id_Dest_Ext`. `DocuArchi.Api` y `MiApp.Models` permanecen como regresión/trazabilidad.

La nomenclatura de la plantilla es inversa a su semántica física histórica:

| Campo físico de plantilla | Semántica real |
|---|---|
| `Destinatario_Externo_id_Dest_Ext` | Responsable interno del radicado |
| `Remit_Dest_Interno_id_Remit_Dest_Int` | Tercero externo |

No existe fallback entre columnas. Una coincidencia accidental del ID externo con un ID interno debe ignorarse: usarla puede enrutar una tarea a otro usuario válido sin producir error técnico.

Commits de implementación satélite:

| Repo | Commit |
|---|---|
| `MiApp.DTOs` | `16c2e8506c1d15d0168021c931d166bab2c4fb5b` |
| `MiApp.Services` | `541dd327c3cdac1cd0495135e300d04f711e8beb` |
| `MiApp.Repository` | `7762417ae1bd6cef0ab568e7e130ccbd9ed0ad55` |
| `DocuArchiCore` | `53b637225a201f631cc7f5292ef3b84186931e68` |

Los identificadores y URL de PR se incorporan automáticamente a `orchestration-state.json` y `sync.md` durante `orchestrate:publish`; no existen antes de la publicación.

## Verificación ejecutada

| Verificación | Resultado |
|---|---|
| Build `MiApp.DTOs` | PASS; 0 errores, 225 advertencias preexistentes |
| Build `MiApp.Services` | PASS; 0 errores, 296 advertencias preexistentes |
| Suite focal Workflow/Terminar | PASS; 90 superadas, 0 fallidas, 0 omitidas |
| Suite `WorkflowPreview` | PASS; 33 superadas |
| Suite `WorkflowTerminationPreparation` | PASS; 22 superadas |
| Suite `CompleteWorkflowTask` | PASS; 74 superadas |
| Suite `WorkflowTaskTransition` | PASS; 7 superadas |
| Build `DocuArchi.Api` | PASS; 0 errores, 9 advertencias |
| Build `DocuArchiCore` | PASS; 0 errores, 9 advertencias |
| JSON y POST estricto | PASS; número válido, string/hash rechazados |
| Swagger `workflow` y `v1` | PASS; `integer/int64`, sin `oneOf` |
| Versión vigente, obsoleta, tarea cerrada y lock | PASS |
| Radicación/destino gestionado | PASS; `StateId` exacto y token protegido separado |
| Build `MiApp.Repository` | PASS; 0 errores, 2 advertencias de vulnerabilidad preexistentes |
| E2E real SCRUM-419 | PASS; 1 superada, 0 fallidas; GET→POST literal, versión obsoleta y limpieza |
| Pruebas focales de destino virtual/preparación | PASS; 28 superadas, 0 fallidas; proyecto aislado temporal para evitar contratos obsoletos ajenos |
| Compilación actual del proyecto global de tests | BLOQUEADA por contratos obsoletos de Expedientes ajenos a SCRUM-419; no se excluyeron ni alteraron tests para ocultarlo |
| OpenSpec estricto / auditoría OPSXJ | PASS; cambio válido y estrategia `multi_repo_compatible_sequence` reconocida |

Las ejecuciones focales iniciales quedaron registradas antes de incorporar la corrección de Repository. Al intentar repetirlas con el árbol integrado, el proyecto de tests no compila por contratos obsoletos de Expedientes ajenos a SCRUM-419 (`ExpedienteEditRecord.IdResponsable`, `IInstrumentoArchivisticoRepository.GetActiveOrganigramaAsync` y firmas antiguas de series, entre otros). Se retiró la exclusión diagnóstica temporal: el `.csproj` final no oculta esos archivos.

## E2E real — radicado `2600506700066`

Evidencia oficial: `Tools/e2e-agent/reports/scrum-419-workflow-token-version-live/summary.json`.

| Dato | Resultado real |
|---|---|
| Tarea/estado técnico | `1018` / `2650` |
| Responsable interno físico | `223` |
| Usuario Workflow resuelto | `190` |
| Conector/destino | `300` / actividad `134` (`DIR COMERCIAL`) |
| Contexto Flujo sucesor | flujo-actividad `196`, usuario Workflow `190` |
| GET preview | HTTP 200; `tokenVersion: 2650` JSON number |
| POST obsoleto | HTTP 404; `WORKFLOW_TASK_NOT_FOUND_OR_INACTIVE`; persistencia invariable |
| POST vigente | HTTP 200; consumió literalmente `2650`; creó estado/tarea sucesora `2651` |
| Limpieza | PASS; cero filas residuales en inicio, estados, log, idempotencia, DAT y outbox |

Contrato de éxito observado:

```json
{
  "success": true,
  "message": "La tarea Workflow fue terminada.",
  "data": {
    "idTareaCerrada": 1018,
    "idTareaSucesora": 2651,
    "radicacionActualizada": false,
    "modoConsistencia": 1,
    "idAuditoria": 162,
    "idEstadoCreado": 2651,
    "tipo": "Normal",
    "notificacion": null
  },
  "meta": {
    "Status": "completed",
    "ResponseVersion": "1.0"
  },
  "errors": []
}
```

## Trazabilidad

| Decisión/requisito | Implementación/prueba |
|---|---|
| D-01/D-02, RQ-02/RQ-03 | DTO `long`, servicio `task.StateId`, JSON/servicio/OpenAPI |
| D-03/D-04, RQ-05 | preparation resolver y repository lock; obsoleta/cierre sin escritura |
| D-05, RQ-07 | Radicación conserva `long` positivo |
| D-06, RQ-04/RQ-08 | hashes legítimos inventariados y sin cambios |
| D-07, RQ-09 | consumidores y documentación SCRUM-390/418 |
| D-08, RQ-01 | composición DTOs→Services→Core |
| D-09, RQ-10 | E2E real GET→POST, versión obsoleta, persistencia y limpieza |
| D-10, RQ-11 | `RawSelect` corregido, pruebas de semántica física y E2E `223 → 190` |

## Riesgos residuales

- El proyecto global de pruebas debe realinearse con los contratos actuales de Expedientes antes de poder repetir en un único comando las pruebas unitarias focales incorporadas.
- La E2E de SCRUM-390 conserva escenarios Ruta/Flujo y ya exige igualdad exacta. El usuario aceptó la E2E controlada SCRUM-419 —contrato real, escritura temporal, rechazo obsoleto y limpieza— como gate real suficiente para este cambio.
- La corrección no cambia el contrato HTTP del POST ni las ramas de `FilingResponsibleUser`; limita el cambio a la fuente física de `ResponsibleUser`.
- La revisión arquitectónica está ligada al commit coordinador `53b637225a201f631cc7f5292ef3b84186931e68`. El proyecto global de pruebas conserva un bloqueo de baseline por contratos obsoletos de Expedientes; no es un fallo funcional de SCRUM-419 y no se ocultó con exclusiones.
