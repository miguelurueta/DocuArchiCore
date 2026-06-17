# Modelo de requerimientos

## Requerimientos funcionales

| ID | Requerimiento | Cobertura |
|---|---|---|
| R1 | Ejecutar Cabinet Index despues de `BuildStorageContext(...)` y antes de `_orchestrator.ExecuteAsync(context)`. | `AlmacenarDocumentoUseCaseTests.ExecuteAsync_ShouldResolveCabinetIndexBeforeOrchestrator_WhenSeedIsPresent` |
| R2 | No ejecutar provider cuando no hay `CabinetIndexSeed`. | `CabinetIndexContractAndFlowTests.ResolutionPoint_WithoutSeed_ShouldBuildEffectiveFieldsWithoutProvider` |
| R3 | Mantener compatibilidad de requests legacy sin seed ni campos de indexacion. | `AlmacenarDocumentoUseCaseTests.ExecuteAsync_ShouldKeepLegacyFlow_WhenSeedAndIndexFieldsAreMissing` |
| R4 | Con seed RADICACION, resolver policy, provider context, provider y campos efectivos antes del storage. | `CabinetIndexContractAndFlowTests.ResolutionPoint_WithSeed_ShouldExecuteProviderOnceAndFillResolution` |
| R5 | Fallar antes del orquestador ante errores de Cabinet Index. | `AlmacenarDocumentoUseCaseTests.ExecuteAsync_ShouldStopBeforeOrchestrator_WhenCabinetIndexResolutionFails` |
| R6 | Confirmar inyeccion por DI del resolution point. | `AlmacenarDocumentoUseCaseTests.ServiceProvider_ShouldInjectCabinetIndexResolutionPoint_WhenRegistered` |

## Requerimientos no funcionales

- La resolucion ocurre fuera del `begin transaction`.
- Los errores se mapean por el patron existente `StorageValidationException` -> `AppResponses<T>`.
- La observabilidad usa `StorageStageTimer` con la etapa `usecase.cabinetIndexResolution`.
- No hay drift de API publica.
