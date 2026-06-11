# PROMPT ARQUITECTONICO - TICKET BE

# SCRUMCORE-[ID] - INTEGRACION DEL SERVICIO RADICACION CON CABINET INDEX PROVIDERS

# ENTERPRISE FINAL - Service-Scoped Cabinet Index Resolution + Runtime Validation + No Storage Orchestration

## ROL ESPERADO

Actua como Arquitecto de Software Senior Backend .NET especialista en:

- StorageEngineV2
- Radicacion Storage Service
- StorageContext
- Cabinet Index Providers
- Dynamic Cabinets
- Runtime Validation
- Dependency Injection
- Observabilidad Enterprise
- Testing Enterprise
- Documentacion Tecnica

## CONTEXTO

Ya deben existir o quedar disponibles:

```text
StorageCabinetIndexPolicyResolver
StorageCabinetIndexProviderResolver
RadicacionCabinetIndexProvider
CabinetIndexMergeService
ICabinetIndexValidationService
StorageCabinetIndexResolution
StorageContext.EffectiveCamposIndexacion
```

Flujo actual de almacenamiento, solo como contexto:

```text
DocumentStorageOrchestrator
  -> StorageValidationPipeline
  -> StorageDocumentMetadataAnalyzer
  -> StorageIdentityReservationCoordinator
  -> StorageTransactionCoordinator
  -> StoragePhysicalPhaseExecutor
```

Este ticket NO rediseña ni orquesta el almacenamiento completo.

Este ticket solo integra la resolucion de indices de gabinete que necesita el servicio RADICACION, dejando que el flujo de almacenamiento existente continue consumiendo el `StorageContext` ya enriquecido.

## OBJETIVO

Integrar la resolucion de indices RADICACION en el servicio/punto de entrada especifico de RADICACION que construye el `StorageContext` para almacenar el documento.

El objetivo es enriquecer el contexto con:

```text
StorageContext.CabinetIndexResolution
StorageContext.EffectiveCamposIndexacion
```

antes de invocar el flujo de almacenamiento existente.

Flujo objetivo acotado al servicio RADICACION:

```text
RadicacionService / ApplicationService
  -> build StorageContext
  -> PolicyResolver
  -> ProviderResolver
  -> Provider.BuildAsync()
  -> Merge/EffectiveCamposIndexacion
  -> ICabinetIndexValidationService
  -> call existing storage flow with enriched StorageContext
```

El almacenamiento posterior no se modifica en este ticket.

## RESTRICCIONES CRITICAS

PROHIBIDO:

- modificar controllers;
- modificar endpoints;
- modificar upload temporal;
- abrir transaccion durante resolucion;
- ejecutar mas de un provider;
- ejecutar `BuildAsync` dos veces;
- reintentos automaticos;
- persistir durante resolucion;
- orquestar almacenamiento fisico;
- modificar `StorageTransactionCoordinator`;
- modificar `StoragePhysicalPhaseExecutor`;
- modificar `StorageIdentityReservationCoordinator`;
- modificar `StorageDocumentMetadataAnalyzer`;
- llamar APIs externas;
- crear repositories nuevos;
- recalcular indices en `StorageTransactionCoordinator`.

OBLIGATORIO:

- provider unico;
- resolucion antes de invocar almacenamiento;
- fail-fast;
- warnings no bloqueantes;
- transporte en `StorageContext`;
- validacion antes de enviar al flujo de almacenamiento;
- no regression del flujo request-only.

## ESTRUCTURA AFECTADA

Services:

```text
MiApp.Services/Service/GestorDocumental/Radicacion/
MiApp.Services/Service/GestorDocumental/AlmacenamientoDocumental/CabinetIndexProviders/
```

Modificar `DocumentStorageOrchestrator.cs` solo si el codigo actual no ofrece otro punto de extension para recibir `StorageContext.CabinetIndexResolution` y `StorageContext.EffectiveCamposIndexacion`.

Si se modifica, debe ser una adaptacion minima para consumir datos ya resueltos, no para orquestar RADICACION.

Models:

```text
StorageContext.cs
```

DI:

```text
DocuArchi.Api/Program.cs
```

Tests:

```text
tests/TramiteDiasVencimiento.Tests/StorageEngine/
```

