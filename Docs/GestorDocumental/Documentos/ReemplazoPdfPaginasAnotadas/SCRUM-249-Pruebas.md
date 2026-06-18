# SCRUM-249 Pruebas

## Ejecutadas

```powershell
dotnet build ..\MiApp.Services\MiApp.Services.csproj --no-restore
dotnet build ..\DocuArchi.Api\DocuArchi.Api.csproj --no-restore
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "PdfPageReplacementServiceTests|ReemplazoPdfControllerTests" --no-restore
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "StorageLargeUploadServiceTests|StorageUploadCleanupServiceTests" --no-restore
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "ReemplazoPaginasPdfAnotadasServiceSourceValidationTests"
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --filter "StorageDocumentReplacementServiceTests|ReemplazoPdfServiceTests|ReemplazoPaginasPdfAnotadasServiceSourceValidationTests|ReplacementBackupPathBuilderTests"
```

Resultado focal final actualizado: 41 pruebas pasaron, 0 fallaron, 0 omitidas.

## Cobertura agregada

- Controller: success, alias faltante, usuario invalido y falla de servicio para `paginas-anotadas`.
- PDF service: reemplazo de una pagina, multiples paginas, pagina fuera de rango, duplicados, PDF temporal multipagina, PDF temporal corrupto, portrait/landscape, preservacion de tamaño/orientacion original de paginas reemplazadas y PDF original protegido con password.
- SCRUM-285: preservacion de `MediaBox`, `CropBox`, `GetRotation()` y `GetPageSizeWithRotation()`; casos `rotation=90`, `rotation=270`; reemplazo multipagina con orientaciones distintas.
- PDF protegido: valida que sin password falla, con password procesa, y la salida queda cifrada y legible solo con la clave suministrada.
- Contrato: el request multipagina debe enviar `RutaTemporalId` por item de `Paginas`; el campo raiz queda como fallback compatible.
- Temporales: valida borrado de sesiones completadas consumidas y limpieza TTL limitada a `usr_*`/`replacement-prepared`, conservando `replacement-versions`.
- Anti-desfase: valida rechazo por hash de documento desfasado, rechazo por geometria de pagina desfasada y aceptacion cuando hash, geometria y fingerprint coinciden. La auditoria guarda solo flags derivados.
- Seguridad/QT de paginas anotadas: valida traversal en ruta temporal, extension no PDF en archivo temporal, gabinete con patron de inyeccion que no resuelve el documento valido, duplicados y contenido tipo imagen.
- Regresion reemplazo completo: valida que el endpoint/servicio de reemplazo completo siga reemplazando, respaldando y auditando usando el ejecutor compartido.

Resultado anti-desfase focal:

```text
3 passed, 0 failed, 0 skipped
```

Resultado refactor nucleo compartido:

```text
41 passed, 0 failed, 0 skipped
```

## E2E

El E2E real fue ejecutado con `Tools/e2e-agent` usando un runner controlado para SCRUM-249. No se uso `flow:auto` porque el plan generico tambien incluye el endpoint de reemplazo de documento completo (`POST /reemplazopdf`) y no permite aislar solo `paginas-anotadas`.

Comando ejecutado:

```powershell
node .tmp/scrum249-reemplazo-paginas.js --config config.local.json --nombreGabinete Contabil --idDocumento 16170 --pages 2-14 --allow-mutations
```

Resultado:

- API objetivo: `https://localhost:7101`.
- Documento: `Contabil / 16170`.
- Paginas reemplazadas: `2-14`.
- Endpoint final: `POST /api/gestor-documental/documentos/reemplazopdf/paginas-anotadas`.
- Response: `success=true`, `message=OK`.
- `requestId`: `d894f21f64954fc5b47dafbdfb977f3f`.
- Evidencia JSON: `Tools/e2e-agent/reports/api-e2e-scrum-249-20260603T142557Z-reemplazopdf/api-e2e-scrum-249.summary.json`.
- Evidencia HTML: `Tools/e2e-agent/reports/api-e2e-scrum-249-20260603T142557Z-reemplazopdf/api-e2e-scrum-249.report.html`.
- Copia documentada JSON: `Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/evidencias/api-e2e-scrum-249-20260603T142557Z.summary.json`.
- Copia documentada HTML: `Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/evidencias/api-e2e-scrum-249-20260603T142557Z.report.html`.
- Verificacion `logdocuarchi`: registro `Id_log_docuarchi=53421`, `MODULO_REGISTRO=DOCUARCHI`, `desc_op=AGREGA GRAFO PDF`, `CAMPOS` contiene el `requestId`.

