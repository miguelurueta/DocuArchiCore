## 1. Discovery

- [x] 1.1 Revisar Jira SCRUM-282 y confirmar que el alcance es integracion service-scoped de RADICACION con Cabinet Index Providers.
- [x] 1.2 Revisar `openspec/context/OPSXJ_BACKEND_RULES.md`.
- [x] 1.3 Revisar `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md`.
- [x] 1.4 Confirmar componentes existentes: `StorageContext`, `AlmacenarDocumentoCommand`, `StorageCabinetIndexSeedModel`, `CabinetIndexResolutionPoint`, `RadicacionCabinetIndexProvider`, `CabinetIndexEffectiveFieldsService`, `CabinetIndexValidationService`.
- [x] 1.5 Confirmar que SCRUM-282 no debe crear controller, endpoint, Swagger doc ni contrato JSON publico.
- [x] 1.6 Confirmar que SCRUM-282 no debe tocar upload temporal, transacciones, physical executor, repositories ni persistencia salvo excepcion documentada.

## 2. Specification and Design

- [x] 2.1 Refinar `design.md` con problema, flujo objetivo, boundaries, seed contract, validaciones, observabilidad, documentacion, pruebas y estrategia PR.
- [x] 2.2 Refinar `specs/jira-scrum-282/spec.md` con requisitos testables de integracion, provider unico, payload, validacion, no drift y E2E decision.
- [x] 2.3 Refinar `tasks.md` con fases ejecutables y gates obligatorios.
- [x] 2.4 Ejecutar `openspec.cmd validate scrum-282-integracion-provider-radicacion --strict`.

## 3. Architecture Guardrails

- [x] 3.1 Confirmar que el punto de integracion real queda antes de `_orchestrator.ExecuteAsync(context)`.
- [x] 3.2 Confirmar que no se crea pipeline paralelo ni provider execution context duplicado.
- [x] 3.3 Confirmar que `CabinetIndexResolutionPoint.ResolveAsync(context)` o un integrador minimo equivalente se usa una sola vez por request.
- [x] 3.4 Confirmar que no se mueve logica Cabinet Index a controller, transaction coordinator, physical executor ni repository.
- [x] 3.5 Confirmar que DI nuevo, si aplica, queda en extension method modular y no en bindings concretos nuevos en `Program.cs`.

## 4. Service Integration

- [x] 4.1 Localizar el punto de entrada RADICACION/storage que construye `StorageContext`.
- [x] 4.2 Inyectar o componer `ICabinetIndexResolutionPoint` en el servicio/use case adecuado.
- [x] 4.3 Ejecutar resolution despues de `BuildStorageContext(...)` y antes del orquestador de almacenamiento.
- [x] 4.4 Garantizar request-only sin `CabinetIndexSeed`: no ejecutar provider y mantener compatibilidad.
- [x] 4.5 Garantizar request con seed RADICACION: resolver policy, provider, provider context, resolution, effective fields y validation antes de storage.
- [x] 4.6 Garantizar que `BuildAsync` se ejecuta exactamente una vez.
- [x] 4.7 Garantizar que `StorageContext.CabinetIndexResolution` y `StorageContext.StorageEffectiveCamposIndexacion` llegan poblados al orquestador.
- [x] 4.8 Garantizar que errores Cabinet Index se mapean por el patron existente de storage `AppResponses<T>` sin exponer detalles sensibles.

## 5. Seed and Payload Validation

- [x] 5.1 Validar `SourceModule=RADICACION`, `ProviderKey=RADICACION` y version semver compatible.
- [x] 5.2 Validar `Payload.ModoResolucion` contra valores permitidos cuando el payload sea requerido.
- [x] 5.3 Validar que `Payload` no duplica datos comunes (`IdRespuestaRadicado`, workflow, expediente, tipo documental, area/serie/subserie).
- [x] 5.4 Validar `IdDocumentoOrigen`, `NombreGabineteOrigen` e `IdImagenOrigen` solo como fallback especializado permitido.
- [x] 5.5 Confirmar que common context se construye desde `Inventario`, `Trd`, `Expediente`, `Workflow`, `AnexoRespuesta` y `CamposIndexacion`.

## 6. Runtime Validation and Fail-Fast

- [x] 6.1 Test/validacion: policy not found detiene antes del orquestador.
- [x] 6.2 Test/validacion: policy ambiguous detiene antes del orquestador.
- [x] 6.3 Test/validacion: provider not found o duplicated detiene antes del orquestador.
- [x] 6.4 Test/validacion: provider `BuildAsync` null/incompleto detiene antes del orquestador.
- [x] 6.5 Test/validacion: resolution fields null/vacio/sin logical name detiene antes del orquestador.
- [x] 6.6 Test/validacion: merge/effective fields vacios u obligatorios vacios detiene antes del orquestador.
- [x] 6.7 Confirmar codigos `CABIDX_*` existentes o agregar al catalogo existente sin strings crudos dispersos.

