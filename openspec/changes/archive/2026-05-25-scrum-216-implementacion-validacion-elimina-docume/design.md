## Context

- Jira issue key: SCRUM-216
- Jira summary: IMPLEMENTACION-VALIDACION-ELIMINA-DOCUMENTO
- Jira URL: https://contasoftcompany.atlassian.net/browse/SCRUM-216

## Context Reference

- openspec/context/multi-repo-context.md
- openspec/context/OPSXJ_BACKEND_RULES.md

## Problem Statement

El cambio `SCRUM-216` requiere convertir el endpoint de eliminación documental (ya expuesto en `DELETE /api/gestor-documental/eliminar-documento/{idAlmacen}`) en una validación funcional real previa a la fase transaccional.

Actualmente:
- El controller solo arma `StorageDeleteRequest` con `IdAlmacen` + claims.
- El use case retorna `DELETE_NOT_IMPLEMENTED`.
- En almacenamiento (`POST`) sí existe `NombreGabinete`; en delete se decidió requerirlo por query junto con `sourceModule`.

La validación a implementar debe:
- Mantener la ruta HTTP actual (`.../{idAlmacen}`) y requerir `nombreGabinete` + `sourceModule` por query.
- Resolver metadata documental en backend a partir de `idAlmacen` validando gabinete contra `system1` y tabla dinámica.
- Bloquear la eliminación con códigos funcionales estables cuando no se cumplan reglas de negocio.

## Approach

- Implementar un `restriction pipeline` en dominio `EliminarDocumento` con validación runtime, reglas ordenadas y agregación de errores.
- Reutilizar servicios/repositorios existentes para consultas (sin SQL manual ni escrituras).
- Traducir resultado del pipeline a `AppResponses<T>` en use case y mantener mapeo HTTP en controller.
- Cubrir el flujo con tests unitarios (pipeline/reglas) y tests de contrato del use case.

## Scope

Incluye:
- Interfaces y modelos de resultado/error del pipeline de restricciones.
- Contexto de restricción y snapshot mínimo de lectura.
- Reglas base de negocio (existencia, eliminado previo, ownership, workflow, expediente, firma, consistencia de snapshot).
- Integración del pipeline dentro del use case de delete.
- Registro DI y observabilidad por regla.
- Pruebas y documentación técnica de soporte.

No incluye:
- Eliminación física de archivos.
- Eliminación transaccional DB/FS.
- Cambios de ruta base del endpoint.
- Refactorización de módulos no relacionados.

## Key Design Decisions

1. Contrato de entrada del delete
- Se conserva `idAlmacen` como identificador de recurso a eliminar.
- `nombreGabinete` y `sourceModule` se reciben por query y son obligatorios.
- `nombreGabinete` se valida contra `system1` y la tabla dinámica del gabinete como fuente de verdad.

2. Política de errores
- El pipeline no retorna HTTP ni `AppResponses`; retorna resultado de dominio (`CanDelete` + errores).
- El use case mapea códigos funcionales a `meta.status` y el controller mantiene el mapeo HTTP existente.

3. Seguridad y privilegios
- Reglas de firma deben soportar bypass por privilegio master firma reutilizando servicio/permisos existente.
- No se permiten hardcodes de privilegios.

4. Idempotencia de negocio
- Documento ya eliminado se trata como bloqueo funcional `DELETE_ALREADY_REMOVED` (esperado 409).

## Validation and Error Mapping

- `DELETE_RUNTIME_INVALID` -> `validation` (400)
- `DELETE_NOT_FOUND` -> `not_found` (404)
- `DELETE_FORBIDDEN_OWNER` -> `forbidden` (403)
- `DELETE_ALREADY_REMOVED` -> `business` (409)
- `DELETE_WORKFLOW_BLOCKED` -> `business` (409)
- `DELETE_EXPEDIENTE_BLOCKED` -> `business` (409)
- `DELETE_SIGNED_DOCUMENT_BLOCKED` -> `business` (409)
- `DELETE_SIGNED_VERSIONS_BLOCKED` -> `business` (409)
- `DELETE_SNAPSHOT_INCONSISTENT` -> `business` (409)
- `DELETE_RULE_EXECUTION_FAILED` -> `error` (500)

## Test Strategy

- Pruebas unitarias del pipeline:
  - runtime invalid
  - orden de reglas
  - agregación de errores
  - control de excepciones por regla
- Pruebas unitarias por regla crítica:
  - firma con/sin privilegio master
  - documento inexistente/eliminado
- Pruebas del use case:
  - traducción pipeline -> `AppResponses`
  - estatus/meta esperado por tipo de bloqueo

## Risks

- Dependencias legacy de consulta pueden no exponer toda la metadata requerida para snapshot.
- Posibles inconsistencias de datos históricos por `idAlmacen` huérfano.
- Riesgo de regresión en permisos de firma si la fuente de privilegios no está unificada.
