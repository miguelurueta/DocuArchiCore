## Context

- Jira issue key: SCRUM-219
- Jira summary: IMPLEMENTACION-ELIMINACION-FISICA-DOCUMENTO
- Fase objetivo: post-commit DB (sin cambios de contrato HTTP)

## References

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md
- openspec/changes/scrum-227-cierre-brechas-transaccionales-orchestad (handoff DB ya implementado)
- D:/imagenesda/GestorDocumental/DocuArchiCore/MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental (flujo de almacenamiento físico de referencia)

## Problem Statement

El flujo actual cierra mutaciones de base de datos y genera `StorageDeleteMutationReport`, pero falta ejecutar de forma segura y trazable la eliminación física de artefactos documentales.

La fase física debe:

- aceptar solo handoff post-commit válido;
- borrar archivos autorizados (DIG/XML/FXL y relacionados permitidos);
- bloquear rutas inseguras o fuera de storage permitido;
- registrar auditoría técnica;
- activar compensación cuando exista fallo post-commit.

Adicionalmente, SCRUM-219 debe ser paritario a la operación física de almacenamiento: todo artefacto que el flujo de almacenamiento crea/actualiza debe tener su contraparte de eliminación/reconciliación en delete físico, sin ambigüedad.

## Non-Goals

- No recalcular snapshot.
- No reabrir ni repetir transacción DB principal.
- No reevaluar restricciones funcionales del pipeline (globales o por módulo).
- No cambiar endpoint/controller ni mapping HTTP ya existente.

## Architecture

### Components

- `IStorageDeletePhysicalExecutor` / `StorageDeletePhysicalExecutor`
  - Entrada: `StorageDeleteMutationReport`
  - Salida: `StorageDeletePhysicalResult`
  - Responsabilidad: validación runtime, validación de rutas, borrado físico por artefacto, clasificación de resultado.

- `IStorageDeleteAuditService` / `StorageDeleteAuditService`
  - Responsabilidad: persistir/emitir evidencia técnica de ejecución física sin exponer rutas sensibles al cliente.

- `IStorageDeleteCompensationService` / `StorageDeleteCompensationService`
  - Responsabilidad: registrar inconsistencia post-commit y ejecutar compensación operativa cuando haya `FailedFiles`.

### Reutilización obligatoria

- `StoragePathResolver`
- `StoragePhysicalPathService`
- política de path legacy existente
- infraestructura de logging/auditoría actual
- `DapperCrudEngine + QueryOptions` si hay persistencia de compensación/auditoría

### Parity Contract with Storage (Mandatory)

La implementación de delete físico se considera correcta solo si cumple matriz espejo contra `AlmacenamientoDocumental`:

- `StoragePhysicalPhaseExecutor` (storage) crea/copia artefacto DIG -> delete físico elimina DIG equivalente.
- `StorageXmlWriter` (storage) genera XML técnico asociado -> delete físico elimina XML técnico equivalente.
- `IExpedienteIndiceXmlService` (storage) actualiza XML índice expediente post-commit -> delete físico elimina/ajusta artefacto XML de índice expediente cuando aplique por metadata.
- `IStorageDbCompensationService` (storage) compensa fallo físico post-commit -> delete físico debe tener servicio análogo de compensación/auditoría operativa post-commit.

Regla: no se permiten “huecos de paridad” (artefactos creados por storage sin política explícita de eliminación/reconciliación en delete).

## Execution Sequence

1. Recibir `StorageDeleteMutationReport`.
2. Validar precondiciones:
   - `dbCommitSuccess = true`
   - `readyForPhysicalPhase = true`
   - `requestId`, `idAlmacen`, `gabinete` válidos
3. Resolver candidatos físicos desde metadata del report (sin recalcular snapshot).
4. Validar cada ruta:
   - canonical path
   - dentro de root permitido
   - extensión permitida por tipo de artefacto
5. Ejecutar eliminación por archivo (captura individual de error).
6. Consolidar resultado:
   - `DeletedFiles`, `MissingFiles`, `FailedFiles`
   - `Success` según política explícita
7. Si hay fallos: invocar compensación.
8. Registrar auditoría final.

## Success/Failure Policy

- `Success=true` si:
  - todos los archivos se eliminaron, o
  - solo hubo `MissingFiles` tolerados y `FailedFiles` vacío.

- `Success=false` si:
  - hay `FailedFiles`,
  - falla validación de seguridad de ruta,
  - falla compensación requerida.

## Coexistence and Anti-Ambiguity Rules

- `RestrictionPipeline` sigue siendo gatekeeper funcional y no se replica aquí.
- Reglas por módulo (`SourceModule`) se ejecutan antes, en pipeline de restricciones.
- Esta fase no decide permisos de usuario ni estado documental de negocio; solo opera sobre handoff post-commit.
- Esta fase no reemplaza ni mezcla responsabilidades de `AlmacenamientoDocumental`; solo implementa su contraparte de baja física.

## Error Codes (Physical Phase)

- `DELETE_PHYSICAL_SKIPPED_DB_NOT_COMMITTED`
- `DELETE_PHYSICAL_INVALID_REPORT`
- `DELETE_PHYSICAL_PATH_INVALID`
- `DELETE_PHYSICAL_FILE_LOCKED`
- `DELETE_PHYSICAL_PARTIAL_FAILURE`
- `DELETE_PHYSICAL_FAILED`
- `DELETE_COMPENSATION_EXECUTED`
- `DELETE_COMPENSATION_FAILED`

## Observability

Campos mínimos por evento:

- `requestId`
- `idAlmacen`
- `gabinete`
- `artifactType`
- `deletedCount`
- `missingCount`
- `failedCount`
- `compensationExecuted`
- `durationMs`

## Technical Documentation to Update

- `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-219-Implementacion-Eliminacion-Fisica-Delete-StorageEngine.md`
- `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-219-Pruebas-Eliminacion-Fisica-Delete-StorageEngine.md`
- `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-219-Observabilidad-Eliminacion-Fisica-Delete-StorageEngine.md`
- `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-219-Metadata.md`
