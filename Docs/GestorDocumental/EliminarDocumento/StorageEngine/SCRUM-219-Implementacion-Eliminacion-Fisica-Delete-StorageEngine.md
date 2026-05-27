# SCRUM-219 — Implementación Eliminación Física Delete StorageEngine

## Objetivo

Implementar la fase física post-commit del flujo `EliminarDocumento` como contraparte paritaria de `AlmacenamientoDocumental`.

## Alcance implementado

- Se agregó fase física en el orquestador de delete:
  - `DB phase` (ya existente) -> `Physical phase` (nuevo).
- Se agregaron componentes en `MiApp.Services`:
  - `IStorageDeletePhysicalExecutor` / `StorageDeletePhysicalExecutor`
  - `IStorageDeleteCompensationService` / `StorageDeleteCompensationService`
  - `IStorageDeleteAuditService` / `StorageDeleteAuditService`
- Se extendió `StorageDeleteMutationReport` con `Carpeta` para resolver carpeta física legacy.
- Se extendió `StorageDeleteTransactionResult` para incluir `PhysicalResult`.
- Se agregó `StorageDeletePhysicalResult` en `MiApp.Models`.
- Se registraron nuevos servicios en DI (`DocuArchi.Api/Program.cs`).

## Paridad con AlmacenamientoDocumental

Contraparte implementada:

- Storage crea archivo principal `DIG########.<ext>` -> Delete físico elimina `DIG########*` con extensiones permitidas.
- Storage crea XML técnico `FXL########.xml` -> Delete físico elimina `FXL########.xml`.
- Storage usa resolución física legacy por gabinete/disco/carpeta -> Delete físico reutiliza:
  - `IStorageRouteRepository`
  - `IStorageFolderLegacyPolicy`
  - `IStoragePathResolver`

## Seguridad y validaciones

- No se ejecuta fase física si:
  - `DbCommitSuccess = false`
  - `ReadyForPhysicalPhase = false`
- Validación de ruta con `ResolveSafePath` (anti-traversal).
- Eliminación solo de candidatos permitidos (`DIG` + whitelist de extensiones / segmentos numerados).

## Códigos funcionales usados

- `DELETE_PHYSICAL_OK`
- `DELETE_PHYSICAL_OK_MISSING`
- `DELETE_PHYSICAL_INVALID_REPORT`
- `DELETE_PHYSICAL_SKIPPED_DB_NOT_COMMITTED`
- `DELETE_PHYSICAL_PATH_INVALID`
- `DELETE_PHYSICAL_FAILED`
- `DELETE_COMPENSATION_EXECUTED`
- `DELETE_COMPENSATION_FAILED`

## No alcance

- No recalcula snapshot.
- No modifica endpoint/contrato HTTP.
- No reejecuta reglas funcionales del restriction pipeline.
- No revierte mutaciones DB principales post-commit.
