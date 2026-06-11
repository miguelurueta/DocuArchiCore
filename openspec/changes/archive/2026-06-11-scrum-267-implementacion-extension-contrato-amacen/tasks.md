## 1. Discovery

- [x] 1.1 Ubicar el DTO real de almacenamiento buscando `NombreGabinete`, `RutaTemporalId`, `CamposIndexacion`, `AnexoRespuesta` y `NumeroPaginasDeclaradas`.
- [x] 1.2 Ubicar donde se construye `StorageContext` y donde entra `DocumentStorageOrchestrator` o servicio equivalente.
- [x] 1.3 Confirmar contratos/modelos existentes de Cabinet Index Providers para reutilizar catalogo, policy resolver, provider resolver, validation service y error catalog.
- [x] 1.4 Confirmar ruta real de pruebas unitarias/integracion y disponibilidad de `Tools/e2e-agent`.

## 2. Contract And Models

- [x] 2.1 Agregar `CabinetIndexSeed` como propiedad opcional al request de almacenamiento sin eliminar ni renombrar propiedades existentes.
- [x] 2.2 Crear o reutilizar `CabinetIndexSeedEnvelope` con `SourceModule`, `ProviderKey`, `Version` y `Payload`.
- [x] 2.3 Crear o reutilizar `CabinetIndexProviderExecutionContext`, `CabinetIndexCommonContext` y descriptor de payload especializado.
- [x] 2.4 Extender `StorageContext` con `CabinetIndexSeed`, `CabinetIndexProviderContext`, `CabinetIndexResolution` y `EffectiveCamposIndexacion`.
- [x] 2.5 Verificar que Swagger/OpenAPI expone `CabinetIndexSeed` como opcional si aplica.

## 3. Validation And Context Builder

- [x] 3.1 Implementar o reutilizar `ICabinetIndexSeedEnvelopeValidationService`.
- [x] 3.2 Validar `ProviderKey`, `Version` semver, payload permitido, tamano maximo, ausencia de columnas fisicas y ausencia de duplicados prohibidos con CommonContext.
- [x] 3.3 Implementar o reutilizar `ICabinetIndexProviderExecutionContextBuilder`.
- [x] 3.4 Construir `CommonContext` desde el contrato actual y `SpecializedPayload` desde `CabinetIndexSeed.Payload`.
- [x] 3.5 Garantizar que `ProviderKey` sea hint para `PolicyResolver`, no seleccion directa del provider.

## 4. Effective Fields And Ownership

- [x] 4.1 Implementar o reutilizar `ICabinetIndexFieldOwnershipPolicy`.
- [x] 4.2 Soportar estrategias `FrontendOwned`, `ProviderOwned`, `ProviderOwnedWhenSourceExists`, `FailOnConflict`, `WarnAndKeepRequest` y `WarnAndKeepProvider`.
- [x] 4.3 Implementar o reutilizar `ICabinetIndexEffectiveFieldsService`.
- [x] 4.4 Generar `EffectiveCamposIndexacion` desde `CamposIndexacion` + provider fields + ownership policy.
- [x] 4.5 Normalizar nombres logicos, evitar duplicados y validar columnas fisicas contra metadata permitida.

## 5. Storage Flow Integration

- [x] 5.1 Integrar el punto de resolucion antes de metadata, identidad y transaccion.
- [x] 5.2 Flujo sin `CabinetIndexSeed`: no ejecutar policy resolver, provider resolver ni `BuildAsync`; generar campos efectivos desde `CamposIndexacion`.
- [x] 5.3 Flujo con `CabinetIndexSeed`: validar envelope, construir execution context, resolver policy/provider unico y ejecutar `BuildAsync` una sola vez.
- [x] 5.4 Ejecutar validation service sobre la resolution y campos efectivos antes de continuar el flujo.
- [x] 5.5 Garantizar que `StorageTransactionCoordinator` solo consuma `StorageContext.EffectiveCamposIndexacion` y `StorageContext.CabinetIndexResolution`.
- [x] 5.6 Registrar servicios nuevos en DI siguiendo las reglas de `OPSXJ_BACKEND_RULES.md`.

## 6. Error Handling And Observability

- [x] 6.1 Reutilizar codigos existentes del catalogo antes de crear codigos nuevos.
- [x] 6.2 Agregar errores faltantes solo si no existe equivalente: `CABIDX_SEED_INVALID`, `CABIDX_SEED_PROVIDER_REQUIRED`, `CABIDX_SEED_VERSION_UNSUPPORTED`, `CABIDX_SEED_PAYLOAD_INVALID`, `CABIDX_EFFECTIVE_FIELDS_INVALID`.
- [x] 6.3 Agregar logs Information, Warning y Error con `requestId`, `nombreGabinete`, `sourceModule`, `providerKey`, `payloadVersion`, conteos, warnings, conflictos y duracion.
- [x] 6.4 Asegurar fail-fast controlado sin abrir transaccion cuando envelope, provider, payload, resolution o campos efectivos sean invalidos.

## 7. Tests

- [x] 7.1 Backward compatibility: request viejo, `CabinetIndexSeed` ausente, `CabinetIndexSeed = null` y JSON nuevo.
- [x] 7.2 Envelope: provider vacio, version invalida, payload invalido, payload con columna fisica y payload demasiado grande.
- [x] 7.3 Execution context: CommonContext completo, payload especializado, ProviderKey como hint y no duplicacion de datos comunes.
- [x] 7.4 Ownership: frontend owned, provider owned, provider owned when source exists, fail on conflict y warnings no bloqueantes.
- [x] 7.5 Flow sin seed: no resolver provider y mantener comportamiento actual.
- [x] 7.6 Flow con seed: resolver provider unico, ejecutar `BuildAsync` una vez, validar y llenar `CabinetIndexResolution` + `EffectiveCamposIndexacion`.
- [x] 7.7 Regression: controllers, endpoints, upload temporal, reemplazo PDF y publicacion IIS sin cambios funcionales.

## 8. E2E

- [x] 8.1 Crear fixtures para `storage-without-cabinet-index-seed`.
- [x] 8.2 Crear fixtures para `storage-with-cabinet-index-seed-radicacion-shape` usando provider fake/test si RADICACION real no esta disponible.
- [x] 8.3 Crear fixtures para provider inexistente y payload invalido.
- [x] 8.4 Ejecutar `Tools/e2e-agent` con escenario SCRUM-250 reutilizado para validar almacenamiento sin `CabinetIndexSeed`.

## 9. Documentation

- [x] 9.1 Crear documentacion del ticket en `Docs/Architecture/Almacenamiento/CabinetIndexProviders/Tickets/SCRUMCORE-[ID]-Stable-Storage-Contract/`.
- [x] 9.2 Documentar requerimientos, arquitectura, contrato API, secuencia, clases, ADR ProviderContext, ADR FieldOwnership, pruebas, E2E, observabilidad y changelog.
- [x] 9.3 Actualizar documentacion existente en `Docs/Architecture/Almacenamiento/CabinetIndexProviders/Architecture/`.
- [x] 9.4 Actualizar prompts afectados para declarar que PROMPT-26 es precondicion de providers especificos.

## 10. Validation

- [x] 10.1 Ejecutar `openspec.cmd validate scrum-267-implementacion-extension-contrato-amacen`.
- [x] 10.2 Ejecutar build/test .NET aplicables o documentar bloqueo concreto.
- [x] 10.3 Confirmar que no hay cambios fuera del alcance antes de entregar.
