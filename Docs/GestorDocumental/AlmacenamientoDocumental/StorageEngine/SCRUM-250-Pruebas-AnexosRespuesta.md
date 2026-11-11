# SCRUM-250 Pruebas Anexos de Respuesta

## Continuidad del contrato — SCRUM-498

La corrección de [SCRUM-498](Core/SCRUM-498-anexos-respuesta-estado-inicial/01-Resumen.md) permite anexos con padre existente, ID positivo y estado de respuesta inicial `0`, sin exigir formalización ni documento definitivo. Los estados negativos y la aprobación negativa conservan su rechazo independiente; un estado nulo conserva la compatibilidad previa. Esta precisión sustituye la equivalencia entre estado inicial e inactividad en el contrato vigente.

Los resultados y evidencias originales de este documento se conservan como historial de SCRUM-250; no representan una reejecución de SCRUM-498. Las pruebas, contratos, diagramas y resultados de la corrección tienen su propia carpeta técnica enlazada. La discrepancia H-01 de catálogo/status se caracteriza allí y no se repara implícitamente.


## Pruebas automatizadas agregadas

Proyecto:

```text
tests/TramiteDiasVencimiento.Tests/TramiteDiasVencimiento.Tests.csproj
```

Archivos:

- `StorageAnexoRespuestaContractTests.cs`
- `StorageAnexoRespuestaValidatorTests.cs`
- `RespuestaRadicadoAnexoWriteRepositoryTests.cs`
- `StorageTransactionCoordinatorAnexoRespuestaTests.cs`
- `StorageAnexoRespuestaErrorTests.cs`
- `StorageAnexoRespuestaMySqlIntegrationTests.cs`

## Cobertura

| Area | Cobertura |
|---|---|
| DTO/contrato | Anexo nulo, completo y parcial. |
| Validador | Payload nulo, campos invalidos, gabinete largo, filename con ruta, filename largo permitido, padre, source-of-truth. |
| Repositorio | `QueryOptions`, filtros, `FOR UPDATE`, columnas reales, transaccion activa, ausencia de SQL manual. |
| Coordinador | Insert valido, filename truncado, anexo nulo, padre no encontrado, padre inactivo, duplicado, FK invalida, insert fallido y rollback. |
| Errores | Codigos requeridos, HTTP esperado, `meta.status`, sanitizacion. |
| Testcontainers | Omitido con razon explicita cuando Docker no esta disponible. |

## Comando focalizado ejecutado

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "FullyQualifiedName~AnexoRespuesta|FullyQualifiedName~RespuestaRadicadoAnexo"
```

Resultado:

```text
Correctas! - Con error: 0, Superado: 38, Omitido: 1, Total: 39
```

El skip corresponde a:

```text
StorageAnexoRespuestaMySqlIntegrationTests.ShouldValidateRaAnexosRespuestaWithMySqlTestcontainers
```

Razon:

```text
Docker Desktop/Testcontainers no disponible; docker version muestra cliente instalado pero daemon dockerDesktopLinuxEngine inexistente.
```

## Suite completa ejecutada

Comando:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore
```

Resultado:

```text
Con error! - Con error: 3, Superado: 937, Omitido: 12, Total: 952
```

Fallos detectados:

| Prueba | Resultado | Relacion con SCRUM-250 |
|---|---|---|
| `ServiceSincronizaEditorDocumentImagesTests.SincronizaAsync_CuandoRepoOk_RetornaOk` | `Assert.True()` esperaba `true`, obtuvo `false`. | No relacionada; modulo Editor/sincronizacion de imagenes. |
| `InitialContentEditorControllerTests.GetInitialContent_CuandoClaimInvalido_RetornaBadRequest` | `NullReferenceException` en `InitialContentEditorController.GetInitialContent`, linea 58. | No relacionada; modulo Editor. |
| `InitialContentEditorControllerTests.GetInitialContent_CuandoServiceOk_RetornaOk` | `NullReferenceException` en `InitialContentEditorController.GetInitialContent`, linea 58. | No relacionada; modulo Editor. |

Interpretacion:

- La suite completa compila.
- No hay fallos en pruebas nuevas de SCRUM-250.
- El bloqueo de suite completa corresponde a pruebas existentes fuera de almacenamiento/anexos de respuesta.

## Docker/Testcontainers

Comando verificado:

```powershell
docker version
```

Resultado operacional:

```text
Client: 28.5.1
error during connect: dockerDesktopLinuxEngine no existe
```

