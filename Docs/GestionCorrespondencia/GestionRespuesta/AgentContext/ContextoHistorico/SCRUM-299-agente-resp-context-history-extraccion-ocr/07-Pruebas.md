# Pruebas

## Builds Ejecutados

```powershell
dotnet build D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.DTOs\MiApp.DTOs.csproj --no-restore /p:UseSharedCompilation=false
dotnet build D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Models\MiApp.Models.csproj --no-restore /p:UseSharedCompilation=false
dotnet build D:\imagenesda\GestorDocumental\DocuArchiCore\MiApp.Services\MiApp.Services.csproj --no-restore /p:UseSharedCompilation=false
dotnet build D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\DocuArchi.Api.csproj --no-restore /p:UseSharedCompilation=false /p:OutputPath=C:\Users\maum_\source\repos\_build\scrum299\DocuArchi.Api\bin\
```

Resultado: PASS, 0 errores.

Nota operativa: `DocuArchi.Api` estaba ejecutandose localmente con PID 31812 y bloqueaba `bin\Debug\net10.0`; por eso se valido API con `OutputPath` aislado.

## Tests Focalizados

```powershell
dotnet test D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "RespuestaHistoricalDocumentExtractionServiceTests|RespuestaHistoricalContextDependencyInjectionTests" /p:UseSharedCompilation=false /p:OutputPath=C:\Users\maum_\source\repos\_build\scrum299\tests\bin\
```

Resultado: PASS, 9/9.

## Casos Cubiertos

- Flujo previo de imagen con `includeOcr=false` conserva `pending_ocr`.
- Flujo OCR con `includeOcr=true` y motor deshabilitado deja `pending_ocr` con `CTX_HIST_OCR_DISABLED`.
- Flujo OCR PDF con `ocrProvider=OcrMyPdfLocal` y binario no disponible retorna `CTX_HIST_OCR_PDF_ENGINE_NOT_FOUND`.
- No se insertan fragmentos cuando OCR no produce texto usable.
- Se actualiza metadata del documento con proveedor OCR.
- Se insertan eventos OCR de inicio y cierre operativo.
- DI registra `IRespuestaHistoricalOcrEngine` como `TesseractRespuestaHistoricalOcrEngine`.

## E2E Real

La E2E real live del pipeline completo debe ejecutarse contra API real, login real, JWT real y permiso real `gcor.ctxhist.index.operar`.

Base usada en SCRUM-298 y requerida para SCRUM-299:

```powershell
$env:RUN_SCRUM293_LIVE_E2E='1'
$env:E2E_DEFAULT_ALIAS='DA'
$env:SCRUM293_FROM_ID='1'
$env:SCRUM293_TO_ID='14'
$env:SCRUM293_REINDEX_ID='14'
$env:SCRUM293_DOC_EXTRACTION_ID='615'
$env:SCRUM293_REQUIRED_PERMISSION='gcor.ctxhist.index.operar'
node .\test\scrum293ContextHistoryFullPipeline.live.e2e.test.js
```

Para validar OCR real en imagenes con Tesseract instalado, agregar:

```powershell
$env:SCRUM293_INCLUDE_OCR='1'
$env:SCRUM293_OCR_PROVIDER='TesseractLocal'
```

Para validar OCR real en PDF escaneado con OCRmyPDF/Tesseract/Ghostscript instalado, agregar:

```powershell
$env:SCRUM293_INCLUDE_OCR='1'
$env:SCRUM293_OCR_PROVIDER='OcrMyPdfLocal'
$env:SCRUM293_EXPECT_PENDING_OCR='0'
```

La prueba live fue endurecida para exigir `ocrReady > 0` cuando `SCRUM293_INCLUDE_OCR=1` y `SCRUM293_EXPECT_PENDING_OCR=0`; no basta con intentar OCR.

## E2E Real SCRUM-299 Con Id 615

Comando ejecutado contra instancia paralela del build SCRUM-299 en `http://localhost:5102`:

```powershell
$env:RUN_SCRUM293_LIVE_E2E='1'
$env:E2E_DEFAULT_ALIAS='DA'
$env:E2E_BASE_URL='http://localhost:5102'
$env:SCRUM293_FROM_ID='1'
$env:SCRUM293_TO_ID='14'
$env:SCRUM293_REINDEX_ID='14'
$env:SCRUM293_DOC_EXTRACTION_ID='615'
$env:SCRUM293_REQUIRED_PERMISSION='gcor.ctxhist.index.operar'
$env:SCRUM293_EXPECT_PENDING_OCR='0'
$env:SCRUM293_INCLUDE_OCR='1'
$env:SCRUM293_OCR_PROVIDER='OcrMyPdfLocal'
npm.cmd --prefix D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Tools\e2e-agent test -- test\scrum293ContextHistoryIndexacion.live.e2e.test.js
```

Resultado final: PASS, 1/1.

Evidencia del response real de `extraer-documentos` para `idRespuestaRadicado=615`:

- `processed=1` para la validacion puntual OCR real del documento pendiente.
- `ready=1`.
- `pendingOcr=0`.
- `unsupported=0`.
- `failed=0`.
- `skipped=0`.
- `fragmentCount=1`.
- `ocrProcessed=1`.
- `ocrReady=1`.
- `ocrPending=0`.
- `ocrFailed=0`.

Documento OCR intentado:

- `stableSourceId=historico:principal:615:CORRESPO:9706`.
- `status=ready`.
- `errorCode=null`.
- `ocrAttempted=true`.
- `ocrProvider=OcrMyPdfLocal`.
- `fragmentCount=1`.

Hallazgos durante la validacion:

- `--redo-ocr` con `--deskew` falla en OCRmyPDF 17.7.0 por incompatibilidad de argumentos.
- `--redo-ocr` sin `--deskew` ejecuta OCR, pero el texto resultante de `CORRESPO:9706` siguio cayendo en la regla de calidad textual del servicio.
- La configuracion final para PDF escaneado/capa corrupta usa `--force-ocr`; con esto `CORRESPO:9706` queda `ready` y genera fragmento real.

Con OCRmyPDF, Ghostscript y Tesseract instalados, el resultado esperado para PDF escaneado con texto recuperable es `ready`; si el PDF no produce texto util o falla el motor, debe quedar `pending_ocr` con codigo operativo, sin fragmentos corruptos.

## Evidencia Tecnica Adicional

En una corrida con OCR habilitado y Tesseract local real, `document_context_id=4` (`historico:principal:615:CORRESPO:9706`) ejecuto el motor pero quedo `pending_ocr` con `CTX_HIST_OCR_FAILED`. La causa tecnica fue que el motor invocaba Tesseract directamente sobre un PDF escaneado; Tesseract procesa imagenes, pero no debe recibir PDF sin capa previa de rasterizacion/OCR PDF.

Correccion aplicada en SCRUM-299:

- `TesseractLocal` queda para imagenes.
- `OcrMyPdfLocal` queda para PDF escaneado.
- `ocrProvider` del request administrativo se propaga hasta `RespuestaHistoricalOcrRequest`.
- Si falta `ocrmypdf`, el error controlado es `CTX_HIST_OCR_PDF_ENGINE_NOT_FOUND`.

Validacion local de herramientas:

```powershell
where.exe ocrmypdf
gswin64c --version
where.exe tesseract
```

Resultado observado en este host despues de instalacion:

- `ocrmypdf`: `17.7.0`.
- `gswin64c`: `10.07.1`.
- Tesseract: disponible en `C:\Program Files\Tesseract-OCR\tesseract.exe`.
- Idiomas Tesseract: `eng`, `osd`, `spa`.

El servicio queda configurado con rutas absolutas en `appsettings.json` y `appsettings.Development.json`, por lo que no depende del PATH global del proceso.
