# Pruebas

## Comandos ejecutados

```powershell
openspec.cmd validate scrum-282-integracion-provider-radicacion --strict
```

Resultado: cambio valido. La telemetria PostHog fallo por red restringida despues de la validacion.

```powershell
dotnet build DocuArchiCore.sln
```

Resultado: compilacion correcta, 0 errores, 9 warnings existentes.

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~AlmacenarDocumentoUseCaseTests"
```

Resultado: 14/14 tests correctos.

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~CabinetIndexProviders|FullyQualifiedName~AlmacenarDocumentoUseCaseTests"
```

Resultado: 51/51 tests correctos.

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~CabinetIndexProviders|FullyQualifiedName~Almacenamiento"
```

Resultado: 45/45 tests correctos.

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "FullyQualifiedName~StorageGabineteMetadataRepository_ShouldNotFilterByVisible"
```

Resultado: 1/1 test correcto. Se ejecuto sin sandbox porque el build escribe en proyectos hermanos (`MiApp.Repository\obj`) fuera del root escribible de la sesion.

## Escenarios cubiertos

- Resolucion Cabinet Index antes del orquestador.
- Fail-fast por error Cabinet Index antes del orquestador.
- Fail-fast por policy ambigua, provider duplicado, provider null/incompleto y campos efectivos invalidos.
- Provider `BuildAsync` ejecutado una vez.
- Orquestador recibe `CabinetIndexResolution` y campos efectivos.
- Request sin seed mantiene flujo request-only/legacy.
- DI inyecta `ICabinetIndexResolutionPoint` cuando esta registrado.
- Metadata de validacion de gabinete no usa `VISIBLE = 1` como filtro de existencia de campo.

## E2E

Se ejecuto E2E real con `Tools/e2e-agent/` contra `DocuArchi.Api` local en `http://localhost:5000`.

Preparacion:

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:dry -- --target almacenamiento --input-file fixtures/scrum-282-storage-radicacion-provider-correspo.inputs.json
```

Resultado actualizado: `passed`, 6 pasos planeados, 0 inputs faltantes.

Evidencia dry-run actual:

- Summary: `Tools/e2e-agent/reports/api-e2e-auto-20260616T192939Z-almacenamiento/api-e2e-auto-20260616T192939Z.summary.json`.
- HTML: `Tools/e2e-agent/reports/api-e2e-auto-20260616T192939Z-almacenamiento/api-e2e-auto-20260616T192939Z.report.html`.

Ejecucion mutante:

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:auto -- --target almacenamiento --input-file "D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Tools\e2e-agent\reports\api-e2e-auto-20260616T153456Z-almacenamiento\api-e2e-auto-20260616T153456Z.inputs.json" --fixture smallPdf --allow-mutations --allow-destructive
```

