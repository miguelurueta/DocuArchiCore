## 1. Discovery

- [ ] 1.1 Revisar ocurrencias de `MODULO_REGISTRO`, `sourceModule`, `DA_CONSULTA_LIBRE`, `GD_PRODUCCION`, `WORKFLOW`, `RADICACION` y documentar impacto real.
- [ ] 1.2 Confirmar repos impactados: `MiApp.Models`, `MiApp.Services`, `MiApp.Repository`, `MiApp.DTOs`, `DocuArchi.Api`, `DocuArchiCore`.
- [ ] 1.3 Confirmar que no se requieren cambios de tabla ni migracion historica.

## 2. OpenSpec Refinement

- [x] 2.1 Refinar `proposal.md` con objetivo real de catalogo centralizado.
- [x] 2.2 Refinar `design.md` con rutas, matrices y restricciones.
- [x] 2.3 Refinar `specs/jira-scrum-243/spec.md` con escenarios testables.
- [x] 2.4 Refinar `tasks.md` con fases de implementacion reales.
- [x] 2.5 Validar OpenSpec con `openspec.cmd validate scrum-243-implementa-catalogo-centraliado-modulos`.
- [x] 2.6 Reforzar `design.md`, `spec.md` y `tasks.md` para que la actualizacion de documentacion tecnica existente sea obligatoria y verificable.

## 3. Catalogo Central

- [ ] 3.1 Crear `MiApp.Models/Models/GestorDocumental/Common/Audit/AuditModuleCatalog.cs`.
- [ ] 3.2 Implementar constantes oficiales: `DOCUARCHI`, `WORKFLOW`, `PRODUCCION`, `RADICACION`.
- [ ] 3.3 Implementar aliases legacy y normalizacion: trim, uppercase, acentos, espacios internos.
- [ ] 3.4 Implementar `TryNormalize`, `NormalizeOrDefault`, `IsOfficial`, `TryNormalizeDeleteSource`, `IsDeleteSourceAllowed`.
- [ ] 3.5 Crear `AuditModuleCatalogTests.cs` con matriz completa de aliases e invalidos.

## 4. Delete Source Module

- [ ] 4.1 Actualizar `DeleteSourceModuleCatalog.cs` para delegar en `AuditModuleCatalog`.
- [ ] 4.2 Actualizar `DeleteDocumentoController.cs` para aceptar aliases y entregar `StorageDeleteRequest.SourceModule` oficial.
- [ ] 4.3 Ajustar `StorageDeleteRestrictionPipeline.cs` para validar fuentes oficiales.
- [ ] 4.4 Ajustar `DeleteOwnershipRule.cs` para que `DOCUARCHI` conserve semantica de `DA_CONSULTA_LIBRE` y `PRODUCCION` conserve semantica de `GD_PRODUCCION`.
- [ ] 4.5 Ajustar `DeleteDocuarchiGabinetePermissionRule.cs` para comparar contra `DOCUARCHI`.
- [ ] 4.6 Ajustar `DeleteRadicadoInventarioRule.cs` para comparar contra `PRODUCCION`.
- [ ] 4.7 Revisar `DeleteWorkflowStateRule.cs` e `IWorkflowDeleteRelationResolver.cs` para mantener semantica `WORKFLOW`.
- [ ] 4.8 Agregar pruebas de aliases Delete e invalidez de `RADICACION`.

## 5. logdocuarchi

- [ ] 5.1 Actualizar `LogDocuarchiEntryModel.cs` para usar default `DOCUARCHI`.
- [ ] 5.2 Actualizar `ILogDocuarchiRepository.cs` para normalizar `MODULO_REGISTRO` antes de insertar.
- [ ] 5.3 Definir y probar comportamiento de modulo invalido explicito: falla controlada.
- [ ] 5.4 Actualizar `IStorageDeleteWriteRepository.cs` para no escribir `context.SourceModule.Trim()` directamente.
- [ ] 5.5 Crear/ajustar `LogDocuarchiRepositoryTests.cs`.
- [ ] 5.6 Ajustar `StorageDeleteWriteRepositoryTests.cs` para `PRODUCCION`, `DOCUARCHI`, `WORKFLOW`.

## 6. Almacenamiento Workflow

- [ ] 6.1 Actualizar `WorkflowStorageLogBuilder.cs` para usar `AuditModuleCatalog.Workflow`.
- [ ] 6.2 Actualizar `WorkflowStorageLogModel.cs` para default `AuditModuleCatalog.Workflow`.
- [ ] 6.3 Ajustar `WorkflowStorageLogBuilderTests.cs`, `WorkflowStorageLogRepositoryTests.cs`, `WorkflowStorageLogServiceTests.cs`.

## 7. Reemplazo PDF

- [ ] 7.1 Revisar `ReemplazarDocumentoPdfRequest.cs` y documentar que `ModuloRegistro` acepta aliases, no texto libre.
- [ ] 7.2 Actualizar `IReemplazoPdfService.cs` para normalizar `ModuloRegistro`.
- [ ] 7.3 Si `ModuloRegistro` es null/vacio, usar `DOCUARCHI`.
- [ ] 7.4 Si `ModuloRegistro` es invalido explicito, devolver error controlado sin escribir auditoria.
- [ ] 7.5 Revisar `ReemplazoPdfController.cs` para logging/validacion sin cambiar contrato HTTP.
- [ ] 7.6 Crear/ajustar `ReemplazoPdfServiceTests.cs`.

## 8. Radicacion

