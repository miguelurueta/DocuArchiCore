# SCRUM-233 - Observabilidad performance almacenamiento

## Objetivo

Instrumentar el flujo `POST /api/gestor-documental/almacenamiento` para explicar la latencia p95 observada en pruebas reales de concurrencia, sin modificar reglas de negocio ni contrato API.

## Contrato de logs

Los logs de performance usan dos mensajes estructurados:

```text
StoragePerf requestId={RequestId} stage={Stage} durationMs={DurationMs} nombreGabinete={NombreGabinete} usuarioId={UsuarioId} idAlmacen={IdAlmacen} idExpediente={IdExpediente} disco={Disco} carpeta={Carpeta}
```

```text
StoragePerfError requestId={RequestId} stage={Stage} durationMs={DurationMs} nombreGabinete={NombreGabinete} usuarioId={UsuarioId} idAlmacen={IdAlmacen} idExpediente={IdExpediente}
```

Los campos `idAlmacen`, `idExpediente`, `disco` y `carpeta` se registran cuando ya existen en la etapa medida.

## Etapas instrumentadas

| Capa | Stages principales |
|---|---|
| API | `api.total`, `api.claims`, `api.featureFlag`, `api.useCase` |
| UseCase | `usecase.total`, `usecase.basicValidation`, `usecase.ensureUploadCompleted`, `usecase.contextBuild`, `usecase.orchestrator` |
| Orchestrator | `orchestrator.total`, `orchestrator.validation`, `orchestrator.metadata`, `orchestrator.transaction`, `orchestrator.physical`, `orchestrator.compensation` |
| Validation | `validation.total`, `validation.{ValidatorName}` |
| Metadata | `metadata.total`, `metadata.fileExists`, `metadata.fileSize`, `metadata.pageCount`, `metadata.pageFallback` |
| Transaction | `transaction.total`, `transaction.openConnection`, `transaction.begin`, `transaction.identityReserve`, `transaction.lockSystem1`, `transaction.lockDiskQuota`, `transaction.updateSystem1`, `transaction.updateDiskQuota`, `transaction.resolveDescriptors`, `transaction.insertGabinete`, `transaction.insertInventario`, `transaction.expedienteUnidad`, `transaction.updateGabineteMetadata`, `transaction.ensureTipoDocumento`, `transaction.indiceElectronico`, `transaction.workflowLog`, `transaction.commit`, `transaction.rollback` |
| Physical | `physical.total`, `physical.buildFilePlan`, `physical.copyFile`, `physical.buildXml`, `physical.writeXml`, `physical.updateExpedienteXml`, `physical.compensation` |
| XML indice | `xmlIndice.total`, `xmlIndice.getRoute`, `xmlIndice.buildModel`, `xmlIndice.loadXml`, `xmlIndice.findParent`, `xmlIndice.nextOrder`, `xmlIndice.appendNode`, `xmlIndice.writeTemp`, `xmlIndice.replaceFile`, `xmlIndice.deleteBackup` |

## Lectura operativa

1. Agrupar logs por `requestId`.
2. Ordenar por `stage`.
3. Comparar `durationMs` de `orchestrator.transaction` contra `orchestrator.physical`.
4. Si `orchestrator.transaction` domina, revisar `transaction.lockSystem1`, `transaction.lockDiskQuota`, `transaction.expedienteUnidad` y `transaction.indiceElectronico`.
5. Si `orchestrator.physical` domina, revisar `physical.copyFile`, `physical.writeXml`, `physical.updateExpedienteXml` y los stages `xmlIndice.*`.

## Prueba de carga posterior

