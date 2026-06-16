## 1. Discovery

- [x] 1.1 Releer Jira SCRUM-281 y confirmar que el alcance es merge/validacion interna de Cabinet Index Providers para RADICACION.
- [x] 1.2 Revisar `Docs/Architecture/Almacenamiento/CabinetIndexProviders/Prompts-Radicacion/PROMPT-04-merge-validacion-campos-gobernados.md`.
- [x] 1.3 Revisar documentacion existente de SCRUM-267 y ADR de ownership antes de modificar comportamiento.
- [x] 1.4 Confirmar componentes reales existentes: `CabinetIndexEffectiveFieldsService`, `CabinetIndexFieldOwnershipPolicy`, `CabinetIndexValidationService`, `CabinetIndexResolutionPoint`, `StorageCabinetIndexProviderPolicy`.
- [x] 1.5 Confirmar si los satelites `MiApp.Models`, `MiApp.Services` y `DocuArchi.Api` tienen branch/checkouts listos para implementacion.

## 2. Architecture Guardrails

- [x] 2.1 Leer `openspec/context/OPSXJ_BACKEND_RULES.md`.
- [x] 2.2 Leer `Docs/Architecture/Core/Skills/backend-architecture-review-skill-draft.md`.
- [x] 2.3 Confirmar que este SCRUM no crea controller, endpoint, Swagger doc ni contrato JSON publico.
- [x] 2.4 Confirmar que este SCRUM no toca persistencia ni repositories.
- [x] 2.5 Confirmar que cualquier DI nuevo se registra en extension method modular, no con bindings concretos en `Program.cs`.
- [x] 2.6 Confirmar que el merge generico no hardcodea `RADICACION`; la excepcion debe venir de policy/catalogo.

## 3. Specification and Design

- [x] 3.1 Refinar `design.md` con problema, objetivos, no-objetivos, flujo, ownership matrix, validaciones, observabilidad y estrategia PR.
- [x] 3.2 Refinar `specs/jira-scrum-281/spec.md` con requisitos testables de merge, ownership, validacion, observabilidad y no drift API/persistencia.
- [x] 3.3 Refinar `tasks.md` con fases ejecutables y validaciones obligatorias.
- [x] 3.4 Ejecutar `openspec.cmd validate scrum-281-implementacion-validacion-campos-provide --strict`.

## 4. Ownership Policy and Merge Implementation

- [x] 4.1 Localizar la definicion actual de estrategias de ownership y confirmar si ya soporta `FrontendOwned` y `ProviderOwned`.
- [x] 4.2 Agregar o ajustar soporte para `ProviderOwnedWhenSourceExists`, `SeedFallback`, `ConflictFail` y `ConflictWarnAndKeepFrontend` solo si faltan.
- [x] 4.3 Configurar o extender policy/catalogo para RADICACION con los campos frontend-owned:
  - `ID_TIPODOCUMENTO`
  - `TIPODOCUMENTO`
  - `IdTipoDocumento`
  - `NombreTipoDocumento`
- [x] 4.4 Configurar o extender policy/catalogo para RADICACION con campos `ProviderOwnedWhenSourceExists`:
  - `ID_AREA`
  - `ID_SERIE`
  - `ID_SUB_SERIE`
  - `NOMBREAREA`
  - `NOMBRESERIE`
  - `NOMBRESUBSERIE`
- [x] 4.5 Ajustar `CabinetIndexEffectiveFieldsService` o componente equivalente para producir un merge deterministico por identidad de campo.
- [x] 4.6 Garantizar que el servicio de merge no llama provider `BuildAsync`, no persiste y no abre transacciones.
- [x] 4.7 Garantizar que `StorageContext.StorageEffectiveCamposIndexacion` es la salida final consumible por validacion/persistencia.

## 5. Runtime Validation

- [x] 5.1 Validar seed null o fuente seed vacia segun contrato existente.
- [x] 5.2 Validar resolution null cuando el flujo espera resolucion de provider.
- [x] 5.3 Validar `Fields` null.
- [x] 5.4 Validar field sin nombre logico y sin columna fisica.
- [x] 5.5 Validar ownership desconocido.
- [x] 5.6 Validar duplicados en provider fields.
- [x] 5.7 Validar duplicados en seed fields.
- [x] 5.8 Validar conflicto critico sin politica.
- [x] 5.9 Validar resultado efectivo vacio.
- [x] 5.10 Validar campos obligatorios faltantes o vacios.
- [x] 5.11 Validar compatibilidad contra metadata de gabinete cuando metadata este disponible.
- [x] 5.12 Usar catalogo/patron existente de errores; no introducir errores crudos dispersos.

## 6. Observability