Por esta razon no se ejecuta MySQL Testcontainers en esta estacion.

## E2E Agent

### Preparacion real SCRUM-250

API local:

```text
DocuArchi.Api.scrum250-anexo
https://localhost:7101
```

Nota de ambiente:

- `Invoke-RestMethod` y `curl.exe` de Windows fallaron contra HTTPS local por Schannel.
- El agente Node ejecuto correctamente con `NODE_TLS_REJECT_UNAUTHORIZED=0`.
- La advertencia TLS aplica solo a esta prueba local.

Datos usados:

| Campo | Valor |
|---|---|
| `NombreGabinete` | `Correspo` |
| `IdRespuestaRadicado` | `640` |
| `IdTareaWorkflow` | `933` |
| `IdRutaWorkflow` | `9` |
| `IdExpediente` | `143` |
| `NombreExpediente` | `1800000176` |
| `IdUnidadConservacion` | `27` |
| `NombreUnidadConservacion` | `161200000019` |
| `IdClaseDocumento` | `10` |
| `ClaseDocumento` | `DOCUMENTO DIGITALIZADO` |
| `AnexoRespuesta.NombreArchivo` | `small.pdf` |

Resolucion de datos:

- `GET /api/GestionCorrespondencia/solicita-estructura-respuesta-id-tarea?idTareaWf=933` retorno `IdRespuestaRadicado=640`, `IdRutaWf=9`, `IdTareaWf=933` y radicado `2500466700035`.
- `POST /api/PlantillaRadicado/solicitaAutoCompleteTokenExpedienteRadicado` con `TextoBuscado=COMPROBANTES` retorno `IdExpediente=143`, codigo `1800000176`, descripcion `COMPROBANTES 2020`.
- `ra_tipo_documento.ID_TIPO_DOCUMENTO=43` no existe en `DA`; por eso se uso `IdClaseDocumento=10`, que existe con `UNIDAD_CONSERVA=DIGITALIZADO`.

### E2E positivo real

Corridas recientes con API reiniciada en `https://localhost:7101`:

| Escenario | Fixture | Reporte | Resultado funcional |
|---|---|---|---|
| TRD + expediente + unidad + anexo | `Tools/e2e-agent/fixtures/scrum-250-almacenamiento-trd-expediente-anexo.inputs.json` | `Tools/e2e-agent/reports/api-e2e-auto-20260604T000621Z-almacenamiento/api-e2e-auto-20260604T000621Z.summary.json` | `POST /almacenamiento` 200, `idAlmacen=9933`, `idRegistroProduccion=22995`, `idIndice=4821`, `anexoRelationCreated=True`. |
| Anexo sin TRD/expediente/unidad | `Tools/e2e-agent/fixtures/scrum-250-almacenamiento-anexo-sin-trd-exp-unidad.inputs.json` | `Tools/e2e-agent/reports/api-e2e-auto-20260604T000836Z-almacenamiento/api-e2e-auto-20260604T000836Z.summary.json` | `POST /almacenamiento` 200, `idAlmacen=9934`, `idRegistroProduccion=22996`, `idIndiceElectronico=(null)`, `anexoRelationCreated=True`. |
| Sin anexo y sin TRD/expediente/unidad | `Tools/e2e-agent/fixtures/scrum-250-almacenamiento-sin-trd-exp-unidad-sin-anexo.inputs.json` | `Tools/e2e-agent/reports/api-e2e-auto-20260604T000852Z-almacenamiento/api-e2e-auto-20260604T000852Z.summary.json` | `POST /almacenamiento` 200, `idAlmacen=9935`, `idRegistroProduccion=22997`, `idIndiceElectronico=(null)`, `anexoRelationCreated=False`. |
| TRD + expediente + unidad + anexo | `Tools/e2e-agent/fixtures/scrum-250-almacenamiento-trd-expediente-anexo.inputs.json` | `Tools/e2e-agent/reports/api-e2e-auto-20260604T003042Z-almacenamiento/api-e2e-auto-20260604T003042Z.summary.json` | `POST /almacenamiento` 200, `anexoRelationCreated=True`, `status=needs_input` (bloqueo esperado por `DELETE /upload-temporal` no destructivo). |
| Anexo sin TRD/expediente/unidad | `Tools/e2e-agent/fixtures/scrum-250-almacenamiento-anexo-sin-trd-exp-unidad.inputs.json` | `Tools/e2e-agent/reports/api-e2e-auto-20260604T003056Z-almacenamiento/api-e2e-auto-20260604T003056Z.summary.json` | `POST /almacenamiento` 200, `anexoRelationCreated=True`, `status=needs_input` (bloqueo esperado por política de eliminación). |
| Sin anexo y sin TRD/expediente/unidad | `Tools/e2e-agent/fixtures/scrum-250-almacenamiento-sin-trd-exp-unidad-sin-anexo.inputs.json` | `Tools/e2e-agent/reports/api-e2e-auto-20260604T003058Z-almacenamiento/api-e2e-auto-20260604T003058Z.summary.json` | `POST /almacenamiento` 200, `anexoRelationCreated=False`, `status=needs_input` (bloqueo esperado por política de eliminación). |
| TRD + expediente + unidad + anexo | `Tools/e2e-agent/fixtures/scrum-250-almacenamiento-trd-expediente-anexo.inputs.json` | `Tools/e2e-agent/reports/api-e2e-auto-20260604T004250Z-almacenamiento/api-e2e-auto-20260604T004250Z.summary.json` | `POST /almacenamiento` 200, `anexoRelationCreated=True`, `status=passed` (`--allow-mutations --allow-destructive --no-interactive --fixture smallPdf`). |
| Anexo sin TRD/expediente/unidad | `Tools/e2e-agent/fixtures/scrum-250-almacenamiento-anexo-sin-trd-exp-unidad.inputs.json` | `Tools/e2e-agent/reports/api-e2e-auto-20260604T004301Z-almacenamiento/api-e2e-auto-20260604T004301Z.summary.json` | `POST /almacenamiento` 200, `anexoRelationCreated=True`, `status=passed` (`--allow-mutations --allow-destructive --no-interactive --fixture smallPdf`). |
| Sin anexo y sin TRD/expediente/unidad | `Tools/e2e-agent/fixtures/scrum-250-almacenamiento-sin-trd-exp-unidad-sin-anexo.inputs.json` | `Tools/e2e-agent/reports/api-e2e-auto-20260604T004256Z-almacenamiento/api-e2e-auto-20260604T004256Z.summary.json` | `POST /almacenamiento` 200, `anexoRelationCreated=False`, `status=passed` (`--allow-mutations --allow-destructive --no-interactive --fixture smallPdf`). |