Usar el input generado por el agente E2E:

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:load -- --target almacenamiento --input-file reports\...\inputs.json --users 20 --iterations 3 --allow-mutations
```

Con los logs, consolidar:

| Stage | avgMs | p95Ms | maxMs | Posible causa |
|---|---:|---:|---:|---|
| api.total | | | | tiempo total observado por API |
| orchestrator.validation | | | | validaciones dinamicas/gabinete |
| orchestrator.metadata | | | | filesystem/page count |
| orchestrator.transaction | | | | DB/locks/transaccion |
| transaction.lockSystem1 | | | | contencion por gabinete/system1 |
| transaction.lockDiskQuota | | | | contencion por disco_detalle |
| transaction.expedienteUnidad | | | | contencion expediente/unidad legacy |
| transaction.indiceElectronico | | | | expediente/indice electronico |
| orchestrator.physical | | | | filesystem/XML |
| physical.updateExpedienteXml | | | | XML expediente |
| xmlIndice.replaceFile | | | | reemplazo atomico XML |

## Evidencia E2E real

Prueba ejecutada contra `https://localhost:7101` con `20` usuarios virtuales, `3` iteraciones y mutaciones habilitadas:

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:load -- --target almacenamiento --input-file reports\api-e2e-auto-20260531T142222Z-almacenamiento\api-e2e-auto-20260531T142222Z.inputs.json --users 20 --iterations 3 --allow-mutations
```

Artefactos generados:

- `Tools/e2e-agent/reports/api-e2e-load-20260601T015108Z-almacenamiento/api-e2e-load-20260601T015108Z.summary.json`
- `Tools/e2e-agent/reports/api-e2e-load-20260601T015108Z-almacenamiento/api-e2e-load-20260601T015108Z.metrics.json`
- `Tools/e2e-agent/reports/api-e2e-load-20260601T015108Z-almacenamiento/api-e2e-load-20260601T015108Z.report.html`
- `DocuArchi.Api/logs/storage-perf-20260601-015045.log`

Resultado global:

| Metrica | Valor |
|---|---:|
| Requests totales | 300 |
| Exitosos | 300 |
| Fallidos | 0 |
| Timeouts | 0 |
| Error rate | 0% |
| Duracion total | 4310 ms |
| Throughput | 69.61 req/s |
| Avg | 263.45 ms |
| P95 | 607 ms |
| P99 | 940 ms |
| Max | 1013 ms |

Resumen por endpoint:

| Endpoint | Total | Passed | AvgMs | P95Ms | MaxMs |
|---|---:|---:|---:|---:|---:|
| `POST /api/gestor-documental/almacenamiento` | 60 | 60 | 494.32 | 940 | 1013 |
| `POST /api/gestor-documental/almacenamiento/upload-temporal/init` | 60 | 60 | 171.00 | 281 | 281 |
| `PUT /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/chunk/{chunkIndex}` | 60 | 60 | 214.97 | 274 | 283 |
| `POST /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/complete` | 60 | 60 | 224.50 | 235 | 238 |
| `GET /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/status` | 60 | 60 | 212.48 | 228 | 271 |

Resumen interno `StoragePerf` para el endpoint final:

| Stage | Count | AvgMs | P95Ms | P99Ms | MaxMs | Lectura |
|---|---:|---:|---:|---:|---:|---|
| `api.total` | 60 | 280.05 | 712 | 797 | 797 | Tiempo interno total del API para almacenamiento final |
| `orchestrator.transaction` | 60 | 195.30 | 583 | 668 | 668 | Etapa dominante |
| `transaction.identityReserve` | 60 | 154.45 | 538 | 621 | 621 | Reserva de identidad concentra la latencia |
| `transaction.lockSystem1` | 60 | 150.92 | 535 | 619 | 619 | Posible contencion serializada por `system1`/consecutivo |
| `orchestrator.validation` | 60 | 25.27 | 51 | 61 | 61 | Validacion no domina |
| `orchestrator.physical` | 60 | 30.40 | 47 | 105 | 105 | Fisico/XML no domina en esta corrida |
| `xmlIndice.total` | 61 | 24.57 | 39 | 53 | 53 | XML indice estable |
| `transaction.openConnection` | 60 | 3.12 | 15 | 20 | 20 | Conexion no domina |

Diagnostico de la corrida:

- La prueba real fue exitosa y no reprodujo los timeouts previos.
- El punto mas costoso del flujo final no fue filesystem, PDF ni XML; fue la transaccion.
- Dentro de la transaccion, la mayor latencia esta en `transaction.identityReserve` y particularmente `transaction.lockSystem1`.
- La causa probable es contencion transaccional al reservar consecutivos/identidad para el gabinete o recurso compartido equivalente.
- La optimizacion recomendada debe enfocarse en la reserva de identidad y bloqueo de `system1`, no en quitar pasos funcionales del servicio.

## Evidencia E2E real - carga mayor

Prueba ejecutada con `50` usuarios virtuales, `3` iteraciones, mutaciones habilitadas y `--force` para superar el guardrail de carga del agente:

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:load -- --target almacenamiento --input-file reports\api-e2e-auto-20260531T142222Z-almacenamiento\api-e2e-auto-20260531T142222Z.inputs.json --users 50 --iterations 3 --allow-mutations --force
```

Artefactos generados:

- `Tools/e2e-agent/reports/api-e2e-load-20260601T020024Z-almacenamiento/api-e2e-load-20260601T020024Z.summary.json`
- `Tools/e2e-agent/reports/api-e2e-load-20260601T020024Z-almacenamiento/api-e2e-load-20260601T020024Z.metrics.json`
- `Tools/e2e-agent/reports/api-e2e-load-20260601T020024Z-almacenamiento/api-e2e-load-20260601T020024Z.report.html`

Resultado global:

| Metrica | Valor |
|---|---:|
| Requests totales | 750 |
| Exitosos | 750 |
| Fallidos | 0 |
| Timeouts | 0 |
| Error rate | 0% |
| Duracion total | 6061 ms |
| Throughput | 123.74 req/s |
| Avg | 364.82 ms |
| P95 | 1099 ms |
| P99 | 1845 ms |
| Max | 2090 ms |

Resumen por endpoint:

| Endpoint | Total | Passed | AvgMs | P95Ms | MaxMs |
|---|---:|---:|---:|---:|---:|
| `POST /api/gestor-documental/almacenamiento` | 150 | 150 | 969.26 | 1845 | 2090 |
| `POST /api/gestor-documental/almacenamiento/upload-temporal/init` | 150 | 150 | 188.10 | 318 | 326 |
| `POST /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/complete` | 150 | 150 | 235.03 | 260 | 271 |
| `PUT /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/chunk/{chunkIndex}` | 150 | 150 | 208.89 | 239 | 313 |
| `GET /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/status` | 150 | 150 | 222.81 | 236 | 241 |

Resumen interno `StoragePerf` para las ultimas `150` operaciones finales:

| Stage | Count | AvgMs | P95Ms | P99Ms | MaxMs | Lectura |
|---|---:|---:|---:|---:|---:|---|
| `api.total` | 150 | 741.96 | 1567 | 1761 | 1819 | Tiempo interno total del API |
| `orchestrator.transaction` | 150 | 654.67 | 1413 | 1616 | 1656 | Etapa dominante |
| `transaction.identityReserve` | 150 | 612.77 | 1362 | 1586 | 1612 | Reserva de identidad concentra la degradacion |
| `transaction.lockSystem1` | 150 | 609.87 | 1354 | 1582 | 1610 | Contencion principal confirmada |
| `orchestrator.validation` | 150 | 33.79 | 105 | 121 | 122 | Sube, pero no domina |
| `orchestrator.physical` | 150 | 31.71 | 54 | 74 | 93 | Fisico/XML estable |
| `xmlIndice.total` | 150 | 24.38 | 39 | 68 | 88 | XML indice estable |

Comparacion `20` vs `50` usuarios:

| Medida | 20 usuarios | 50 usuarios | Lectura |
|---|---:|---:|---|
| Requests totales | 300 | 750 | Mayor carga efectiva |
| Error rate | 0% | 0% | El flujo es estable funcionalmente |
| P95 global | 607 ms | 1099 ms | La latencia crece con concurrencia |
| P95 `POST almacenamiento` | 940 ms | 1845 ms | El endpoint final es el mas sensible |
| P95 `transaction.lockSystem1` | 535 ms | 1354 ms | La contencion escala con carga |

Conclusion de carga mayor:

- La API soporta `50` usuarios concurrentes sin errores ni timeouts en esta corrida.
- La latencia si escala de forma sensible en el endpoint final.
- La evidencia confirma que el riesgo de performance esta en la serializacion de la reserva de identidad/consecutivo, no en el procesamiento fisico del archivo.
- Antes de subir a cargas mayores, conviene crear un ticket de optimizacion especifico para `transaction.identityReserve` / `transaction.lockSystem1`.

## Evidencia de validacion

Pruebas focalizadas ejecutadas:

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "StorageStageTimerTests|ExpedienteIndiceXmlServiceTests|ExpedienteIndiceXmlWriterTests|AlmacenarDocumentoUseCaseTests|AlmacenamientoDocumentalControllerTests" -nologo
```

Resultado: `22/22` pruebas correctas.

Advertencias observadas: warnings existentes de nullable/plataforma y `NU1900` por consulta de vulnerabilidades NuGet sin acceso de red. No bloquean SCRUM-233.

Validacion final de cierre ejecutada:

```powershell
dotnet build D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\DocuArchi.Api.csproj -nologo
```

Resultado:

```text
Compilacion correcta.
0 advertencias.
0 errores.
```

Pruebas focalizadas de cierre:

```powershell
dotnet test D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "StorageStageTimerTests|ExpedienteIndiceXmlServiceTests" -nologo
```

Resultado:

```text
4/4 pruebas correctas.
0 fallidas.
0 omitidas.
```

Nota operativa:

- La primera ejecucion sin permisos elevados fallo al escribir en `DocuArchi.Api/obj/Debug/net10.0/rjsmrazor.dswa.cache.json`.
- El fallo correspondio a permisos/sandbox sobre artefactos generados fuera del writable root principal, no a error de codigo.
- Reejecutado con permisos adecuados, build y pruebas pasaron correctamente.

## No cambios funcionales

- No cambia el contrato `AppResponses`.
- No cambia el mapping de errores.
- No cambia frontend.
- No se agregan dependencias externas.
- No se cambian queries, indices ni aislamiento transaccional.
- La optimizacion queda para un ticket posterior basado en evidencia.
