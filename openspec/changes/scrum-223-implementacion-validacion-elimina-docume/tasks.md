## 1. Discovery and Alignment

- [x] 1.1 Confirmar alcance final: validación de documento compartido sin side effects.
- [x] 1.2 Confirmar tablas/columnas legacy: `ra_cd_doumentos_gabinete_compartidos` y `ra_cd_documentos_compartidos`.
- [x] 1.3 Confirmar que no se modifica contrato del endpoint delete ni `AppResponses`.
- [x] 1.4 Confirmar política de coexistencia con reglas vigentes y prioridad de ejecución.

## 2. OpenSpec Refinement

- [x] 2.1 Refinar `design.md` con arquitectura, orden de regla y frontera de side effects.
- [x] 2.2 Refinar `specs/jira-scrum-223/spec.md` con requisitos verificables y escenarios.
- [x] 2.3 Refinar `tasks.md` con pasos ejecutables por capa.

## 3. Models and Contracts

- [x] 3.1 Extender `StorageDeleteSnapshot` con flags de compartido (`HasSharedDocumentRelation`, `SharedDocumentRecordId`, `IsSharedDocumentRecordActive`).
- [x] 3.2 Ajustar contratos en `IStorageDeleteLookupRepository` para consultas de relación y existencia principal.
- [x] 3.3 Ajustar contratos en `IStorageDeleteRestrictionDataProvider` para resolución de estado compartido.

## 4. Repository Implementation

- [x] 4.1 Implementar `GetSharedDocumentRecordIdByImageAndGabineteAsync(...)`.
- [x] 4.2 Implementar `ExistsSharedDocumentRecordAsync(...)`.
- [x] 4.3 Aplicar validaciones defensivas (`idAlmacen`, `nombreGabinete`, `defaultDbAlias`).
- [x] 4.4 Aplicar `DapperCrudEngine + QueryOptions` (sin SQL inseguro/manual).
- [x] 4.5 Incorporar `try/catch` y logs estructurados.

## 5. Provider Implementation

- [x] 5.1 Implementar resolución de estado compartido (método dedicado o inline en snapshot).
- [x] 5.2 Normalizar datos de salida para snapshot (`id=0` cuando no aplica).
- [x] 5.3 Manejar relación huérfana como `allow` con marca explícita.

## 6. Rule and Pipeline

- [x] 6.1 Crear `DeleteSharedDocumentRule` en `Restriction/Rules`.
- [x] 6.2 Definir `Order` para ejecutar después de `DeleteDocumentExistsRule`.
- [x] 6.3 Garantizar que la regla no bloquee por defecto y no muta BD.
- [x] 6.4 Verificar que no introduce ambigüedad con `DeleteOwnershipRule`, `DeleteWorkflowStateRule`, `DeleteSignedDocumentRule` y `DeleteSignedVersionsRule`.
- [x] 6.5 Registrar la regla en `Program.cs` y confirmar orden efectivo del pipeline.

## 7. Automated Tests

- [x] 7.1 Crear `DeleteSharedDocumentRuleTests` con escenarios de relación/no relación/huérfana.
- [x] 7.2 Ajustar pruebas de pipeline para validar orden y coexistencia.
- [x] 7.3 Crear/ajustar pruebas de provider/repository para errores y validaciones runtime.
- [x] 7.4 Ejecutar `dotnet build` y `dotnet test`, registrando `passed/failed/skipped`.

## 8. Technical Documentation

- [x] 8.1 Actualizar `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-216-Implementacion-Validacion-Delete-StorageEngine.md`.
- [x] 8.2 Actualizar `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-216-Pruebas-Validacion-Delete-StorageEngine.md`.
- [x] 8.3 Documentar diagrama de secuencia de validación y matriz de precedencia de reglas.
- [x] 8.4 Incluir sección explícita de “sin side effects en validación”.

## 9. Validation and Publish Readiness

- [x] 9.1 Ejecutar `openspec validate scrum-223-implementacion-validacion-elimina-docume`.
- [x] 9.2 Verificar que `design/spec/tasks` estén alineados y sin contradicciones.
- [x] 9.3 Preparar evidencia para `opsxj:orchestrate:publish`.