### Pruebas de concurrencia (flow:load)

Se ejecutó una corrida de carga coordinada con el mismo contrato:

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:load -- --config config.local.json --flow auto --target almacenamiento --input-file Tools/e2e-agent/fixtures/scrum-250-almacenamiento-trd-expediente-anexo.inputs.json --allow-mutations --allow-destructive-methods --users 3 --iterations 2
```

Resultado:

- `status`: `passed`
- `users`: `3`
- `iterations`: `2`
- `totalRequests`: `36`
- `passed`: `30`
- `businessOrValidation`: `6` (sin impactos de infraestructura)
- `unexpected500`: `0`
- `errorRate`: `0`
- `throughputPerSecond`: `14.34`

Resumen de validación:

- `/api/gestor-documental/almacenamiento/upload-temporal/init`: `200` en 6 solicitudes
- `/api/gestor-documental/almacenamiento`: `200` en 6 solicitudes
- `/api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}`: `400` controlado en 6 solicitudes (lógica de idempotencia/estado de temporal ya consumido tras commit)

En las corridas sin `--allow-destructive`, el reporte del agente queda como `needs_input` solo porque el paso `DELETE /upload-temporal/...` está bloqueado por política (`destructive_method_disabled`). No es fallo funcional: el backend ejecuta la limpieza post-consumo dentro de la fase física.

Evidencia de limpieza de rutas temporales consumidas:

```powershell
Test-Path C:\AppData\DocuArchiApi\temp\storage-upload\usr_141_30cf2a32e0b34bab8029d755610f0fd2
Test-Path C:\AppData\DocuArchiApi\temp\storage-upload\usr_141_7452e3e3c8e04dd19e866d02f2573420
Test-Path C:\AppData\DocuArchiApi\temp\storage-upload\usr_141_f8439f0d5cea4042a8ed1d5145987846
```

Resultado:

```text
False
False
False
```

Interpretacion: la ruta temporal consumida ya no existe; por lo tanto tampoco queda directorio `chunks` completado dentro de esa sesion.

Comando ejecutado:

```powershell
$env:NODE_TLS_REJECT_UNAUTHORIZED='0'
npm.cmd --prefix Tools/e2e-agent run flow:auto -- --target almacenamiento --input-file Tools/e2e-agent/reports/api-e2e-auto-20260603T220803Z-almacenamiento/api-e2e-auto-20260603T220803Z.inputs.json --allow-mutations
```

Resultado:

```text
Report JSON: Tools/e2e-agent/reports/api-e2e-auto-20260603T222408Z-almacenamiento/api-e2e-auto-20260603T222408Z.summary.json
Report HTML: Tools/e2e-agent/reports/api-e2e-auto-20260603T222408Z-almacenamiento/api-e2e-auto-20260603T222408Z.report.html
Flow status: needs_input
Executed steps: 6
Failures: 0
Warnings: 1
```

Interpretacion:

- `POST /upload-temporal/init`: `200`.
- `PUT /chunk/0`: `200`.
- `GET /status`: `200`.
- `POST /complete`: `200`.
- `POST /almacenamiento`: `200`.
- `DELETE /upload-temporal/...`: bloqueado por politica del agente (`destructive_method_disabled`).

El warning del `DELETE` no indica fuga funcional: el almacenamiento exitoso ejecuto limpieza post-consumo desde backend.

Evidencia de logs:

```text
requestId=SCRUM-250-E2E-20260603-001
idAlmacen=9931
idExpediente=143
stage=transaction.anexoRespuesta durationMs=27
stage=transaction.commit durationMs=3
stage=physical.cleanupTemporaryUpload durationMs=2
stage=physical.total durationMs=28
```

Verificacion DB:

```text
SELECT id_anexo_respuesta,
       ra_respuesta_radicado_ID_RESPUESTA_RADICADO,
       id_imagen_gabinete,
       nombre_gabinete,
       nombre_archivo