- [ ] 8.1 Actualizar `RegistroLogRespuestalBuilder.cs` para normalizar modulo a `RADICACION`.
- [ ] 8.2 Revisar `RegistrarRadicacionEntranteRepository.cs` para mantener transaccion y no introducir SQL nuevo.
- [ ] 8.3 Ajustar `RegistrarRadicacionEntranteServiceTests.cs`.
- [ ] 8.4 Ajustar `RegistrarRadicacionEntranteRepositoryTransactionTests.cs`.

## 9. Documentation

- [ ] 9.1 Crear `Docs/GestorDocumental/Auditoria/SCRUM-243-Catalogo-Modulos-Auditoria.md`.
- [ ] 9.2 Incluir matriz oficial de modulos y aliases legacy.
- [ ] 9.3 Incluir diferencia entre `sourceModule` y `MODULO_REGISTRO`.
- [ ] 9.4 Incluir matriz funcional Delete y matriz de persistencia `logdocuarchi`.
- [ ] 9.5 Incluir diagrama Mermaid de normalizacion.
- [ ] 9.6 Actualizar `Docs/GestorDocumental/EliminarDocumento/StorageEngine/SCRUM-215-Implementacion-Detallada-Delete-StorageEngine.md` para reemplazar referencias funcionales obsoletas: `DA_CONSULTA_LIBRE -> DOCUARCHI`, `GD_PRODUCCION -> PRODUCCION`, `WORKFLOW` sin cambio y `RADICACION` invalido para Delete.
- [ ] 9.7 Actualizar documentacion de arquitectura final de Delete en `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/`, especialmente matrices de reglas, jerarquias, permisos, overrides y sourceModule.
- [ ] 9.8 Actualizar documentacion de `logdocuarchi` y almacenamiento workflow: `Docs/GestorDocumental/AlmacenamientoDocumental/StorageEngine/SCRUM-186-Arquitectura-LogdocuarchiWorkflow.md` y `SCRUM-186-Regresion-Legacy-LogdocuarchiWorkflow.md`.
- [ ] 9.9 Actualizar o crear documentacion tecnica para Reemplazo PDF indicando que `ModuloRegistro` acepta aliases validos, no texto libre efectivo, y que invalido explicito se rechaza.
- [ ] 9.10 Actualizar o crear documentacion tecnica para Radicacion indicando que la auditoria usa `RADICACION` oficial y que no habilita `sourceModule` de Delete.
- [ ] 9.11 Revisar los documentos tecnicos tocados por SCRUM-238 y SCRUM-215 para que no sigan recomendando consultas, pruebas, ejemplos o matrices con nombres legacy como valores canonicos.
- [ ] 9.12 Agregar una seccion de compatibilidad historica: no se migran registros viejos de `logdocuarchi`, pero reportes e integraciones deben considerar aliases historicos hasta que exista una migracion de datos separada.
- [ ] 9.13 Validar que los documentos de integracion usen solo modulos oficiales en ejemplos nuevos: `DOCUARCHI`, `WORKFLOW`, `PRODUCCION`, `RADICACION`.

## 10. E2E Evidence

- [ ] 10.1 Crear/ajustar pruebas E2E en `Tools/e2e-agent` para API `AlmacenamientoDocumental` validando que almacenamiento workflow registre modulo oficial `WORKFLOW`.
- [ ] 10.2 Crear/ajustar pruebas E2E en `Tools/e2e-agent` para API `EliminarDocumento` con `sourceModule=GD_PRODUCCION` y validar normalizacion funcional a `PRODUCCION`.
- [ ] 10.3 Crear/ajustar pruebas E2E en `Tools/e2e-agent` para API `EliminarDocumento` con `sourceModule=DA_CONSULTA_LIBRE` y validar normalizacion funcional a `DOCUARCHI`.
- [ ] 10.4 Crear/ajustar pruebas E2E en `Tools/e2e-agent` para API `EliminarDocumento` con alias workflow (`Workflow`, `WF` o `WORKFLOW DOCUMENTAL`) y validar normalizacion a `WORKFLOW`.
- [ ] 10.5 Crear/ajustar prueba E2E negativa para API `EliminarDocumento` con `sourceModule=RADICACION`, validando rechazo controlado y que no se ejecute eliminacion.
- [ ] 10.6 Validar por E2E que `logdocuarchi.MODULO_REGISTRO` quede persistido con valor oficial despues de eliminar: `DOCUARCHI`, `WORKFLOW` o `PRODUCCION`.
- [ ] 10.7 Validar por E2E que las reglas SCRUM-238 de relacion workflow no se rompan: documento relacionado a workflow no debe eliminarse desde otros modulos salvo regla master definida.
- [ ] 10.8 Guardar evidencia E2E en `Tools/e2e-agent/reports/` incluyendo request, response, modulo recibido, modulo normalizado, estado esperado y resultado.
- [ ] 10.9 Documentar en la evidencia si una prueba E2E requiere documento cargado manualmente, API levantada manualmente o datos semilla especificos.

## 11. Validation

- [ ] 11.1 Ejecutar prueba enfocada de catalogo, Delete, logdocuarchi, workflow storage, reemplazo PDF y radicacion.
- [ ] 11.2 Ejecutar `dotnet build` o justificar si el workspace lo impide.
- [ ] 11.3 Ejecutar `dotnet test` o prueba filtrada acordada.
- [ ] 11.4 Ejecutar `openspec.cmd validate scrum-243-implementa-catalogo-centraliado-modulos`.
- [ ] 11.5 Documentar evidencia, warnings y riesgos residuales.
- [ ] 11.6 Validar por busqueda que los documentos actualizados no usen `DA_CONSULTA_LIBRE`, `GD_PRODUCCION`, `Workflow`, `WF` o variantes como valores canonicos nuevos, solo como aliases legacy o historicos.