Ejecucion actualizada y obligatoria:

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:auto -- --target almacenamiento --input-file "D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Tools\e2e-agent\reports\api-e2e-auto-20260616T192939Z-almacenamiento\api-e2e-auto-20260616T192939Z.inputs.json" --fixture smallPdf --allow-mutations --allow-destructive
```

Resultado: `passed`, 6/6 pasos ejecutados, 0 failures, 0 warnings. El POST principal de almacenamiento respondio HTTP 200.

Evidencia:

- Summary: `Tools/e2e-agent/reports/api-e2e-auto-20260616T192951Z-almacenamiento/api-e2e-auto-20260616T192951Z.summary.json`.
- HTML: `Tools/e2e-agent/reports/api-e2e-auto-20260616T192951Z-almacenamiento/api-e2e-auto-20260616T192951Z.report.html`.
- Fixture: `Tools/e2e-agent/fixtures/scrum-282-storage-radicacion-provider-correspo.inputs.json`.

El flujo ejecuto:

1. `POST /upload-temporal/init` -> 200.
2. `PUT /upload-temporal/{rutaTemporalId}/{archivoTemporalId}/chunk/0` -> 200.
3. `GET /upload-temporal/{rutaTemporalId}/{archivoTemporalId}/status` -> 200.
4. `POST /upload-temporal/{rutaTemporalId}/{archivoTemporalId}/complete` -> 200.
5. `POST /api/gestor-documental/almacenamiento` -> 200.
6. `DELETE /upload-temporal/{rutaTemporalId}/{archivoTemporalId}` -> 400 `business_or_validation`, esperado despues de que el almacenamiento consume y limpia el upload temporal.

Evidencia funcional en logs:

- `RADICACION source resolved` primero con `sourceName=documento_origen found=True` y luego con `sourceName=expediente_archivo found=True`, confirmando que el provider ubico el expediente desde el indice del documento origen.
- `RADICACION provider start` y `RADICACION provider built` para `requestId=scrum-282-radicacion-provider-usr_141_1c2b5edec8af4488881d09521e8ef812`.
- `CabinetIndex provider fields skipped by target metadata ... skippedFields=1`, descartando `NOMBREAREA` porque no existe en metadata del gabinete destino.
- `CabinetIndex resuelto` con `providerKey=RADICACION`, `providerVersion=1.0.0`, `providerFieldsCount=14`, `effectiveFieldsCount=18`.
- `usecase.cabinetIndexResolution` antes de `Inicio almacenamiento`.
- No aparece `orchestrator.cabinetIndexResolution` para el mismo request, confirmando ejecucion unica.
- Validacion storage completa: `Fin ValidationPipeline ... cantidadErrores=0`.
- Persistencia real en flujo transaccional: `idAlmacen=16176`, `idRegistroProduccion=23029`, `gabinete dinamico insert OK`, `inventario documental insertado`.
- Registro de anexo: `idRespuestaRadicado=640`, `rowsAffected=1`, `anexoRelationCreated=True`, `id_anexo_respuesta=145`.
- Fase fisica completada y orquestador `estado=Completed`.

Evidencia directa en tablas para `idAlmacen=16176`:

- `CONTABIL`: `ID=16176`, `ID_EXPEDIENTE=575`, `EXPEDIENTE=EGRESOS 2026 ABRIL`, `ID_TIPO_EXPEDIENTE=6`, `ID_TIPO_UNIDAD_DOCUMENTAL=2`, `ID_CLASE_DOCUMENTO=10`, `CLASEDOCUMENTO=DOCUMENTO DIGITALIZADO`, `FECHAELABORACION=2026-04-20`, `ID_TIPODOCUMENTO=43`, `TIPODOCUMENTO=Comprobante De Egreso`.
- `registro_producion_documental`: `ID_REGISTRO_PRODUCION_DOCUMENTAL=23029`, `ID_DOCUMENTO_DOCUARCHI_ALMACEN=16176`, `NOMBRE_GABINETE=CONTABIL`, `RADICADO_DOCUMENTO=2600466700019`, `ID_TIPO_DOCUMENTO=43`, `DESCRIPCION_TIPO_DOCUMENTO=Comprobante De Egreso`, `FECHA_ELABORACION=2026-04-20`.
- `ra_anexos_respuesta`: `id_anexo_respuesta=145`, `ra_respuesta_radicado_ID_RESPUESTA_RADICADO=640`, `id_imagen_gabinete=16176`, `nombre_gabinete=CONTABIL`, `nombre_archivo=small.pdf`.

Intento descartado:

- Fixture previo con `NombreGabinete=RADICACION` fallo con HTTP 500 porque el ambiente local no tiene opciones `system1` para ese gabinete. Ese fallo se uso para ajustar el fixture a `Correspo`, manteniendo `ProviderKey=RADICACION`.
- Ejecuciones posteriores evidenciaron que `ID_TIPODOCUMENTO` era rechazado como "Campo no reconocido" cuando la metadata de validacion filtraba por `VISIBLE = 1`. Se corrigio la consulta para validar contra metadata completa del gabinete, porque los campos no visibles pueden existir y ser llenados por front oculto/backend/provider.
- Ejecuciones posteriores evidenciaron que `NOMBREAREA` podia venir desde fuente RADICACION aunque no existiera en la metadata del gabinete destino. Se filtro solo el campo provider-only contra metadata destino antes del merge; campos invalidos enviados por request siguen fallando en `GabineteRequiredFieldsValidator`.

## Observaciones

`dotnet test` reporto warnings existentes de nulabilidad/plataforma y `NU1900` por acceso restringido a `api.nuget.org`; no bloquearon compilacion ni ejecucion.

## Cierre Tecnico Posterior

Se agregaron pruebas obligatorias de deuda tecnica para cerrar SCRUM-282:

- Metadata backend/indexable no filtra `VISIBLE`.
- Metadata visible UI filtra `VISIBLE = 1`.
- DI registra `IRadicacionLegacySourceRepository`.
- Relacion expediente-gabinete no usa `JSON_OBJECT`.
- Lecturas dinamicas RADICACION usan aliases `F0..Fn` compatibles con la base local.

## E2E Final Obligatoria RADICACION CORRESPO

Comando:

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:auto -- --target almacenamiento --input-file Tools/e2e-agent/fixtures/scrum-282-storage-radicacion-provider-correspo.inputs.json --fixture smallPdf --allow-mutations
```