FROM ra_anexos_respuesta
WHERE ra_respuesta_radicado_ID_RESPUESTA_RADICADO = 640
  AND id_imagen_gabinete = 9931
  AND nombre_gabinete = 'Correspo';
```

Resultado:

```text
id_anexo_respuesta=120
ra_respuesta_radicado_ID_RESPUESTA_RADICADO=640
id_imagen_gabinete=9931
nombre_gabinete=Correspo
nombre_archivo=small.pdf
```

Verificacion limpieza temporal post-consumo:

```powershell
Get-ChildItem C:\AppData\DocuArchiApi\temp -Recurse |
  Where-Object { $_.FullName -like '*usr_141_5ed1739ccf7d4e8c8d9873af6bb5293f*' -or $_.Name -eq 'af_8ba432e44d2049e99a074140d06db6fd.pdf' }
```

Resultado: sin filas. La ruta temporal consumida y su archivo final fueron removidos por `physical.cleanupTemporaryUpload`.

### E2E negativo de limpieza no prematura

Se ejecuto una corrida con `IdClaseDocumento=43`.

Resultado:

```text
Report JSON: Tools/e2e-agent/reports/api-e2e-auto-20260603T222035Z-almacenamiento/api-e2e-auto-20260603T222035Z.summary.json
POST /almacenamiento: 500
code=STO-DB-TRANSACTION-FAILED
stage=transaction.expedienteUnidad
```

Causa verificada:

- `ra_tipo_documento.ID_TIPO_DOCUMENTO=43` no existe en `DA`.
- El flujo hizo rollback antes de consumo fisico.

Verificacion temporal posterior al fallo:

```text
C:\AppData\DocuArchiApi\temp\usr_141_ffc86d3e6c994266935ec9bace89fd28
C:\AppData\DocuArchiApi\temp\usr_141_ffc86d3e6c994266935ec9bace89fd28\af_fa61dfd7f78a4357a0fc1ab2fbea44c5.pdf
C:\AppData\DocuArchiApi\temp\usr_141_ffc86d3e6c994266935ec9bace89fd28\session.json
```

Interpretacion: ante rollback DB, el backend no elimino el upload temporal antes de consumo exitoso.

### Bloqueos E2E documentados

Duplicado real por API:

- La llave funcional de duplicado es `IdRespuestaRadicado + idAlmacen + nombreGabinete`.
- El endpoint de almacenamiento siempre reserva un `idAlmacen` nuevo por request.
- Por lo tanto, el frontend/agente no puede producir un duplicado real de esa llave sin manipular DB o exponer un contrato de prueba que reutilice `idAlmacen`.

TTL/stale cleanup:

- `StorageUpload.TtlMinutes=1440`.
- `StorageUpload.CleanupIntervalMinutes=60`.
- La evidencia TTL queda bloqueada en esta estacion porque requeriria esperar el TTL real o alterar configuracion de ambiente.
