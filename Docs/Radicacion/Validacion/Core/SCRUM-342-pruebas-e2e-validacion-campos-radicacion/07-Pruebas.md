# Pruebas

## Comandos

Build backend:

```powershell
dotnet build D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\DocuArchi.Api.csproj --no-restore
```

Tests unitarios/focales:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~AsignacionCamposValidacionDinamicaServiceTests|FullyQualifiedName~RadicacionServiceCollectionExtensionsTests|FullyQualifiedName~PlantillaRadicacionControllerToken"
```

E2E real:

```powershell
$env:RUN_SCRUM342_LIVE_E2E='1'; npm.cmd --prefix Tools/e2e-agent test -- test/scrum342ValidacionDinamicaRadicacionContract.live.e2e.test.js
```

## Escenarios Cubiertos

| Escenario | Dato | Resultado esperado |
|---|---|---|
| Descubrimiento DB | `ra_script_actividades`, `rel_campos_val_radic`, tabla validacion | Script activo y destino real |
| Login | `E2E_USER`/`E2E_PASSWORD` | Token JWT |
| Metadata plantilla | `listaPlantilla` | Solo destino configurado marcado |
| Asignacion | `IdScript`, `IdRegistroValidacion` | `success=true`, `data.campos` |
| Solo lectura | Campo destino | `soloLectura=true` |
| Origen | Campo destino | `VALIDACION_DINAMICA` |
| Negativo script | `IdScript=-1` | HTTP 400 funcional |
| Negativo token | Sin Authorization | HTTP 401 o error controlado |

## Evidencia

La prueba escribe:

```text
Tools/e2e-agent/reports/scrum-342-validacion-dinamica-contract-live/summary.json
```

El archivo contiene:

- URL backend usada.
- Usuario configurado sin password.
- Escenario descubierto.
- Request de asignacion.
- Response de asignacion sanitizado.
- `requestId` y `metaStatus` cuando el backend los retorna.
- Resultado de negativos.

## Resultado Ejecutado 2026-07-20

Build backend:

- Resultado: correcto.
- Warnings: `NU1903` existente por `Microsoft.OpenApi 2.3.0`.

Tests unitarios/focales:

- Resultado: correcto.
- Total: 8.
- Passed: 8.
- Failed: 0.

E2E real SCRUM-342:

- Resultado: correcto.
- Total: 1.
- Passed: 1.
- Duracion reportada por `node:test`: `34877.1451ms`.
- API usada: `http://localhost:5000`.
- Usuario: `E2E_USER configured`, sin password en evidencia.
- `idScript`: `799`.
- `idPlantillaRadicacion`: `67`.
- `campoRadicacion`: `CODIGOCLIENTE`.
- `plantillaValidacion`: `ra_con_codigo_clientes`.
- `primaryKey`: `ID_dest_ext`.
- `idRegistroValidacion`: `172`.
- `campoFuente`: `Codigo_cliente`.
- `campoDestino`: `CODIGOCLIENTE`.
- `listaPlantilla`: HTTP 200, `success=true`, `totalCampos=13`, `dynamicDestinationNames=["CODIGOCLIENTE"]`.
- Asignacion: HTTP 200, `success=true`, `message=OK`, `requestId=0HNN6JBKR38MJ:00000003`, `metaStatus=OK`, `cantidadCampos=1`.
- Campo asignado: `nombreCampo=CODIGOCLIENTE`, `tipoCampo=VARCHAR`, `valorLength=9`, `expectedValueLength=9`, `soloLectura=true`, `origen=VALIDACION_DINAMICA`.
- Negativo `IdScript=-1`: HTTP 400, `success=false`, `metaStatus=VALIDACION_DINAMICA_REQUEST_INVALID`, `requestId=0HNN6JBKR38MJ:00000004`.
- Negativo sin token: HTTP 401.
- Sanitizacion: `Valor` en response guardado como `***redacted***`.

## Pruebas No Ejecutadas

La prueba UI Playwright no se agrega en este SCRUM porque el alcance implementado en el repo coordinador valida contrato real API/DB/JWT desde `Tools/e2e-agent`. El documento frontend queda como contrato de consumo y checklist para una prueba UI posterior en `DocuArchiCore.react`.