Docs:

```text
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Tickets/SCRUMCORE-[ID]/
```

## SOURCE OF TRUTH DEL SERVICIO

Antes de invocar almacenamiento desde RADICACION:

```text
StorageContext.CabinetIndexResolution
StorageContext.EffectiveCamposIndexacion
```

Regla:

```text
El servicio RADICACION resuelve y valida indices.
El flujo de almacenamiento existente consume indices ya resueltos.
Ningun coordinador posterior reconstruye indices.
```

## RUNTIME VALIDATION OBLIGATORIA

Validar:

- `StorageContext` null;
- `Command` null;
- policy null;
- policy ambigua;
- provider null;
- provider duplicado;
- options invalidas;
- `BuildAsync` devuelve null;
- resolution null;
- resolution fields null;
- resolution fields vacio;
- provider name/version vacios;
- merge devuelve null;
- effective fields vacio;
- validation result null;
- validation result inconsistente;
- warnings inconsistentes.

Errores:

```text
reutilizar Error Catalog:
CABIDX_POLICY_NOT_FOUND
CABIDX_POLICY_AMBIGUOUS
CABIDX_PROVIDER_NOT_FOUND
CABIDX_PROVIDER_DUPLICATED
CABIDX_PARAMETERS_INVALID
```

## OBSERVABILIDAD OBLIGATORIA

Logs Information:

- policy resolved;
- provider resolved;
- build executed;
- merge completed;
- validation passed.

Logs Warning:

- provider warnings;
- seed fallback used;
- optional fields missing.

Logs Error:

- policy fail;
- provider fail;
- build fail;
- merge fail;
- validation fail.

Campos minimos:

```text
requestId
providerName
providerVersion
cabinetName
sourceModule
fieldsResolved
warningsCount
durationMs
```

## PRUEBAS OBLIGATORIAS

Servicio RADICACION:

1. Construye `StorageContext`.
2. Ejecuta resolucion antes de invocar el flujo de almacenamiento.
3. Ejecuta `BuildAsync` una sola vez.
4. Ejecuta validation despues de merge.

Fail-fast:

5. Policy not found detiene flujo.
6. Policy ambiguous detiene flujo.
7. Provider not found detiene flujo.
8. Parameters invalid detiene flujo.
9. Validation invalid detiene flujo.

Success:

10. El flujo de almacenamiento recibe `StorageContext` enriquecido.
11. Los coordinadores posteriores consumen indices efectivos sin recalcular.
12. StorageContext transporta resolution.

Regression:

13. Controller no cambia.
14. Endpoint no cambia.
15. Upload temporal no cambia.
16. Fuente frontend/request sin provider sigue funcionando.
17. StorageTransactionCoordinator no cambia salvo adaptacion minima de consumo si ya era necesaria.
18. StoragePhysicalPhaseExecutor no cambia.

## DOCUMENTACION TECNICA OBLIGATORIA

Crear:

```text
01-Arquitectura.md
02-Diagrama-Secuencia.md
03-Diagrama-Servicio-Radicacion.md
04-Diagrama-Clases.md
05-ADR-Integracion-Servicio.md
06-Pruebas.md
07-Metadata.md
08-Changelog.md
```

Actualizar:

```text
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Architecture/02-Arquitectura.md
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Architecture/04-Diagrama-Clases.md
Docs/Architecture/Almacenamiento/CabinetIndexProviders/Architecture/05-Diagramas-Secuencia.md
```

## CRITERIOS DE ACEPTACION

- Resolucion integrada antes de invocar almacenamiento desde RADICACION.
- Provider unico.
- `BuildAsync` una vez.
- Resolution transportada.
- Effective fields validados.
- TransactionCoordinator no se modifica para resolver ni recalcular indices.
- Controller/endpoints/upload intactos.
- Tests verdes.
- Documentacion creada.

## INSTRUCCION FINAL

Integrar la resolucion de Cabinet Index Providers solamente en el servicio RADICACION que prepara el `StorageContext`, antes de invocar el flujo de almacenamiento existente, almacenando la resolucion y los campos efectivos en `StorageContext` y garantizando que el almacenamiento posterior solo consuma datos ya resueltos y validados sin orquestar ni modificar la persistencia.