Detalle completo: `SCRUM-249-Evidencia-E2E.md`.

### E2E negativos reales

Se ejecuto el runner especifico de SCRUM-249, aislando `POST /paginas-anotadas` y evitando el flujo generico que tambien puede tocar `POST /reemplazopdf` completo.

Duplicados:

```powershell
node .tmp\scrum249-reemplazo-paginas.js --config config.local.json --nombreGabinete Contabil --idDocumento 16170 --pages 1,1 --allow-mutations --expect-validation --expectedField pageNumber
```

Resultado: `PASS`, `success=false`, `Field=pageNumber`, mensaje `PageNumber duplicado: 1`.

Evidencias:

- `Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/evidencias/api-e2e-scrum-249-20260603T181556Z-negative-duplicate-pages.summary.json`
- `Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/evidencias/api-e2e-scrum-249-20260603T181556Z-negative-duplicate-pages.report.html`

ContentType no PDF:

```powershell
node .tmp\scrum249-reemplazo-paginas.js --config config.local.json --nombreGabinete Contabil --idDocumento 16170 --pages 1 --allow-mutations --expect-validation --expectedField contentType --overrideContentType image/png
```

Resultado: `PASS`, `success=false`, `Field=contentType`, mensaje `ContentType debe ser application/pdf`.

Evidencias:

- `Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/evidencias/api-e2e-scrum-249-20260603T181840Z-negative-content-type.summary.json`
- `Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/evidencias/api-e2e-scrum-249-20260603T181840Z-negative-content-type.report.html`

Pagina fuera de rango:

```powershell
node .tmp\scrum249-reemplazo-paginas.js --config config.local.json --nombreGabinete Contabil --idDocumento 16170 --pages 999 --allow-mutations --expect-validation --expectedField storage
```

Resultado: `PASS`, `success=false`, mensaje `PageNumber fuera de rango: 999`.

Evidencias:

- `Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/evidencias/api-e2e-scrum-249-20260603T181930Z-negative-page-out-of-range.summary.json`
- `Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/evidencias/api-e2e-scrum-249-20260603T181930Z-negative-page-out-of-range.report.html`

Documento firmado:

No se ejecuto con mutaciones porque no hay fixture E2E controlado de documento firmado para `paginas-anotadas`. El bloqueo esta cubierto por unit test de servicio y queda pendiente crear fixture firmado no productivo para E2E real.

### E2E negativo PDF con contrasena

Comando ejecutado:

```powershell
node .tmp/scrum249-reemplazo-paginas.js --config config.local.json --nombreGabinete Contabil --idDocumento 16171 --pages 1 --allow-mutations
```

Resultado:

- Documento: `Contabil / 16171`.
- Condicion: PDF original protegido con contrasena.
- Upload temporal de la pagina anotada: exitoso.
- Endpoint final: `POST /api/gestor-documental/documentos/reemplazopdf/paginas-anotadas`.
- HTTP: `400`.
- `success=false`.
- `meta.Status=validation`.
- Error: `Bad user password. Password is not provided or wrong password provided...`.
- Evidencia JSON: `Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/evidencias/api-e2e-scrum-249-20260603T145744Z-password.summary.json`.
- Evidencia HTML: `Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/evidencias/api-e2e-scrum-249-20260603T145744Z-password.report.html`.

