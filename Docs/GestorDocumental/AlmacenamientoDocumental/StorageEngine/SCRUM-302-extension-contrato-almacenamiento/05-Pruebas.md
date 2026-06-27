# Pruebas

## Pruebas Ejecutadas

Comando:

```powershell
dotnet test D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter AlmacenarDocumentoUseCaseTests
```

Resultado:

- Correctas: 15
- Fallidas: 0
- Omitidas: 0

## Validacion Amplia

Comando:

```powershell
dotnet test D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-build
```

Resultado:

- Correctas: 1108
- Fallidas: 4
- Omitidas: 12

Fallos no relacionados observados:

- `RespuestaRadicadoAnexoWriteRepositoryTests.RepositorySource_ShouldNotUseDirectSqlExecutionOrInterpolation`
- `ServiceSincronizaEditorDocumentImagesTests.SincronizaAsync_CuandoRepoOk_RetornaOk`
- `InitialContentEditorControllerTests.GetInitialContent_CuandoClaimInvalido_RetornaBadRequest`
- `InitialContentEditorControllerTests.GetInitialContent_CuandoServiceOk_RetornaOk`

## Cobertura Agregada

- `ExecuteAsync_ShouldMapSuccessResponse_FromOrchestrator`
- `ExecuteAsync_ShouldMapVersionedBlocks_WhenResultContainsExtensionEvidence`
- Ajustes de contrato en `AlmacenamientoDocumentalControllerTests`.
- Ajustes de shape en `StorageEngineContractsTests`.