Resultado de referencia:

- Summary: `Tools/e2e-agent/reports/api-e2e-auto-20260617T135407Z-almacenamiento/api-e2e-auto-20260617T135407Z.summary.json`.
- `POST /api/gestor-documental/almacenamiento` -> HTTP 200.
- `failures=0`.
- `missingInputs=0`.
- Estado `needs_input` solo por `DELETE` de limpieza bloqueado por politica del agente.

Validacion provider:

```text
fieldsInputCount=0
fieldsResolved=18
skippedFields=2
seedFields=0
providerFields=16
effectiveFields=16
columnasDinamicas=16
```

Persistencia real:

```text
CORRESPO.ID=9969
NUMERORADICA=2600466700021
ENLASE=2600466700021
ASUNTO=TR
DESCRIPCIONDOCU=TUTELAS
DESTINATARIO=Carolina Cruz Villareal Nuñes
REMITENTE=EMSA
ID_EXPEDIENTE=576
ra_anexos_respuesta.id_anexo_respuesta=152
```

## E2E Concurrencia RADICACION CORRESPO

Comando:

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:auto -- --target almacenamiento --input-file Tools/e2e-agent/fixtures/scrum-282-storage-radicacion-provider-correspo.inputs.json --fixture smallPdf --allow-mutations --concurrency 3 --duration 1s
```

Resultado:

```text
status=passed
vus=3
iterations=3
totalRequests=18
successfulRequests=18
failedRequests=0
errorRate=0
p95DurationMs=713
```

Registros creados:

```text
CORRESPO.ID=9970 -> anexo=153 -> inventario=23043
CORRESPO.ID=9971 -> anexo=154 -> inventario=23044
CORRESPO.ID=9972 -> anexo=155 -> inventario=23045
```

Validaciones:

- IDs unicos reservados por worker.
- Sin `deadlock`.
- Sin duplicados.
- Sin rollback.
- Sin HTTP 500.
- `seedFields=0`, `providerFields=16`, `effectiveFields=16` en las iteraciones.

## E2E ProviderSpecificExternalStrategy ESAL

Comando:

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:auto -- --target almacenamiento --input-file Tools/e2e-agent/fixtures/scrum-282-storage-radicacion-provider-specific-external.inputs.json --fixture smallPdf --allow-mutations
```

Resultado:

- Summary: `Tools/e2e-agent/reports/api-e2e-auto-20260617T150921Z-almacenamiento/api-e2e-auto-20260617T150921Z.summary.json`.
- Estado del agente: `needs_input` solo por limpieza temporal posterior.
- `failures=0`.
- `missingInputs=0`.
- `ProviderSpecificExternalStrategy`: `strategyName=provider_specific_external`.
- Fuente: `sourceName=expediente_archivo`.
- Expediente resuelto: `idExpediente=557`.
- `fieldsResolved=15`, `providerFields=13`, `effectiveFields=13`.