## 7. No Drift Checks

- [x] 7.1 Confirmar controllers intactos.
- [x] 7.2 Confirmar endpoints y Swagger intactos.
- [x] 7.3 Confirmar JSON publico intacto, salvo documentar excepcion antes de implementarla.
- [x] 7.4 Confirmar upload temporal intacto.
- [x] 7.5 Confirmar `StorageTransactionCoordinator` sin resolucion/recalculo Cabinet Index.
- [x] 7.6 Confirmar `StoragePhysicalPhaseExecutor` sin resolucion/recalculo Cabinet Index.
- [x] 7.7 Confirmar `StorageIdentityReservationCoordinator` y `StorageDocumentMetadataAnalyzer` sin recalculo Cabinet Index.
- [x] 7.8 Confirmar SQL/persistencia/repositories intactos o excepcion aprobada con pruebas.
- [x] 7.9 Excepcion aprobada: metadata de validacion de gabinete no filtra por `VISIBLE`, porque visibilidad UI no equivale a existencia del campo.

## 8. Tests

- [x] 8.1 Agregar/ajustar tests en `tests/TramiteDiasVencimiento.Tests/StorageEngine/CabinetIndexProviders/` o `tests/TramiteDiasVencimiento.Tests/StorageEngine/`.
- [x] 8.2 Test: request sin `CabinetIndexSeed` mantiene flujo request-only compatible.
- [x] 8.3 Test: request con seed RADICACION ejecuta resolution antes del orquestador.
- [x] 8.4 Test: provider `BuildAsync` se ejecuta una sola vez.
- [x] 8.5 Test: el orquestador recibe `StorageContext.CabinetIndexResolution` poblado.
- [x] 8.6 Test: el orquestador recibe `StorageContext.StorageEffectiveCamposIndexacion` poblado.
- [x] 8.7 Test: fail-fast por policy/provider/payload/validation no invoca orquestador.
- [x] 8.8 Test: document type frontend-owned se preserva.
- [x] 8.9 Test: TRD heredable/fallback mantiene cobertura existente.
- [x] 8.10 Test DI si se agrega nuevo servicio/integrador.
- [x] 8.11 Test repositorio: `StorageGabineteMetadataRepository.GetFieldsAsync` no agrega filtro `VISIBLE` para metadata de validacion.
- [x] 8.12 Test: provider RADICACION ubica expediente desde indice de documento origen cuando el request no envia expediente.
- [x] 8.13 Test: campos provider-only ausentes de la metadata del gabinete destino se omiten antes del merge.

## 9. Documentation

- [x] 9.1 Crear `Docs/GestorDocumental/AlmacenamientoDocumental/Core/ProviderRadicacion/SCRUM-282-integracion-provider-radicacion/README.md` como indice unico de raiz.
- [x] 9.2 Agrupar documentacion tecnica en `Tecnico/` (`Modelo-De-Requerimientos`, `Cambios-Tecnicos`, `Funciones`, `Contratos`, `Observabilidad`, `Riesgos-Y-Compatibilidad`).
- [x] 9.3 Crear documento tecnico frontend en `Integracion-Frontend/README.md`, alineado con SCRUM-250.
- [x] 9.4 Agrupar evidencia de pruebas en `Pruebas/README.md` con comandos, escenarios, resultados y E2E evidencia/bloqueo.
- [x] 9.5 Crear diagramas Mermaid especializados en dos grupos: `Diagramas/Integracion-Almacenamiento/` y `Diagramas/Provider-RADICACION/`.
- [x] 9.6 Crear `Diagramas/README.md` como indice, sin diagramas sueltos en `Diagramas/`.
- [x] 9.7 Crear `Prompts/` para memoria tecnica del provider.
- [x] 9.8 Confirmar que no quedan documentos sueltos en la raiz del paquete SCRUM-282 salvo `README.md`.
- [x] 9.9 Confirmar que documentos antiguos no se pisan y eliminar duplicados de diagramas reemplazados por los dos grupos especializados.
- [x] 9.10 Crear/actualizar `Docs/Architecture/Almacenamiento/CabinetIndexProviders/Tickets/SCRUMCORE-282/`.
- [x] 9.11 Actualizar README/arquitectura/secuencia de Cabinet Index Providers si cambia el flujo base.

## 10. Validation Commands

- [x] 10.1 Ejecutar `openspec.cmd validate scrum-282-integracion-provider-radicacion --strict`.
- [x] 10.2 Ejecutar `dotnet build DocuArchiCore.sln`.
- [x] 10.3 Ejecutar `dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~CabinetIndexProviders|FullyQualifiedName~Almacenamiento"`.
- [x] 10.4 Ejecutar tests adicionales de DI/mapping/contract/controller solo si el diff toca DI, DTO/Model mapping, JSON o API.
- [x] 10.5 Ejecutar E2E obligatoria en `Tools/e2e-agent/` con `POST /api/gestor-documental/almacenamiento` HTTP 200.
- [x] 10.6 Registrar evidencia directa de tablas: gabinete destino, inventario y `ra_anexos_respuesta`.