Nota: esta evidencia fue ejecutada antes de agregar `OriginalPdfPassword` al contrato y confirma el bloqueo original. Despues del cambio, el backend retorna un error funcional sobre `originalPdfPassword` cuando falta o es invalida, y procesa el PDF protegido cuando llega una clave valida.

### E2E positivo PDF con contrasena

Comando ejecutado:

```powershell
node .tmp/scrum249-reemplazo-paginas.js --config config.local.json --nombreGabinete Contabil --idDocumento 16171 --pages 1 --allow-mutations --originalPdfPassword <clave-suministrada-por-usuario>
```

El valor real de la clave no se documenta.

Resultado:

- Documento: `Contabil / 16171`.
- Condicion: PDF original protegido con contrasena.
- Upload temporal de la pagina anotada: exitoso.
- Endpoint final: `POST /api/gestor-documental/documentos/reemplazopdf/paginas-anotadas`.
- HTTP: `200`.
- `success=true`.
- `requestId=404ef66fb4de42ae9141e782532dc224`.
- Verificacion `logdocuarchi`: registro `Id_log_docuarchi=53427`, `MODULO_REGISTRO=DOCUARCHI`, `desc_op=AGREGA GRAFO PDF`, `CAMPOS` contiene el `requestId`.
- Evidencia JSON: `Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/evidencias/api-e2e-scrum-249-20260603T153235Z-password-success.summary.json`.
- Evidencia HTML: `Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/evidencias/api-e2e-scrum-249-20260603T153235Z-password-success.report.html`.

Nota de correccion posterior: despues de esta evidencia se ajusto `PdfPageReplacementService` para re-cifrar el PDF preparado/final cuando llega `OriginalPdfPassword` y para conservar el tamaño/orientacion original de las paginas reemplazadas. La validacion focal actual cubre ambos puntos. Una nueva evidencia E2E sobre un PDF originalmente protegido requiere restaurar el fixture protegido o usar otro documento protegido, porque el documento usado en la corrida anterior ya fue mutado por la prueba positiva.

### E2E negativo documento 16172 requiere contrasena

Comando ejecutado:

```powershell
node .tmp/scrum249-reemplazo-paginas.js --config config.local.json --nombreGabinete Contabil --idDocumento 16172 --pages 1 --allow-mutations
```

Resultado:

- Documento: `Contabil / 16172`.
- Upload temporal de la pagina anotada: exitoso.
- Endpoint final: `POST /api/gestor-documental/documentos/reemplazopdf/paginas-anotadas`.
- HTTP: `400`.
- `success=false`.
- `meta.Status=validation`.
- Error funcional: `Field=originalPdfPassword`.
- Mensaje: `El PDF original requiere contrasena o la contrasena suministrada es invalida`.
- Evidencia JSON: `Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/evidencias/api-e2e-scrum-249-20260603T155849Z-16172-password-required.summary.json`.
- Evidencia HTML: `Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/evidencias/api-e2e-scrum-249-20260603T155849Z-16172-password-required.report.html`.

### E2E positivo documento 16172 con contrasena

Comando ejecutado:

```powershell
node .tmp/scrum249-reemplazo-paginas.js --config config.local.json --nombreGabinete Contabil --idDocumento 16172 --pages 1 --allow-mutations --originalPdfPassword <clave-suministrada-por-usuario>
```

El valor real de la clave no se documenta.

Resultado:

- Documento: `Contabil / 16172`.
- Upload temporal de la pagina anotada: exitoso.
- Endpoint final: `POST /api/gestor-documental/documentos/reemplazopdf/paginas-anotadas`.
- HTTP: `200`.
- `success=true`.
- `requestId=e0da6719797848a082df4c4600f740b8`.
- `paginasReemplazadas=[1]`.
- Verificacion `logdocuarchi`: registro `Id_log_docuarchi=53465`, `MODULO_REGISTRO=DOCUARCHI`, `desc_op=AGREGA GRAFO PDF`, `CAMPOS` contiene el `requestId`.
- Evidencia JSON: `Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/evidencias/api-e2e-scrum-249-20260603T160230Z-16172-password-success.summary.json`.
- Evidencia HTML: `Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/evidencias/api-e2e-scrum-249-20260603T160230Z-16172-password-success.report.html`.

