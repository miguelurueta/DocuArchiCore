## 1. Discovery

- [x] 1.1 Revisar el issue Jira SCRUM-304 y confirmar que el objetivo es resolver contexto de tipologias externas.
- [x] 1.2 Confirmar el controller existente `DocuArchi.Api/Controllers/GestorDocumental/TipologiasDocumentales/SolicitaListaTipologiasDocumentalesController.cs`.
- [x] 1.3 Confirmar el DTO existente `MiApp.DTOs/DTOs/GestorDocumental/TipologiasDocumentales/SolicitaListaTipologiasDocumentalesRequest.cs`.
- [x] 1.4 Confirmar el service existente `MiApp.Services/Service/GestorDocumental/TipologiasDocumentales/ServiceSolicitaListaTipologiasDocumentales.cs`.
- [x] 1.5 Confirmar el repository existente `MiApp.Repository/Repositorio/GestorDocumental/TipologiasDocumentales/SolicitaListaTipologiasDocumentalesRepository.cs`.
- [x] 1.6 Confirmar que el repository actual usa Dapper directo y debe migrarse si se toca para SCRUM-304.
- [x] 1.7 Confirmar fuentes reutilizables en provider RADICACION para `ra_sii_cache_exepediente` y `ra_relacion_radicado_externo_expediente`.
- [x] 1.8 Confirmar patron existente de tabla dinamica workflow en `WorkflowInboxQueryBuilder`.

## 2. Especificacion

- [x] 2.1 Completar `proposal.md` con alcance real del resolver.
- [x] 2.2 Completar `specs/jira-scrum-304/spec.md` con requisitos testables.
- [x] 2.3 Validar OpenSpec en modo estricto.
- [x] 2.4 Actualizar `design.md` con estrategia PR multi-repo compatible.
- [x] 2.5 Actualizar `sync.md` con impacto real por repositorio.

## 3. DTO y contrato API

- [x] 3.1 Extender `SolicitaListaTipologiasDocumentalesRequest` con `IdTareaWf`, `IdRutaWf`, `NombreRutaWorkflow` opcional por compatibilidad legacy, `Radicado`, `RadicadoExterno`, `Matricula` y `NombreGabinete`.
- [x] 3.2 Mantener respuesta publica `AppResponses<List<ResponseDropdownDto>>`.
- [x] 3.3 Verificar Swagger/ProducesResponseType sin introducir DTO publico extendido de metadata.
- [x] 3.4 Validar que no se expone `ID_TIPO_DOCUMENTAL_CHEQUEO` ni `IdTipoDocumentalChequeo`.

## 4. Resolver de contexto en Services

- [x] 4.1 Crear `IContextoTipologiaResolverService`.
- [x] 4.2 Crear `ContextoTipologiaResolverService`.
- [x] 4.3 Crear modelo interno `ContextoTipologiaResuelto`.
- [x] 4.4 Integrar resolver en `ServiceSolicitaListaTipologiasDocumentales` antes del dispatch.
- [x] 4.5 Preservar compatibilidad directa por `IdTipoTramite`, `IdExpediente`, `IdSerie`, `IdSubSerie`.
- [x] 4.6 Implementar error funcional `TIPDOC-CTX-NOT-RESOLVED`.
- [x] 4.7 Rechazar `IdTipoTramite = 0` y demas ids no positivos.

## 5. Repositories y DapperCrudEngine

- [x] 5.1 Crear o reutilizar `IContextoTipologiaResolverRepository` en `MiApp.Repository/Repositorio/GestorDocumental/TipologiasDocumentales/`.
- [x] 5.2 Migrar accesos tocados de tipologias a `DapperCrudEngine + QueryOptions`.
- [x] 5.3 Implementar consulta a `configuracion_listado_ruta` para campo tramite.
- [x] 5.4 Implementar consulta a `rutas_workflow` para resolver `NombreRutaWorkflow` desde `IdRutaWf`.
- [x] 5.5 Implementar consulta segura a `dat_adic_tar{NombreRutaWorkflow}` con nombre resuelto en backend.
- [x] 5.6 Implementar lookup primario en `tipo_doc_entrante` por descripcion.
- [x] 5.7 Implementar fallback externo en `tipo_doc_entrante.nombre_tramite` con `tipo_tramite = 2`.
- [x] 5.8 Reutilizar o adaptar fuente de `ra_relacion_radicado_externo_expediente`.
- [x] 5.9 Reutilizar o adaptar fuente de `ra_sii_cache_exepediente`.
- [x] 5.10 Documentar cualquier limite de `QueryOptions` resuelto dentro del estandar.

## 6. DynamicTableQueryOptions

- [x] 6.1 Crear helper reutilizable `DynamicTableQueryOptions` o equivalente local ya existente.
- [x] 6.2 Validar tabla/ruta con regex `^[A-Za-z0-9_]+$`.
- [x] 6.3 Validar columnas dinamicas con regex de identificador.
- [x] 6.4 Centralizar construccion fisica de `dat_adic_tar{NombreRutaWorkflow}` a partir del nombre resuelto desde `rutas_workflow`.
- [x] 6.5 Rechazar espacio, punto y coma, comillas, guion, slash, punto y comentarios SQL.

