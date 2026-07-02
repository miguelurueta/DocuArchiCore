# Pruebas

## Ejecutadas

```powershell
dotnet build D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\DocuArchi.Api.csproj --no-restore
```

Resultado: correcto, 0 errores.

```powershell
npm.cmd --prefix Tools/iis-deploy run opsxdeploy:test
```

Resultado: correcto.

```powershell
npm.cmd --prefix Tools/e2e-agent test -- test/scrum313OfficeWorker.live.e2e.test.js
```

Resultado: correcto en validacion de fixture/sintaxis; 1 prueba correcta y 3 live omitidas por no activar `RUN_SCRUM313_LIVE_E2E=1`.

```powershell
$env:RUN_SCRUM313_LIVE_E2E='1'
$env:E2E_BASE_URL='http://localhost:5000'
$env:SCRUM313_CSV_PATH='C:\Users\maum_\Downloads\permission-catalog-20260206165952.csv'
$env:SCRUM313_MYSQL_HOST='localhost'
$env:SCRUM313_MYSQL_USER='<user>'
$env:SCRUM313_MYSQL_PASSWORD='<password>'
$env:SCRUM313_MYSQL_DATABASE='docuarchi'
npm.cmd --prefix Tools/e2e-agent test -- test/scrum313OfficeWorker.live.e2e.test.js
```

Resultado: correcto en modo live; 3 pruebas correctas y 1 omitida (`DOC legacy` opcional). Evidencia generada en `Tools/e2e-agent/reports/scrum-313-office-worker-live/`.

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~DocumentProcessing|FullyQualifiedName~Office|FullyQualifiedName~Ocr"
```

Resultado: 74 pruebas correctas.

## Escenarios cubiertos

| Tipo | Escenario | Evidencia |
|---|---|---|
| Build | Compilacion API con hosted service y DI | `dotnet build ...DocuArchi.Api.csproj --no-restore` |
| Unit/focal | Seleccion Office desde Document Processing | `DocumentProcessingOcrIntegrationTests` |
| Unit/focal | Worker queued/retry/cancel/reportes | `OfficeWorkerServicesTests` |
| DI | Registro de adapter, coordinator, queue, worker, processor, reportes y hosted service | `OcrDependencyInjectionTests` |
| Publicacion | Variables `DocumentProcessing__OfficeWorker__*` en web.config | `npm.cmd --prefix Tools/iis-deploy run opsxdeploy:test` |
| E2E harness | Fixtures Office reales y skips controlados para live | `scrum313OfficeWorker.live.e2e.test.js` |
| E2E live | Document Processing crea `ra_docproc_job`, Office crea `ra_office_job`, hosted worker procesa y persiste artefacto/chunks | `jobId=22`, `officeJobId=4`, `finalOfficeStatus=ready`, `finalDocprocStatus=ready` |

## E2E

Ruta oficial: `Tools/e2e-agent/`.

Ejecutado en modo live contra API local autenticada, MySQL local y `DocumentProcessing:OfficeWorker:Enabled=true`.

Archivos disponibles para el E2E:

- `.xlsx`: `C:\Users\maum_\Downloads\modelo_dinamico_costos_laborales_colombia_v2_CORREGIDO.xlsx`
- `.doc`: `C:\Users\maum_\Downloads\DBI -2026 GESTION DOCUMENTAL CONDICIONES TECNICAS-.doc`
- `.txt`: `C:\Users\maum_\Downloads\u_ex260611.log.txt`
- `.csv`: `C:\Users\maum_\Downloads\permission-catalog-20260206165952.csv`

Comando live esperado:

```powershell
$env:RUN_SCRUM313_LIVE_E2E='1'
$env:SCRUM313_CSV_PATH='C:\Users\maum_\Downloads\permission-catalog-20260206165952.csv'
$env:SCRUM313_XLSX_PATH='C:\Users\maum_\Downloads\modelo_dinamico_costos_laborales_colombia_v2_CORREGIDO.xlsx'
$env:SCRUM313_DOC_PATH='C:\Users\maum_\Downloads\DBI -2026 GESTION DOCUMENTAL CONDICIONES TECNICAS-.doc'
$env:SCRUM313_MYSQL_HOST='<host>'
$env:SCRUM313_MYSQL_USER='<user>'
$env:SCRUM313_MYSQL_PASSWORD='<password>'
$env:SCRUM313_MYSQL_DATABASE='<database>'
npm.cmd --prefix Tools/e2e-agent test -- test/scrum313OfficeWorker.live.e2e.test.js
```

Escenario E2E validado:

- `ra_docproc_job`: `id=22`, `processor_type=OFFICE`, `processor_job_id=4`, `status=ready`.
- `ra_office_job`: `id=4`, `provider=OpenXmlDirect`, `attempt_count=1`, `status=ready`.
- `ra_office_artifact`: artefacto `plain_text` creado en filesystem.
- `ra_office_text_chunk`: chunks creados con texto real.
- `ra_docproc_artifact`: reflejo Office creado para Document Processing.

Hallazgos corregidos durante E2E:

- El SQL Office canónico no incluía columnas consumidas por la implementación (`supported_extensions`, `max_parallel_jobs`, `retry_policy_json`); se alineó el script.
- `DocumentProcessingService.SelectProcessor` no ruteaba `.txt/.csv/.tsv` a Office aunque existía perfil `text-tabular-default`; se agregó el ruteo.
- `DapperCrudEngine.UpdateDynamicWithValidationAsync` reutilizaba el mismo nombre de parámetro para `SET` y `WHERE`; esto impedía cambiar `status` cuando el mismo campo era filtro. Se separaron parámetros de filtro con prefijo `filter_` para preservar la transición atomica `queued/retry_pending -> processing -> ready`.