### E2E positivo documento 16172 con contrasena - reejecucion

Resultado:

- Documento: `Contabil / 16172`.
- Endpoint final: `POST /api/gestor-documental/documentos/reemplazopdf/paginas-anotadas`.
- HTTP: `200`.
- `success=true`.
- `requestId=d7e1d154c38b4c50826739cf577ef8c9`.
- `paginasReemplazadas=[1]`.
- Verificacion `logdocuarchi`: registro `Id_log_docuarchi=53470`, `MODULO_REGISTRO=DOCUARCHI`, `desc_op=AGREGA GRAFO PDF`, `CAMPOS` contiene el `requestId`.
- Evidencia JSON: `Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/evidencias/api-e2e-scrum-249-20260603T162848Z-16172-password-success.summary.json`.
- Evidencia HTML: `Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/evidencias/api-e2e-scrum-249-20260603T162848Z-16172-password-success.report.html`.

### E2E positivo documento 16173 con contrasena

Resultado:

- Documento: `Contabil / 16173`.
- Endpoint final: `POST /api/gestor-documental/documentos/reemplazopdf/paginas-anotadas`.
- HTTP: `200`.
- `success=true`.
- `requestId=02c125cae76d44e7ac999de1636f4b0f`.
- `paginasReemplazadas=[1]`.
- Verificacion `logdocuarchi`: registro `Id_log_docuarchi=53474`, `MODULO_REGISTRO=DOCUARCHI`, `desc_op=AGREGA GRAFO PDF`, `CAMPOS` contiene el `requestId`.
- Evidencia JSON: `Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/evidencias/api-e2e-scrum-249-20260603T163342Z-16173-password-success.summary.json`.
- Evidencia HTML: `Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/evidencias/api-e2e-scrum-249-20260603T163342Z-16173-password-success.report.html`.

### E2E concurrencia

Comando ejecutado:

```powershell
node .tmp/scrum249-concurrency.js
```

Resultado:

- Escenario mismo documento: dos requests paralelos a `Contabil / 16173`, pagina `1`.
- Un request paso: `requestId=3bb35e04b91d436b829b1634d2eb4dfc`, `Id_log_docuarchi=53491`.
- Un request fallo con `400`, porque el path de respaldo ya existia dentro de `replacement-versions/Contabil/16173/20260603164006/`.
- Escenario documentos distintos: `Contabil / 16172` y `Contabil / 16173` en paralelo.
- Ambos requests pasaron: `requestId=83cca862ea504b21b8119ad5e535bf2d`, `Id_log_docuarchi=53492`; `requestId=138c9223e027420293215218cce88eb2`, `Id_log_docuarchi=53493`.

Conclusion:

- La concurrencia entre documentos distintos funciona.
- La corrida inicial expuso que la concurrencia/back-to-back sobre el mismo documento podia colisionar por ruta de respaldo con timestamp de segundos.
- La correccion implementada usa `replacement-versions/{gabinete}/{idDocumento}/{yyyyMMddHHmmssfff}/{requestId}/{archivo}`.

Evidencia JSON: `Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/evidencias/api-e2e-scrum-249-20260603T164007Z-concurrency.summary.json`.

### E2E concurrencia post-correccion

Comando ejecutado:

```powershell
node .tmp/scrum249-concurrency.js
```

Resultado:

- Escenario mismo documento: dos requests paralelos a `Contabil / 16173`, pagina `1`, ambos pasaron.
- Request `cace67d03036439798687ac2b4017a75`: `Id_log_docuarchi=53502`, `rutaRespaldo` contiene el `requestId`.
- Request `388058ad80354bb981a96a824b8f2fcf`: `Id_log_docuarchi=53503`, `rutaRespaldo` contiene el `requestId`.
- Escenario documentos distintos: `Contabil / 16172` y `Contabil / 16173` en paralelo, ambos pasaron.
- Request `bc5743a776a443cf96c81033851b55e7`: `Id_log_docuarchi=53504`, `rutaRespaldo` contiene el `requestId`.
- Request `3d916d57b6734e50b620ced36c4d3190`: `Id_log_docuarchi=53505`, `rutaRespaldo` contiene el `requestId`.