- [x] 6.1 Registrar `Information` para merge started, policy loaded y merge completed.
- [x] 6.2 Registrar `Warning` para frontend-owned protected, provider ignored, seed fallback used y optional field missing.
- [x] 6.3 Registrar `Error` para duplicate fields, missing required fields, invalid ownership policy y validation fail.
- [x] 6.4 Incluir campos estructurados: requestId, usuarioId, providerName, cabinetName, sourceModule, seedFields, providerFields, effectiveFields, warningsCount, durationMs, errorCode y metaStatus cuando existan.
- [x] 6.5 Verificar que logs no exponen tokens, passwords, connection strings, contenido documental, SQL ni valores SQL sensibles.

## 7. Tests

- [x] 7.1 Agregar/ajustar tests en `tests/TramiteDiasVencimiento.Tests/StorageEngine/CabinetIndexProviders/`.
- [x] 7.2 Test: RADICACION conserva `IdTipoDocumento` frontend.
- [x] 7.3 Test: RADICACION conserva `NombreTipoDocumento` frontend.
- [x] 7.4 Test: RADICACION conserva `ID_TIPODOCUMENTO` y `TIPODOCUMENTO` frontend.
- [x] 7.5 Test: provider completa area/serie/subserie cuando trae valor.
- [x] 7.6 Test: seed fallback completa faltantes permitidos.
- [x] 7.7 Test: campo obligatorio vacio falla controlado.
- [x] 7.8 Test: duplicado fisico/logico falla controlado.
- [x] 7.9 Test: provider-wins se conserva para provider no RADICACION.
- [x] 7.10 Test: warning no bloquea cuando policy indica keep frontend.
- [x] 7.11 Test: validation service valida `StorageEffectiveCamposIndexacion`.
- [x] 7.12 Test DI si se agregan servicios nuevos o cambia composicion.

## 8. Documentation

- [x] 8.1 Crear `Docs/GestorDocumental/AlmacenamientoDocumental/Core/SCRUM-281-merge-validacion-campos-gobernados/01-Resumen.md`.
- [x] 8.2 Crear `02-Cambios-Tecnicos.md` con archivos/rutas por repo y decisiones.
- [x] 8.3 Crear `03-Funciones.md` con funciones nuevas/modificadas, parametros, retorno, errores y pruebas.
- [x] 8.4 Crear `04-Contratos.md` confirmando que no hay cambios HTTP/JSON publicos o documentando excepcion si aparece.
- [x] 8.5 Crear `05-Pruebas.md` con comandos, escenarios, resultados y E2E no ejecutado con justificacion si aplica.
- [x] 8.6 Crear `06-Observabilidad.md` con eventos, niveles, campos y datos prohibidos.
- [x] 8.7 Crear o actualizar `Docs/Architecture/Almacenamiento/CabinetIndexProviders/Tickets/SCRUMCORE-281/` con matriz de ownership y diagrama de merge.
- [x] 8.8 Actualizar README/arquitectura de Cabinet Index Providers si el comportamiento base cambia.

## 9. Validation Commands

- [x] 9.1 Ejecutar `openspec.cmd validate scrum-281-implementacion-validacion-campos-provide --strict`.
- [x] 9.2 Ejecutar `dotnet build DocuArchiCore.sln`.
- [x] 9.3 Ejecutar `dotnet test tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~CabinetIndexProviders"`.
- [x] 9.4 Ejecutar tests adicionales de DI/mapping/contract/controller solo si el diff toca DI, DTO/Model mapping, JSON o API.
- [x] 9.5 No ejecutar E2E si el cambio queda limitado al merge interno; si se toca API, frontend, StorageEngineV2 end-to-end o persistencia, ejecutar E2E en `Tools/e2e-agent/` o documentar bloqueo tecnico.

## 10. Architecture Review Before Publish

- [x] 10.1 Ejecutar revision contra backend-architecture-review sobre el diff final.
- [x] 10.2 Registrar `architecture-review.json` asociado al commit HEAD.
- [x] 10.3 Corregir hallazgos bloqueantes antes de `opsxj:orchestrate:publish`.
- [x] 10.4 Confirmar endpoints intactos.
- [x] 10.5 Confirmar JSON publico intacto.
- [x] 10.6 Confirmar SQL/persistencia intacta.
- [x] 10.7 Confirmar DI modular si aplica.

## 11. Publish

- [x] 11.1 Confirmar PR composition strategy final en `design.md` si la implementacion real cambia los repos impactados.
- [ ] 11.2 Ejecutar `opsxj:orchestrate:publish` solo con OpenSpec valido, tests verdes y architecture review vigente.
- [ ] 11.3 Entregar archivos modificados por repo, pruebas ejecutadas, documentacion creada/actualizada, riesgos residuales y justificacion E2E.
