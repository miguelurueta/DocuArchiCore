## 1. Discovery and Alignment

- [x] 1.1 Confirmar alcance de SCRUM-216 contra estado actual: endpoint delete vigente, use case en `DELETE_NOT_IMPLEMENTED`.
- [x] 1.2 Confirmar fuentes de datos reutilizables para resolver metadata por `idAlmacen` (incluido `NombreGabinete`) sin cambiar contrato HTTP.
- [x] 1.3 Confirmar códigos funcionales esperados y mapeo `meta.status`/HTTP en conjunto con lineamientos de `OPSXJ_BACKEND_RULES`.

## 2. Restriction Pipeline Contracts

- [x] 2.1 Crear/ajustar interfaces `IStorageDeleteRestriction` e `IStorageDeleteRestrictionPipeline`.
- [x] 2.2 Crear/ajustar modelos `StorageDeleteRestrictionContext`, `StorageDeleteRestrictionResult`, `StorageDeleteRestrictionError` y snapshot mínimo.
- [x] 2.3 Implementar validación runtime central (`DELETE_RUNTIME_INVALID`) previa a reglas de negocio.

## 3. Business Rules Implementation

- [x] 3.1 Implementar regla de existencia documental (`DELETE_NOT_FOUND`).
- [x] 3.2 Implementar regla de ya eliminado (`DELETE_ALREADY_REMOVED`) con política de conflicto.
- [x] 3.3 Implementar regla de ownership/autorización (`DELETE_FORBIDDEN_OWNER`).
- [x] 3.4 Implementar reglas de estado workflow/expediente (`DELETE_WORKFLOW_BLOCKED`, `DELETE_EXPEDIENTE_BLOCKED`).
- [x] 3.5 Implementar reglas de firma/firmas versionadas con bypass de privilegio master (`DELETE_SIGNED_DOCUMENT_BLOCKED`, `DELETE_SIGNED_VERSIONS_BLOCKED`).
- [x] 3.6 Implementar regla de consistencia de snapshot (`DELETE_SNAPSHOT_INCONSISTENT`).
- [x] 3.7 Garantizar que excepciones de reglas se conviertan en `DELETE_RULE_EXECUTION_FAILED` con logging estructurado.

## 4. Use Case and API Integration

- [x] 4.1 Integrar pipeline en `EliminarDocumentoUseCase` reemplazando retorno fijo `DELETE_NOT_IMPLEMENTED`.
- [x] 4.2 Mantener ruta base del endpoint/controller y requerir `NombreGabinete` + `SourceModule` por query.
- [x] 4.3 Mapear resultado de pipeline a `AppResponses<StorageDeleteResult?>` y `meta.status` consistente con controller actual.
- [x] 4.4 Registrar DI del pipeline y reglas con ciclo de vida `Scoped`.

## 5. Tests and Evidence

- [x] 5.1 Crear pruebas unitarias del pipeline (runtime invalid, orden, agregación de errores, excepción controlada).
- [x] 5.2 Crear pruebas unitarias por reglas críticas (not found, already removed, firma con/sin master).
- [x] 5.3 Actualizar pruebas del use case/controller para validar mapping final de errores.
- [x] 5.4 Ejecutar `dotnet test` focal y documentar resultados.

## 6. Documentation and Validation

- [x] 6.1 Actualizar documentación técnica en `Docs/GestorDocumental/EliminarDocumento/StorageEngine/` (arquitectura, implementación, pruebas, observabilidad, metadata).
- [x] 6.2 Ejecutar validación OpenSpec del cambio y corregir hallazgos.
- [x] 6.3 Dejar evidencia final de archivos modificados, pruebas ejecutadas y riesgos residuales.