## 7. DI

- [x] 7.1 Registrar services/repositories en `GestorDocumentalServiceCollectionExtensions`.
- [x] 7.2 No agregar registros manuales del modulo en `Program.cs`.
- [x] 7.3 Agregar prueba o verificacion focal de DI scoped.

## 8. Observabilidad y errores

- [x] 8.1 Agregar logs `tipologias.context.resolve.start`.
- [x] 8.2 Agregar logs de fuente workflow, externo, SII/cache y expediente.
- [x] 8.3 Agregar logs `tipologias.query.dispatch` y `tipologias.query.result`.
- [x] 8.4 Sanitizar errores tecnicos antes de respuesta.
- [x] 8.5 Incluir `requestId`, `durationMs`, `metaStatus`, `contextoSolicitado`, `contextoFinal` y `fuenteResolucion`.

## 9. Pruebas focales

- [x] 9.1 Compatibilidad directa por `IdTipoTramite`.
- [x] 9.2 Workflow sin `IdTipoTramite` resuelve desde tabla dinamica.
- [x] 9.3 Fallback externo por `tipo_doc_entrante.nombre_tramite` y `tipo_tramite = 2`.
- [x] 9.4 Radicado externo resuelve expediente y despacha como `PRODUCCION`.
- [x] 9.5 Matricula + gabinete resuelven cache SII y despacha como `PRODUCCION`.
- [x] 9.6 Contexto no resuelto retorna `TIPDOC-CTX-NOT-RESOLVED`.
- [x] 9.7 `IdTipoTramite = 0` no es valido.
- [x] 9.8 DTO publico no expone IDs legacy de lista de chequeo.
- [x] 9.9 Validacion de tabla/columna dinamica.
- [x] 9.10 Sanitizacion de errores de repository.

## 10. E2E viva

- [x] 10.1 Crear prueba opt-in en `Tools/e2e-agent/test/`.
- [x] 10.2 Hacer login real.
- [x] 10.3 Consultar API real con datos reales.
- [x] 10.4 Cubrir compatibilidad directa `RADICACION`.
- [x] 10.5 Cubrir `WORKFLOW` sin `IdTipoTramite`.
- [x] 10.6 Cubrir radicado externo hacia expediente.
- [x] 10.7 Cubrir SII/cache o diagnostico real de ausencia.
- [x] 10.8 Cubrir error controlado sin datos suficientes.
- [x] 10.9 Generar `Tools/e2e-agent/reports/summary.json`.

## 11. Documentacion tecnica

- [x] 11.1 Crear `Docs/GestorDocumental/TipologiasDocumentales/Core/SCRUM-304-resolver-contexto-tipologias-externas/`.
- [x] 11.2 Crear `01-Resumen.md`.
- [x] 11.3 Crear `02-Cambios-Tecnicos.md`.
- [x] 11.4 Crear `03-Modelo-De-Requerimientos.md`.
- [x] 11.5 Crear `04-Flujo-Oficial.md`.
- [x] 11.6 Crear `05-Contratos-Api.md`.
- [x] 11.7 Crear `06-Pruebas.md`.
- [x] 11.8 Crear `07-Documento-Tecnico-Frontend.md`.
- [x] 11.9 Crear `08-Observabilidad.md`.
- [x] 11.10 Crear `09-E2E.md`.
- [x] 11.11 Crear `10-Riesgos-Y-Compatibilidad.md`.
- [x] 11.12 Crear `11-Recopilacion-Legacy.md`.
- [x] 11.13 Crear `12-ADR-DynamicTableQueryOptions.md`.
- [x] 11.14 Crear diagramas obligatorios en `Diagramas/`.
- [x] 11.15 Actualizar documentacion existente de SCRUM-303 tipologias.
- [x] 11.16 Actualizar documentacion provider RADICACION si se reutiliza SII/externos.

## 12. Validacion y publicacion

- [x] 12.1 Ejecutar `dotnet build ..\DocuArchi.Api\DocuArchi.Api.csproj --no-restore`.
- [x] 12.2 Ejecutar tests focales `dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter TipologiasDocumentales`.
- [x] 12.3 Ejecutar E2E viva con `RUN_TIPDOC_CONTEXT_LIVE_E2E=1`.
- [x] 12.4 Ejecutar `opsxj prompt-review` sobre la documentacion tecnica del cambio.
- [x] 12.5 Ejecutar revision arquitectonica y registrar evidencia.
- [x] 12.6 Publicar con `opsxj:orchestrate:publish` solo si no hay blockers. Evidencia: PRs satelite creados para DocuArchi.Api #157, MiApp.DTOs #107, MiApp.Services #203 y MiApp.Repository #117.