## 11. Architecture Review Before Publish

- [x] 11.1 Ejecutar revision contra backend-architecture-review sobre el diff final.
- [x] 11.2 Registrar `architecture-review.json` asociado al commit HEAD.
- [x] 11.3 Corregir hallazgos bloqueantes antes de `opsxj:orchestrate:publish`.
- [x] 11.4 Confirmar endpoints, JSON publico, upload temporal, SQL/persistencia y coordinadores storage intactos.
- [x] 11.5 Confirmar PR composition strategy final en `design.md` si la implementacion real cambia repos impactados.

## 12. Publish

- [x] 12.1 Ejecutar `opsxj:orchestrate:publish` solo con OpenSpec valido, tests verdes, E2E obligatoria documentada y architecture review vigente.
- [x] 12.2 Entregar archivos modificados por repo, pruebas ejecutadas, documentacion creada/actualizada, riesgos residuales y justificacion E2E.

## 13. Legacy RADICACION Rework

- [x] 13.1 Validar estructura real de tablas legacy con el provider del repo (`IDapperCrudEngine`, `QueryOptions`, `DefaultAlias`) para `DA`, `WFR` y `WF`; no usar cliente MySQL externo ni acceso fuera del provider.
- [x] 13.2 Implementar lectura de `system1.NOMBRE -> id_gabinete` para comparar con `system1_id_gabinete`.
- [x] 13.3 Implementar fuente plantilla radicacion -> gabinete: `ra_registro_general_radicacion`, `system_plantilla_radicado`, `ra_relacion_plantilla_gabinete`, `ra_campos_relacionados_plantilla_gabinete` y tabla dinamica de plantilla por `Consecutivo_Rad`.
- [x] 13.4 Implementar poblado automatico del campo radicado del gabinete y `ENLASE` desde el radicado comun cuando existan en metadata destino.
- [x] 13.5 Implementar resolver de expediente vinculante equivalente a `SolicitaEstructuraExpedienteDocumentoVinculante`: expediente directo, plantilla interna, SII/radicado externo, relacion workflow-expediente y fallback por documento origen.
- [x] 13.6 Introducir contrato interno `IRadicacionExpedienteResolverStrategy` dentro del boundary del provider RADICACION con `Name`, `Priority`, `CanResolve` y `ResolveAsync`.
- [x] 13.7 Implementar estrategias iniciales: expediente explicito, plantilla interna por radicado, `ProviderSpecificExternalStrategy`, relacion workflow-expediente y fallback documento origen/gabinete.
- [x] 13.8 Implementar `ProviderSpecificExternalStrategy` para `ProveedorExterno=SII` usando `MatriculaSII`/`ra_sii_cache_exepediente` y para radicado externo usando `ra_relacion_radicado_externo_expediente`.
- [x] 13.9 Garantizar que futuras integraciones externas puedan agregarse como estrategias/subestrategias sin modificar controllers, transaction coordinator, physical storage ni storage base.
- [x] 13.10 Implementar resultado estructurado del provider para expediente resuelto: `IdExpediente`, `IdTipoExpediente`, `Expediente`, TRD/unidad y source trace, ademas de `CamposIndexacion`.
- [x] 13.11 Aplicar el expediente estructurado al `StorageContext` en el punto de integracion previo al orquestador mediante adaptador minimo, sin mover busquedas RADICACION a almacenamiento base.
- [x] 13.12 Implementar lectura de `expediente_archivo` para `ID_EXPEDIENTE`, `ID_TIPO_EXPEDIENTE`, `EXPEDIENTE`, TRD, nombres de area/serie/subserie e `ID_TIPO_UNIDAD_DOCUMENTAL`.
- [x] 13.13 Implementar relacion expediente -> gabinete por defecto usando `ra_gabexp_relacion_index_gabinete_expediente`, `ra_gabexp_relacion_campos_gabinete_expediente`, `ra_gabexp_campos_detalle_expediente` y `detalle_gabienete`.
- [x] 13.14 Garantizar que `ID_TIPODOCUMENTO` y `TIPODOCUMENTO` sigan siendo frontend-owned desde `Trd` y no puedan ser sobrescritos por plantilla, expediente ni documento origen.
- [x] 13.15 Actualizar pruebas unitarias del provider/source/repositories para las rutas legacy, `ProviderSpecificExternalStrategy`, campos ocultos y prioridad de fuentes.
- [x] 13.16 Agregar prueba que demuestre que un expediente resuelto por provider se propaga a inventario/indice como estructura y no solo como campo dinamico del gabinete.
- [x] 13.17 Actualizar fixture E2E para no enviar campos heredados manuales en `CamposIndexacion` ni origen explicito en payload en la ruta principal.
- [x] 13.18 Ejecutar E2E obligatoria con evidencia real de filas en gabinete destino, inventario y `ra_anexos_respuesta`.
- [x] 13.19 Actualizar documentacion tecnica y `architecture-review.json` con la implementacion legacy final.

