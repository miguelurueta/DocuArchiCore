## Ejecutadas

Resultado: correcto en build, pruebas unitarias/focales y E2E real documentada abajo.

- dotnet build D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\DocuArchi.Api.csproj --no-restore: correcto, 17 warnings existentes/externos.
- dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter FullyQualifiedName~AsignacionCamposValidacionDinamicaServiceTests: correcto, 3/3.
- dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter FullyQualifiedName~RadicacionServiceCollectionExtensionsTests: correcto, 1/1.
- dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~AsignacionCamposValidacionDinamicaServiceTests|FullyQualifiedName~RadicacionServiceCollectionExtensionsTests|FullyQualifiedName~PlantillaRadicacionControllerToken": correcto, 8/8.
- RUN_SCRUM341_LIVE_E2E=1 npm.cmd --prefix Tools/e2e-agent test -- test/scrum341ValidacionDinamicaRadicacion.live.e2e.test.js: correcto, 2/2.

## E2E Real SCRUM-341

La E2E viva levanta `DocuArchi.Api` en `http://localhost:5000`, autentica con JWT real desde `Tools/e2e-agent/.env`, descubre datos en MySQL y ejecuta:

- GET `/api/PlantillaRadicado/listaPlantilla`.
- POST `/api/PlantillaRadicado/validacion-dinamica/asignar-campos`.

Evidencia generada en `Tools/e2e-agent/reports/scrum-341-validacion-dinamica-live/summary.json`:

- Login HTTP 200.
- Script activo descubierto: `799`.
- Plantilla radicacion: `67`.
- Campo radicacion: `CODIGOCLIENTE`.
- Plantilla validacion fuente: `ra_con_codigo_clientes`.
- Registro fuente real: `ID_dest_ext=172`.
- Campo fuente: `Codigo_cliente`.
- Campo destino: `CODIGOCLIENTE`.
- `listaPlantilla`: HTTP 200, `success=true`, 13 campos, `dynamicDestinationNames=["CODIGOCLIENTE"]`, destino con `validacionDinamicaDestino=true`, `idScriptOrigen=799`, `disableCampo=1`.
- Asignacion dinamica: HTTP 200, `success=true`, mensaje `OK`, `cantidadCampos=1`, destino `CODIGOCLIENTE`, `tipoCampo=VARCHAR`, `soloLectura=true`, `origen=VALIDACION_DINAMICA`.