Persistencia real:

```text
ESAL.ID=5236
ESAL.ENLASE=S002189729
ESAL.EXPEDIENTE=510812
ESAL.ID_EXPEDIENTE=557
ESAL.ID_TIPO_EXPEDIENTE=9
ESAL.ID_TIPO_UNIDAD_DOCUMENTAL=1
ESAL.ID_AREA=49
ESAL.ID_SERIE=5
ESAL.ID_SUB_SERIE=9
ESAL.ID_TIPODOCUMENTO=43
ESAL.ID_CLASE_DOCUMENTO=10
registro_producion_documental.ID_REGISTRO_PRODUCION_DOCUMENTAL=23052
ra_anexos_respuesta: no rows
```

`ra_anexos_respuesta` queda sin filas porque esta semilla no envia `StorageAnexoRespuesta.IdRespuestaRadicado`.

### Reejecucion ESAL vigente

Se repitio la prueba para gabinete `ESAL` despues del refinamiento documental y de estrategia externa.

Resultado:

- Summary: `Tools/e2e-agent/reports/api-e2e-auto-20260617T152840Z-almacenamiento/api-e2e-auto-20260617T152840Z.summary.json`.
- `failures=0`.
- `missingInputs=0`.
- `strategyName=provider_specific_external`.
- `sourceName=expediente_archivo`.
- `idExpediente=557`.

Persistencia real:

```text
ESAL.ID=5237
ESAL.ENLASE=S002189729
ESAL.EXPEDIENTE=510812
ESAL.ID_EXPEDIENTE=557
ESAL.ID_TIPO_EXPEDIENTE=9
ESAL.ID_TIPO_UNIDAD_DOCUMENTAL=1
ESAL.ID_AREA=49
ESAL.ID_SERIE=5
ESAL.ID_SUB_SERIE=9
ESAL.ID_TIPODOCUMENTO=43
ESAL.ID_CLASE_DOCUMENTO=10
registro_producion_documental.ID_REGISTRO_PRODUCION_DOCUMENTAL=23055
registro_producion_documental.RADICADO_DOCUMENTO=S002189729
registro_producion_documental.EXPEDIENTE_ARCHIVO_ID_EXPEDIENTE=557
ra_anexos_respuesta: no rows
```

## E2E Radicado-Only Sin IdRespuestaRadicado

Comando:

```powershell
npm.cmd --prefix Tools/e2e-agent run flow:auto -- --target almacenamiento --input-file Tools/e2e-agent/fixtures/scrum-282-storage-radicacion-provider-radicado-only.inputs.json --fixture smallPdf --allow-mutations
```

Resultado:

- Summary: `Tools/e2e-agent/reports/api-e2e-auto-20260617T152318Z-almacenamiento/api-e2e-auto-20260617T152318Z.summary.json`.
- Estado del agente: `needs_input` solo por limpieza temporal posterior.
- `failures=0`.
- `missingInputs=0`.
- Sin `StorageAnexoRespuesta.IdRespuestaRadicado`.
- Sin `Expediente.IdExpediente` en semilla.
- `CamposIndexacion=[]`.
- Estrategia: `strategyName=internal_radicado_plantilla`.
- Fuente: `sourceName=expediente_archivo`.
- Expediente inferido por provider: `idExpediente=575`.
- `fieldsResolved=17`, `providerFields=15`, `effectiveFields=15`.
- Almacenamiento completado: `idAlmacen=16183`, `idRegistroProduccion=23053`, `idIndiceElectronico=4855`, `anexoRelationCreated=False`.

Persistencia real:

```text
CONTABIL.ID=16183
CONTABIL.NUMERORADICA=2600466700019
CONTABIL.ENLASE=2600466700019
CONTABIL.EXPEDIENTE=EGRESOS 2026 ABRIL
CONTABIL.ID_EXPEDIENTE=575
CONTABIL.ID_TIPO_EXPEDIENTE=6
CONTABIL.ID_TIPO_UNIDAD_DOCUMENTAL=1
CONTABIL.ID_AREA=49
CONTABIL.ID_SERIE=5
CONTABIL.ID_SUB_SERIE=9
CONTABIL.ID_TIPODOCUMENTO=43
CONTABIL.TIPODOCUMENTO=Comprobante De Egreso
CONTABIL.ID_CLASE_DOCUMENTO=10
registro_producion_documental.ID_REGISTRO_PRODUCION_DOCUMENTAL=23053
registro_producion_documental.ID_DOCUMENTO_DOCUARCHI_ALMACEN=16183
registro_producion_documental.NOMBRE_GABINETE=CONTABIL
registro_producion_documental.RADICADO_DOCUMENTO=2600466700019
registro_producion_documental.EXPEDIENTE_ARCHIVO_ID_EXPEDIENTE=575
registro_producion_documental.EXPEDIENTE=EGRESOS 2026 ABRIL
ra_anexos_respuesta: no rows
```

Esta prueba valida que la ausencia de `StorageAnexoRespuesta.IdRespuestaRadicado` no impide ubicar expediente. El proveedor infiere el expediente desde el radicado interno; la semilla conserva solo `Expediente.IdClaseDocumento` como dato minimo requerido por reglas de expediente cuando no existe ese campo en la fuente RADICACION disponible.

## E2E CORRESPO Reejecucion Vigente

Se repitio el flujo principal con gabinete `CORRESPO` para confirmar el caso con anexo de respuesta.

Resultado:

- Summary: `Tools/e2e-agent/reports/api-e2e-auto-20260617T152840Z-almacenamiento/api-e2e-auto-20260617T152840Z.summary.json`.
- `failures=0`.
- `missingInputs=0`.
- `strategyName=internal_radicado_plantilla`.
- `sourceName=expediente_archivo`.
- `idExpediente=576`.
- `fieldsResolved=18`.
- `providerFields=16`.
- `effectiveFields=16`.

Persistencia real:

```text
CORRESPO.ID=9979
CORRESPO.NUMERORADICA=2600466700021
CORRESPO.ENLASE=2600466700021
CORRESPO.ASUNTO=TR
CORRESPO.DESCRIPCIONDOCU=TUTELAS
CORRESPO.DESTINATARIO=Carolina Cruz Villareal Nuñes
CORRESPO.REMITENTE=EMSA
CORRESPO.EXPEDIENTE=TUTELA-2026-06-17
CORRESPO.ID_EXPEDIENTE=576
CORRESPO.ID_TIPO_EXPEDIENTE=6
CORRESPO.ID_TIPO_UNIDAD_DOCUMENTAL=1
CORRESPO.ID_AREA=45
CORRESPO.ID_SERIE=11
CORRESPO.ID_SUB_SERIE=0
CORRESPO.ID_TIPODOCUMENTO=43
CORRESPO.TIPODOCUMENTO=Comprobante De Egreso
CORRESPO.ID_CLASE_DOCUMENTO=10
registro_producion_documental.ID_REGISTRO_PRODUCION_DOCUMENTAL=23054
registro_producion_documental.RADICADO_DOCUMENTO=2600466700021
registro_producion_documental.EXPEDIENTE_ARCHIVO_ID_EXPEDIENTE=576
ra_anexos_respuesta.id_anexo_respuesta=162
ra_anexos_respuesta.ra_respuesta_radicado_ID_RESPUESTA_RADICADO=672
ra_anexos_respuesta.id_imagen_gabinete=9979
```

## Nota De Validacion Final

Se intento repetir las pruebas unitarias enfocadas despues del ajuste final, pero la API local activa (`DocuArchi.Api`, PID 29892) mantuvo bloqueado `DocuArchi.Api\bin\Debug\net10.0\MiApp.Services.dll`. La solicitud para detener ese proceso fue rechazada, por lo que no se recompilo el set final en esta pasada. La E2E radicado-only si se ejecuto contra la API local activa y dejo evidencia real en BD.
