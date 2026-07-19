# Pruebas

## Build Focal

Comando:

```powershell
dotnet build D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\MiApp.Services.csproj --no-restore
```

Resultado:

```text
0 Errores
168 Advertencia(s) existentes del proyecto
```

## E2E Real Obligatorio

Comando ejecutado con API real levantada en `http://localhost:5000`:

```powershell
$env:RUN_GESTION_RESPUESTA_ANEXO_LIVE_E2E='1'
npm.cmd --prefix Tools/e2e-agent test -- test/gestionRespuestaAnexoCorrespo.live.e2e.test.js
```

Fixture:

```text
Tools/e2e-agent/fixtures/gestion-respuesta-anexo-correspo-2600466700021.inputs.json
```

Resultado:

```text
PASS Gestion Respuesta E2E live adjunta anexo CORRESPO sin Expediente en payload front
tests 1 pass 1 fail 0
report status = passed
plannedSteps = 6
executedSteps = 6
failures = 0
warnings = 0
```

Reportes:

```text
JSON: Tools/e2e-agent/reports/api-e2e-auto-20260719T043054Z-almacenamiento/api-e2e-auto-20260719T043054Z.summary.json
HTML: Tools/e2e-agent/reports/api-e2e-auto-20260719T043054Z-almacenamiento/api-e2e-auto-20260719T043054Z.report.html
```

Pasos HTTP ejecutados:

```text
POST   /api/gestor-documental/almacenamiento/upload-temporal/init                                   200 passed
PUT    /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/chunk/0 200 passed
GET    /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/status  200 passed
POST   /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}/complete 200 passed
POST   /api/gestor-documental/almacenamiento                                                        200 passed
DELETE /api/gestor-documental/almacenamiento/upload-temporal/{rutaTemporalId}/{archivoTemporalId}       400 business_or_validation no bloqueante
```

El `DELETE` final retorno 400 porque el archivo temporal ya habia sido consumido por el paso de almacenamiento; el reporte global queda `passed` porque el objetivo funcional del flujo ya habia cerrado con HTTP 200.

Validaciones negativas:

```text
No aparece EXP_CLASE_REQUIRED
No aparece STO-VAL-DOCUMENTOS-REQUIRED
No aparece IdClaseDocumento requerido cuando se informa IdExpediente
```

Evidencia backend del fallback:

```text
CabinetIndex IdClaseDocumento fallback aplicado requestId=documental-93a96ef2-28b0-426e-a977-8b0f449d8e38-usr_141_0034ec4f4e71456b8ce230f123f7b2ae usuarioId=141 fase=CabinetIndex stage=usecase.cabinetIndexResolvedExpedienteFallback durationMs=0 provider=RadicacionCabinetIndexProvider nombreGabinete=CORRESPO idExpediente=576 idClaseDocumento=70 source=StorageTrd.IdTipoDocumento metaStatus=fallback errorCode=(null)
```