## 14. Technical Debt Closure Before SCRUM Close

- [x] 14.1 Registrar `IRadicacionLegacySourceRepository.cs` como artefacto obligatorio del cambio y cubrirlo por DI/test para que no quede fuera de entrega.
- [x] 14.2 Eliminar uso de `JSON_OBJECT` en lecturas legacy RADICACION y reemplazarlo por proyecciones compatibles `F0..Fn` mediante `IDapperCrudEngine`.
- [x] 14.3 Evitar perdida silenciosa de campos cuando haya mas de 40 mappings procesando las relaciones por lotes.
- [x] 14.4 Evitar silenciamiento tecnico en plantilla legacy: las excepciones deben subir al service boundary para quedar como warning observable.
- [x] 14.5 Separar metadata de gabinete backend/indexable de metadata visible UI: backend debe listar todos los campos, UI debe filtrar `VISIBLE=1`.
- [x] 14.6 Agregar prueba unitaria que impide regresion a `JSON_OBJECT` en relacion expediente-gabinete.
- [x] 14.7 Agregar prueba unitaria de `GetIndexableFieldsAsync` sin `VISIBLE` y `GetVisibleFieldsAsync` con `VISIBLE=1`.
- [x] 14.8 Agregar cobertura DI de `IRadicacionLegacySourceRepository`.

## 15. Mandatory E2E Closure Matrix

- [x] 15.1 E2E principal CORRESPO con `CamposIndexacion=[]`, `Inventario.Radicado=2600466700021`, `AnexoRespuesta.IdRespuestaRadicado=672` y evidencia en `CORRESPO`, inventario e `ra_anexos_respuesta`.
- [x] 15.2 E2E de concurrencia CORRESPO con `--concurrency 3 --duration 1s`, validando IDs unicos, anexos creados, sin `deadlock`, sin duplicados y sin HTTP 500.
- [x] 15.3 E2E `ProviderSpecificExternalStrategy` para radicado externo/SII con evidencia de expediente resuelto y almacenamiento real.
- [x] 15.4 E2E radicado-only sin `StorageAnexoRespuesta.IdRespuestaRadicado` cuando aplique, validando inferencia automatica o warning funcional documentado.
- [x] 15.5 Registrar en documentacion existente los comandos, reportes JSON/HTML, IDs creados y consultas de verificacion por tabla.

## 16. Documentation Closure

- [x] 16.1 Actualizar `SCRUM-250-Integracion-Frontend-AnexosRespuesta.md` con la separacion `CamposIndexacion` provider/indexable vs campos visibles UI.
- [x] 16.2 Actualizar documentacion SCRUM-282 core con deuda tecnica cerrada, compatibilidad SQL sin `JSON_OBJECT`, warnings observables y matriz E2E.
- [x] 16.3 Actualizar README/arquitectura Cabinet Index Providers con la regla: `VISIBLE=0` no impide llenado backend.
- [x] 16.4 Regenerar o actualizar `architecture-review.json` despues de pruebas finales.

## 17. Corrective Multi-Repo Closure

- [x] 17.1 Releer `Docs/Architecture/DevWorkflow/` y `Docs/Architecture/MultiRepo/` para validar el flujo oficial multi-repo antes de mergear satelites restantes.
- [x] 17.2 Corregir `sync.md` para declarar impacto real en `MiApp.Models`, `MiApp.Repository`, `MiApp.Services`, `DocuArchi.Api` y `DocuArchiCore`.
- [x] 17.3 Corregir `design.md` para cambiar `single_repo` por `multi_repo_compatible_sequence` y registrar el PR plan real.
- [x] 17.4 Aplicar puente compatible en `MiApp.Repository` para que PR #106 compile contra consumidores actuales en `main`.
- [x] 17.5 Validar y publicar el puente de `MiApp.Repository`, rerun CI de PR #106 y mergear solo si queda verde.
- [x] 17.6 Rerun CI de `MiApp.Services` PR #186 despues de mergear Repository y mergear solo si queda verde.
- [x] 17.7 Rerun CI de `DocuArchi.Api` PR #143 despues de mergear Services/Repository y mergear solo si queda verde.
- [x] 17.8 Crear o actualizar follow-up coordinador en `DocuArchiCore` con estado real, full reconstruct final y ejecutar `opsxj:orchestrate:archive`.
