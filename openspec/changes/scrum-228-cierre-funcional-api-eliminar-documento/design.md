## Context

- Jira issue key: SCRUM-228
- Jira summary: CIERRE-FUNCIONAL-API-ELIMINAR-DOCUMENTO
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-228
- OpenSpec context:
  - `openspec/context/multi-repo-context.md`
  - `openspec/context/OPSXJ_BACKEND_RULES.md`

## Problem Statement

El módulo `EliminarDocumento` tiene capacidad end-to-end (API -> reglas -> DB -> físico), pero mantiene brechas de cierre funcional y de operación:

1. Reglas `DeleteSharedDocumentRule` y `DeleteProductionRadicadoRule` enriquecen snapshot, pero no son bloqueantes en escenarios activos.
2. La compensación física actual es operativa por log y no deja evidencia persistente formal para reconciliación.
3. El contrato de errores requiere normalización enterprise (códigos estables, separación mensaje usuario/técnico) sin romper compatibilidad frontend.
4. La documentación técnica final del componente no está consolidada con arquitectura integral + diagramas por servicio representativo.

## Goals

1. Cerrar hallazgos funcionales de eliminación sin regresión en flujos existentes.
2. Normalizar errores de delete de forma backward-compatible con `AppResponses`.
3. Consolidar arquitectura final audit-ready en `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/`.
4. Documentar arquitectura individual de funciones representativas del módulo.

## Non-Goals

1. Cambiar contrato base de `AppResponses` (no se eliminan ni renombran campos existentes).
2. Cambiar mapeo HTTP actual del backend delete (`validation=400`, `forbidden=403`, `not_found=404`, `business=409`, `error=500`).
3. Reescribir flujo de almacenamiento documental fuera del alcance de delete.
4. Introducir SQL manual o repositorios paralelos duplicados.

## Architecture Overview

### Current flow

`DeleteDocumentoController` -> `EliminarDocumentoUseCase` -> `StorageDeleteRestrictionPipeline` -> `StorageDeleteOrchestrator` -> `StorageDeleteTransactionCoordinator` -> `StorageDeletePhysicalExecutor` -> `Compensation/Audit`.

### Target flow changes

1. Mantener la topología actual.
2. Endurecer decisiones de bloqueo en reglas dedicadas:
   - `DeleteSharedDocumentRule` (causal compartido activo).
   - `DeleteProductionRadicadoRule` (causal producción+radicado activo).
3. Extender fase física para persistir inconsistencia post-commit (compensación persistente auditable).
4. Introducir normalizador de errores con códigos estables y extensión opcional de metadata.

## Design Decisions

### 1) Rule ownership and non-ambiguity

- Cada causal de negocio debe tener una regla dueña única y un código único.
- No se permite doble bloqueo de la misma causal en múltiples reglas.
- Orden del pipeline se preserva; solo cambia la decisión en reglas afectadas.

### 2) Backward-compatible error normalization

- Se mantiene estructura base de respuesta:
  - `success`, `message`, `data`, `meta`, `errors`.
- Extensiones permitidas y opcionales:
  - `errors[].code`
  - `meta.requestId`
  - `errors[].userMessage` (solo si se adopta en el módulo).
- `message` puede contener diagnóstico técnico resumido.
- `errors[].Message` conserva mensaje legible para usuario.
- Nunca exponer rutas físicas reales ni stacktrace.

### 3) Compensation persistence

- Si falla delete físico parcial/total luego de commit DB:
  1. Registrar auditoría estructurada.
  2. Persistir inconsistencia de compensación mediante repositorio dedicado/reutilizable.
- El mecanismo de persistencia exacto se define en Discovery (tabla existente vs tabla nueva), pero debe cumplir:
  - trazabilidad por `requestId`, `idAlmacen`, `nombreGabinete`, `failedFiles`, `errorCode`, timestamp.

### 4) XML índice expediente policy

Se debe documentar e implementar una política explícita y única:

1. `update_or_regenerate` en flujo delete, o
2. `mark_for_reconciliation` con persistencia obligatoria.

No se acepta estado ambiguo sin evidencia persistida.

### 5) Documentation architecture final

Crear carpeta:

`Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/`

Con paquete documental principal + anexos por componente representativo.

## Representative Components for Individual Architecture

Se documentará arquitectura individual (responsabilidad, contrato I/O, dependencias, reglas, códigos de error, diagramas) para:

1. `EliminarDocumentoUseCase.ExecuteAsync`
2. `StorageDeleteOrchestrator.ExecuteAsync`
3. `StorageDeleteTransactionCoordinator.ExecuteAsync`
4. `StorageDeletePhysicalExecutor.ExecuteAsync`
5. `StorageDeleteCompensationService.ExecuteAsync`
6. `StorageDeleteAuditService.WriteAsync`
7. `StorageDeleteRestrictionPipeline.EvaluateAsync`
8. `StorageDeleteRestrictionDataProvider.ResolveSnapshotAsync`
9. `DeleteDocumentExistsRule.EvaluateAsync`
10. `DeleteOwnershipRule.EvaluateAsync`
11. `DeleteDocuarchiGabinetePermissionRule.EvaluateAsync`
12. `DeleteWorkflowStateRule.EvaluateAsync`
13. `DeleteExpedienteStateRule.EvaluateAsync`
14. `DeleteSignedDocumentRule.EvaluateAsync`
15. `DeleteSignedVersionsRule.EvaluateAsync`

## Risks and Mitigations

1. **Riesgo:** ruptura frontend por cambio de contrato.
   - **Mitigación:** cambios solo aditivos/opcionales; mantener campos y status actuales.
2. **Riesgo:** doble bloqueo por reglas superpuestas.
   - **Mitigación:** matriz de dueños por causal + tests de no ambigüedad.
3. **Riesgo:** inconsistencia post-commit sin seguimiento.
   - **Mitigación:** compensación persistente + runbook.
4. **Riesgo:** fuga de detalle sensible.
   - **Mitigación:** sanitización obligatoria de mensajes.

## Validation Strategy

1. Unit tests de reglas bloqueantes nuevas/ajustadas.
2. Unit tests de normalización de errores y compatibilidad.
3. Unit/integration de compensación persistente.
4. Pruebas de mapping HTTP/meta.status sin cambios de semántica.
5. `dotnet build` y `dotnet test` con evidencia en reporte final.
