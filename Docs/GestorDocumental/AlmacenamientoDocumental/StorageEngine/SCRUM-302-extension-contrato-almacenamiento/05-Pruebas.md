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

## E2E Real

Se ejecuto el flujo real de almacenamiento documental contra la API local en `http://localhost:5022`, usando autenticacion real del agente E2E, upload temporal, carga binaria, cierre de archivo, almacenamiento final CORRESPO/RADICACION y limpieza temporal.

Comando de preparacion:

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:dry -- --config .tmp/config.scrum302.local.json --target almacenamiento
```

Resultado:

- Reporte: `Tools/e2e-agent/reports/api-e2e-auto-20260627T175319Z-almacenamiento/api-e2e-auto-20260627T175319Z.summary.json`
- Estado: `passed`
- Pasos planificados: 6
- Inputs faltantes: 0

Comando real mutante:

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:auto -- --config .tmp/config.scrum302.destructive.local.json --target almacenamiento --input-file Tools/e2e-agent/fixtures/scrum-282-storage-radicacion-provider-correspo.inputs.json --fixture smallPdf --allow-mutations --allow-destructive
```

Resultado:

- Reporte JSON: `Tools/e2e-agent/reports/api-e2e-auto-20260627T175634Z-almacenamiento/api-e2e-auto-20260627T175634Z.summary.json`
- Reporte HTML: `Tools/e2e-agent/reports/api-e2e-auto-20260627T175634Z-almacenamiento/api-e2e-auto-20260627T175634Z.report.html`
- Estado: `passed`
- Pasos ejecutados: 6
- Fallos: 0
- Warnings: 0
- `POST /api/gestor-documental/almacenamiento`: HTTP 200, `classification=passed`

Fixture de negocio usado:

- `Tools/e2e-agent/fixtures/scrum-282-storage-radicacion-provider-correspo.inputs.json`
- `NombreGabinete`: `CORRESPO`
- `CabinetIndexSeed.ProviderKey`: `RADICACION`
- `CabinetIndexSeed.Payload.ModoResolucion`: `RespuestaRadicado`
- `AnexoRespuesta.IdRespuestaRadicado`: `672`
- `Trd.IdTipoDocumento`: `43`
- `Trd.NombreTipoDocumento`: `Comprobante De Egreso`

Observacion: antes del fixture CORRESPO se ejecuto un intento con input generico generado por dry-run; fallo en `POST /api/gestor-documental/almacenamiento` con HTTP 500 porque `NombreGabinete=small.pdf` no tiene opciones `system1`. Ese intento queda descartado como dato de prueba invalido, no como regresion del cambio SCRUM-302.
