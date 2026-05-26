## 1. Discovery and Alignment

- [x] 1.1 Confirmar alcance final: validacion produccion-radicado sin side effects en pipeline.
- [x] 1.2 Confirmar tablas/columnas legacy: `registro_producion_documental` y `ra_pro_relacion_rad_interno`.
- [x] 1.3 Confirmar coexistencia con reglas globales y por modulo ya implementadas.
- [x] 1.4 Confirmar que no se cambia endpoint delete ni `AppResponses`.
- [x] 1.5 Confirmar matriz de precedencia actual (globales vs modulo) y fijar `Order` objetivo sin ambiguedad.
- [x] 1.6 Confirmar inventario de reutilizacion: metodos/clases existentes a extender y componentes nuevos minimos.

## 2. OpenSpec Refinement

- [x] 2.1 Refinar `design.md` con arquitectura, precedencia de reglas y frontera de side effects.
- [x] 2.2 Refinar `specs/jira-scrum-224/spec.md` con requisitos verificables y escenarios de compatibilidad.
- [x] 2.3 Refinar `tasks.md` con pasos por capa y rutas exactas de implementacion.

## 3. Models and Contracts

- [x] 3.1 Extender `MiApp.Models/Models/GestorDocumental/EliminarDocumento/StorageDeleteSnapshot.cs` con:
  - `HasProduccionRecord`
  - `ProduccionRecordId`
  - `HasRadicadoRelacion`
  - `RadicadoRelacionado`
- [x] 3.2 Extender `MiApp.Repository/Repositorio/GestorDocumental/EliminarDocumento/IStorageDeleteLookupRepository.cs` con:
  - `GetProduccionRecordIdByDocumentoGabineteAsync(...)`
  - `GetRadicadoByProduccionRecordIdAsync(...)`
- [x] 3.3 Extender `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/IStorageDeleteRestrictionDataProvider.cs` para resolver estado produccion-radicado.

## 4. Repository Implementation

- [x] 4.1 Implementar query read-only para buscar `ID_REGISTRO_PRODUCION_DOCUMENTAL` por documento+gabinete.
- [x] 4.2 Implementar query read-only para buscar `RADICADO` por id de produccion.
- [x] 4.3 Aplicar validaciones defensivas (`idAlmacen`, `nombreGabinete`, `defaultDbAlias`).
- [x] 4.4 Usar `DapperCrudEngine + QueryOptions` (sin SQL inseguro/manual).
- [x] 4.5 Implementar `try/catch` y logs estructurados.

## 5. Provider Implementation

- [x] 5.1 Resolver estado produccion-radicado y mapearlo a snapshot.
- [x] 5.2 Normalizar `RadicadoRelacionado` con trim y defaults consistentes.
- [x] 5.3 Manejar ausencia de registro como `allow` sin bloquear.

## 6. Rule and Pipeline

- [x] 6.1 Crear `MiApp.Services/Service/GestorDocumental/EliminarDocumento/Restriction/Rules/DeleteProductionRadicadoRule.cs`.
- [x] 6.2 Definir `Order` para ejecutar despues de `DeleteDocumentExistsRule`.
- [x] 6.3 Garantizar regla read-only y sin bloqueos funcionales en esta iteracion.
- [x] 6.4 Verificar no ambiguedad con `DeleteOwnershipRule`, `DeleteWorkflowStateRule`, `DeleteSignedDocumentRule`, `DeleteSignedVersionsRule`.
- [x] 6.5 Registrar regla en `DocuArchi.Api/Program.cs` y confirmar orden efectivo en pipeline.
- [x] 6.6 Ejecutar chequeo de no solapamiento funcional: esta regla no reemplaza ni duplica causal de reglas existentes.

## 7. Automated Tests

- [x] 7.1 Crear `DocuArchiCore/tests/TramiteDiasVencimiento.Tests/DeleteProductionRadicadoRuleTests.cs`.
- [x] 7.2 Ajustar pruebas de provider/repository para casos: con produccion, sin produccion, con radicado, sin radicado, error tecnico.
- [x] 7.3 Ajustar `StorageDeleteRestrictionPipelineTests` para validar precedencia global vs modulo.
- [x] 7.4 Verificar explicitamente que no hay `UPDATE` en etapa de validacion.

## 8. Technical Documentation

- [x] 8.1 Actualizar `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-216-Implementacion-Validacion-Delete-StorageEngine.md`.
- [x] 8.2 Agregar secciones: regla nueva, orden, precedencia, no-side-effects, interaccion con reglas existentes.
- [x] 8.3 Actualizar `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-216-Pruebas-Validacion-Delete-StorageEngine.md`.
- [x] 8.4 Agregar matriz de escenarios produccion-radicado y evidencia de pruebas.
- [x] 8.5 Crear `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-224-Implementacion-Validacion-Eliminar-Documento-Radicado-Delete-StorageEngine.md`.
- [x] 8.6 Crear `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-224-Pruebas-Validacion-Eliminar-Documento-Radicado-Delete-StorageEngine.md`.
- [x] 8.7 Crear `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-224-Observabilidad-Validacion-Eliminar-Documento-Radicado-Delete-StorageEngine.md`.
- [x] 8.8 Crear `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-224-Metadata.md`.
- [x] 8.9 Documentar decision de reutilizacion (que se reutiliza, que se extiende, que no se toca).

## 9. Validation and Publish Readiness

- [x] 9.1 Ejecutar `openspec validate scrum-224-implementacion-validacion-eliminar-docum`.
- [x] 9.2 Ejecutar `dotnet build` y `dotnet test` en repos impactados.
- [x] 9.3 Consolidar evidencia para `opsxj:orchestrate:publish -- SCRUM-224 -NonInteractive`.
- [x] 9.4 Adjuntar evidencia de no ambiguedad (orden final de reglas + tabla de compatibilidad por regla).
