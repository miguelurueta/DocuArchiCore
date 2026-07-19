# Pruebas

## dotnet build

Comando ejecutado:

```powershell
dotnet build D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\MiApp.Services.csproj --no-restore
```

Resultado:

```text
PASS
0 errores
168 advertencias existentes del proyecto
```

## dotnet test

No se encontro proyecto `.NET test` dedicado para `MiApp.Services` en la busqueda local. La validacion focal disponible fue build de `MiApp.Services` y E2E real con API levantada.

## E2E

Comando ejecutado:

```powershell
$env:RUN_GESTION_RESPUESTA_ANEXO_LIVE_E2E='1'
npm.cmd --prefix Tools/e2e-agent test -- test/gestionRespuestaAnexoCorrespo.live.e2e.test.js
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

## Evidencia

```text
JSON: Tools/e2e-agent/reports/api-e2e-auto-20260719T043054Z-almacenamiento/api-e2e-auto-20260719T043054Z.summary.json
HTML: Tools/e2e-agent/reports/api-e2e-auto-20260719T043054Z-almacenamiento/api-e2e-auto-20260719T043054Z.report.html
```

Pasos HTTP:

```text
POST   /api/gestor-documental/almacenamiento/upload-temporal/init         200 passed
PUT    /api/gestor-documental/almacenamiento/upload-temporal/.../chunk/0  200 passed
GET    /api/gestor-documental/almacenamiento/upload-temporal/.../status   200 passed
POST   /api/gestor-documental/almacenamiento/upload-temporal/.../complete 200 passed
POST   /api/gestor-documental/almacenamiento                              200 passed
DELETE /api/gestor-documental/almacenamiento/upload-temporal/...          400 business_or_validation no bloqueante
```

El `DELETE` final fue no bloqueante porque el temporal ya habia sido consumido por almacenamiento.

Validacion negativa:

```text
No aparece EXP_CLASE_REQUIRED
No aparece STO-VAL-DOCUMENTOS-REQUIRED
No aparece IdClaseDocumento requerido cuando se informa IdExpediente
```
