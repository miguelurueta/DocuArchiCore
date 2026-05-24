## Context

- Jira issue key: SCRUM-214
- Jira summary: ARQUITECTURA-ELIMINAR-DOCUMENTO
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-214
- Change path: openspec/changes/scrum-214-arquitectura-eliminar-documento/

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md

## Problem Statement

La plataforma requiere cerrar de forma enterprise la funcionalidad de eliminacion documental (`Delete StorageEngineV2`) con paridad funcional frente al legacy (`ClassEliminarDocListResult.vb`) y sin comprometer consistencia entre base de datos y filesystem.

El comportamiento objetivo debe cubrir de extremo a extremo:

1. Validaciones de entrada y seguridad.
2. Restricciones funcionales previas al borrado.
3. Construccion de snapshot tecnico confiable.
4. Atomicidad DB con locking y rollback total.
5. Fase fisica post-commit con compensacion y auditoria.
6. Evidencia de calidad y documentacion audit-ready.

## Goals

1. Definir e implementar arquitectura por fases para `EliminarDocumento` en dominio separado.
2. Garantizar hard delete controlado del registro principal con politicas de error estables.
3. Asegurar atomicidad DB y manejo robusto de concurrencia.
4. Asegurar eliminacion fisica segura (DIG/XML/FXL) y compensacion post-commit.
5. Mantener compatibilidad con contratos actuales de API y con reglas de negocio legacy.

## Non-Goals

1. No redisenar upload/almacenar.
2. No introducir nuevos endpoints fuera de delete.
3. No cambiar frontend.
4. No reescribir infraestructura base existente si ya es reusable.

## Architectural Decisions

1. Politica de borrado: `HARD DELETE CONTROLADO`.
2. Idempotencia oficial:
   - No existe documento -> `DELETE_NOT_FOUND` (404).
   - Ya eliminado -> `DELETE_ALREADY_REMOVED` (409).
3. Fases obligatorias:
   - Restriction Pipeline -> Snapshot -> DB Transaction -> Physical Phase -> Compensation/Audit.
4. DB y FS no comparten ACID unico; se usa compensacion post-commit para inconsistencias fisicas.
5. Persistencia obligatoria via `DapperCrudEngine` + `QueryOptions`.

## Target Architecture

Flujo principal:

1. Controller recibe DELETE, valida claims/request.
2. UseCase coordina entrada de aplicacion.
3. Orchestrator ejecuta pipeline de restricciones.
4. SnapshotBuilder construye source-of-truth tecnico.
5. TransactionCoordinator ejecuta mutaciones DB atomicas.
6. PhysicalExecutor elimina artefactos en filesystem.
7. Compensation/Audit registran y corrigen inconsistencias post-commit.
8. Se retorna `AppResponses<StorageDeleteResult>` sin exponer rutas sensibles.

## Component Boundaries

- API: `DocuArchi.Api/Controllers/GestorDocumental/EliminarDocumento/`
- Services:
  - `.../EliminarDocumento/UseCase/`
  - `.../EliminarDocumento/Orchestrator/`
  - `.../EliminarDocumento/Restriction/`
  - `.../EliminarDocumento/Snapshot/`
  - `.../EliminarDocumento/Transaction/`
  - `.../EliminarDocumento/Physical/`
  - `.../EliminarDocumento/Compensation/`
  - `.../EliminarDocumento/Audit/`
- Repositories:
  - `MiApp.Repository/Repositorio/GestorDocumental/EliminarDocumento/`
- Models:
  - `MiApp.Models/Models/GestorDocumental/EliminarDocumento/`

## Legacy Parity Anchors

Fuente principal de paridad:

- `D:\imagenesda\GestorDocumental\Desarrollo\old\oldanterior\GestionDocumental-Docuarchi.net\Docuarchi\ClassEliminarDocListResult.vb`

Reglas legacy criticas a preservar:

1. Propietario vs master eliminacion.
2. Restricciones por workflow principal/ultimo documento.
3. Bloqueos por firma digital y versiones firmadas.
4. Restricciones por expediente/estado.
5. Reglas de radicado/produccion compartida.
6. Ajustes de inventario/indice/folios asociados.

## Transaction & Locking Strategy

1. Aislamiento: `Serializable` (o politica equivalente aprobada).
2. Locks `FOR UPDATE` en orden estable:
   - Documento gabinete.
   - Disco detalle.
   - Produccion/inventario.
   - Expediente/unidad.
   - Indice electronico.
   - Versiones relacionadas.
3. Cualquier falla en DB antes de commit implica rollback total.

## Physical Delete Strategy

1. Entrada obligatoria: `StorageDeleteMutationReport` (desde fase DB).
2. Borrado fisico de DIG/XML/FXL y artefactos autorizados.
3. Seguridad FS: canonical path + root whitelist + validacion extension + bloqueo traversal.
4. Archivos faltantes se tratan como warning controlado segun politica.
5. Fallos de IO/path generan compensacion y auditoria post-commit.

## Observability & Audit

Campos minimos obligatorios en todas las fases:

- requestId
- idAlmacen
- usuarioId/alias
- gabinete
- phase
- durationMs
- rowsAffected (fase DB)
- deleted/missing/failed counts (fase fisica)
- compensationExecuted

No exponer stacktrace ni rutas fisicas reales en respuestas publicas.

## Risks & Mitigations

1. Commit DB exitoso + falla FS.
   - Mitigacion: compensation + audit + codigos funcionales.
2. Delete concurrente.
   - Mitigacion: serializable + locks + guard de idempotencia.
3. Snapshot inconsistente.
   - Mitigacion: bloqueo previo en pipeline/snapshot validation.
4. Regression sobre almacenamiento actual.
   - Mitigacion: suites de regresion obligatorias.

## Acceptance Architecture Criteria

1. Flujo E2E definido por fases sin mezcla de responsabilidades.
2. Politicas de error/idempotencia unificadas y trazables.
3. Contratos de entrada/salida y handoff entre fases documentados.
4. Cobertura de riesgos criticos y estrategia de mitigacion documentada.

## Validation Command

- `openspec validate scrum-214-arquitectura-eliminar-documento --strict`
