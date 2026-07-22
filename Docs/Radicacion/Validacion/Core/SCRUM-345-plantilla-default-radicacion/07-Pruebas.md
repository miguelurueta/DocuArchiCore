# Pruebas

## Unitarias y contrato focal

### Cierre SCRUM-346

Comando ejecutado 2026-07-22:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "PlantillaRadicacionDefault"
```

Resultado:

| Total | Passed | Failed | Skipped |
|---:|---:|---:|---:|
| 8 | 8 | 0 | 0 |

Cobertura agregada o reactivada:

| Caso | Resultado |
|---|---|
| Controller con claim valido delega a `IPlantillaRadicacionDefaultService` y retorna `Ok`. | Cubierto |
| Controller sin `defaulalias` retorna `BadRequest` y no llama service. | Cubierto |
| Controller con service `success=false` retorna `BadRequest`. | Cubierto |
| Service con plantilla existente mapea solo campos publicos. | Cubierto |
| Service sin plantilla retorna `PLANTILLA_RADICACION_DEFAULT_NOT_FOUND`. | Cubierto |
| Service con alias vacio no consulta repository. | Cubierto |
| Service sanitiza error inesperado del repository. | Cubierto |
| DI registra `IPlantillaRadicacionDefaultService`. | Cubierto |

Tambien se actualizaron helpers de tests contractuales existentes de `PlantillaRadicacionController` para la firma vigente del constructor.

## dotnet build

Comando requerido:

```powershell
dotnet build D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\DocuArchi.Api.csproj --no-restore
```

Resultado ejecutado 2026-07-20:

| Resultado | Warnings | Errores | Tiempo |
|---|---:|---:|---:|
| Compilacion correcta | 1 | 0 | 00:00:01.82 |

Warning registrado: `NU1903` por `Microsoft.OpenApi 2.3.0`, existente en `DocuArchi.Api`.

Resultado ejecutado para SCRUM-346 el 2026-07-22:

| Resultado | Warnings | Errores | Tiempo |
|---|---:|---:|---:|
| Compilacion correcta | 1 | 0 | 00:00:02.32 |

Warning registrado: `NU1903` por `Microsoft.OpenApi 2.3.0`, existente en `DocuArchi.Api`.

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~PlantillaRadicacionDefault|FullyQualifiedName~PlantillaRadicacionController|FullyQualifiedName~RadicacionServiceCollectionExtensions"
```

Resultado ejecutado 2026-07-20:

| Total | Passed | Failed | Skipped |
|---:|---:|---:|---:|
| 12 | 12 | 0 | 0 |

Warnings relevantes:

| Warning | Estado |
|---|---|
| `NU1900` vulnerabilidad feed NuGet no consultable | Existente por red restringida. |
| `NU1903 Microsoft.OpenApi 2.3.0` | Existente en `DocuArchi.Api`. |
| Warnings nullable heredados | No introducen fallo de compilacion. |

## E2E real

```powershell
$env:RUN_SCRUM345_LIVE_E2E='1'
$env:E2E_BASE_URL='http://localhost:5022'
npm.cmd --prefix Tools/e2e-agent test -- test/scrum345PlantillaDefaultRadicacion.live.e2e.test.js
```

Resultado ejecutado 2026-07-20:

| Total | Passed | Failed | Skipped | Duracion |
|---:|---:|---:|---:|---:|
| 1 | 1 | 0 | 0 | 33148.9432ms |

Resultado ejecutado para SCRUM-346 el 2026-07-22:

| Total | Passed | Failed | Skipped | Duracion |
|---:|---:|---:|---:|---:|
| 1 | 1 | 0 | 0 | 35114.7801ms |

Ejecucion previa en la misma sesion fallo con `Login failed with HTTP 0` porque `api:run -ValidateOnly` no deja la API viva. Se corrigio iniciando `api:run` con `-KeepRunning`; Swagger respondio HTTP 200 y el E2E paso.

## Swagger / API run

Comando ejecutado 2026-07-22:

```powershell
npm.cmd --prefix Tools/jira-open run opsxj:api:run -- -ValidateOnly -NoBrowser -Output json -SkipDoctor -Urls http://localhost:5022
```

Resultado:

| Status | Swagger | URL |
|---|---|---|
| PASS | Swagger OK | `http://localhost:5022/swagger/v1/swagger.json` |

## Evidencia live

Archivo:

```text
Tools/e2e-agent/reports/scrum-345-plantilla-default-radicacion-live/summary.json
```

Datos validados:

| Campo | Valor |
|---|---|
| API | `http://localhost:5022` |
| Login | HTTP 200 |
| `plantilla-default` | HTTP 200, `success=true`, `message=YES` |
| `idPlantillaRadicacion` | `67` |
| `nombrePlantilla` | `RAD_GESTION` |
| `tipoPlantilla` | `RADICACION ENTRANTE` |
| `idScript` | `794` |
| Fuente | `destinatario_externo.IDENTIFICACION` |
| Destino | `IDENTIFICACION_REMITENTE` |
| Asignacion | HTTP 200, `success=true`, `message=OK` |
| Campo asignado | `soloLectura=true`, `origen=VALIDACION_DINAMICA` |