Evidencia JSON: `Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/evidencias/api-e2e-scrum-249-20260603T165900Z-concurrency-fixed.summary.json`.

Verificacion `logdocuarchi`: `Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/evidencias/api-e2e-scrum-249-20260603T165900Z-concurrency-fixed-logdocuarchi.json`.

### Pruebas limpieza temporal

Resultado focal: `StorageLargeUploadServiceTests|StorageUploadCleanupServiceTests` paso 10/10.

- `DeleteCompletedAsync_ShouldRemoveConsumedSession`: valida que una sesion `COMPLETED` consumida se elimina.
- `DeleteCompletedAsync_ShouldRejectIncompleteSession`: valida que no se elimina una sesion incompleta.
- `CleanupExpiredAsync_ShouldRemoveOnlyUploadSessionsAndPreparedPdfs`: valida que TTL elimina `usr_*` y `replacement-prepared` expirados, pero conserva `replacement-versions`.

### E2E limpieza temporal post-reemplazo

Comando ejecutado:

```powershell
node .tmp\scrum249-reemplazo-paginas.js --config config.local.json --nombreGabinete Contabil --idDocumento 16170 --pages 1 --allow-mutations
```

Resultado:

- Reemplazo real exitoso para `Contabil / 16170`, pagina `1`.
- `requestId=b500e1a000214955acd4105e197abd85`.
- La sesion temporal consumida `usr_141_3f195908303149549e22387727737c9c` no existe despues del reemplazo.
- El directorio `replacement-prepared/Contabil/16170/b500e1a000214955acd4105e197abd85` no existe despues del reemplazo.
- El respaldo `replacement-versions/Contabil/16170/20260603172647682/b500e1a000214955acd4105e197abd85/DIG00016170.PDF` existe despues del reemplazo.
- Al arrancar la API, `StorageUploadCleanupHostedService` ejecuto limpieza TTL inicial y removio 781 directorios expirados.

Evidencia JSON: `Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/evidencias/api-e2e-scrum-249-20260603T172646Z-cleanup.summary.json`.

Evidencia HTML: `Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/evidencias/api-e2e-scrum-249-20260603T172646Z-cleanup.report.html`.

Verificacion filesystem: `Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/evidencias/api-e2e-scrum-249-20260603T172646Z-cleanup-verification.json`.

### E2E positivo de cierre

Comando ejecutado:

```powershell
node .tmp\scrum249-reemplazo-paginas.js --config config.local.json --nombreGabinete Contabil --idDocumento 16170 --pages 1 --allow-mutations --motivo "SCRUM-249 E2E positivo cierre"
```

Resultado:

- Documento: `Contabil / 16170`.
- Paginas reemplazadas: `1`.
- Endpoint final: `POST /api/gestor-documental/documentos/reemplazopdf/paginas-anotadas`.
- HTTP: `200`.
- `success=true`.
- `requestId=7298ae8676d74a0995747cb9a4f0f8f6`.
- `rutaRespaldo` versionada con timestamp de milisegundos y `requestId`.
- Verificacion `logdocuarchi`: registro `Id_log_docuarchi=53507`, `MODULO_REGISTRO=DOCUARCHI`, `desc_op=AGREGA GRAFO PDF`, `CAMPOS` contiene el `requestId`.

Evidencias:

- `Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/evidencias/api-e2e-scrum-249-20260603T184411Z-positive-close.summary.json`
- `Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/evidencias/api-e2e-scrum-249-20260603T184411Z-positive-close.report.html`
- `Docs/GestorDocumental/Documentos/ReemplazoPdfPaginasAnotadas/evidencias/api-e2e-scrum-249-20260603T184411Z-positive-close-logdocuarchi.json`
