# Pruebas

## Ejecutadas

```powershell
dotnet build D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\DocuArchi.Api.csproj --no-restore
```

Resultado: PASS, 0 errores.

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-restore --filter "RespuestaHistoricalDocumentExtractionServiceTests|RespuestaHistoricalContextDependencyInjectionTests"
```

Resultado: PASS, 7/7.

## Casos Cubiertos

- TXT existente sigue generando `ready`.
- Imagen sigue en `pending_ocr`.
- Texto ilegible limpia fragmentos y queda `pending_ocr`.
- `.docx` minimo real genera `ready` y fragmentos.
- `.doc` sin LibreOffice queda `unsupported` con `CTX_HIST_DOC_LEGACY_DOC_CONVERTER_UNAVAILABLE`.
- DI registra extractor Office y conversor LibreOffice.

## E2E Real

La E2E live existente se ejecuto contra API real, login real, JWT real y permiso real `gcor.ctxhist.index.operar`, sin emulacion de permisos:

```powershell
$env:RUN_SCRUM293_LIVE_E2E='1'
$env:E2E_DEFAULT_ALIAS='DA'
$env:SCRUM293_FROM_ID='1'
$env:SCRUM293_TO_ID='14'
$env:SCRUM293_REINDEX_ID='14'
$env:SCRUM293_DOC_EXTRACTION_ID='573'
$env:SCRUM293_REQUIRED_PERMISSION='gcor.ctxhist.index.operar'
$env:SCRUM293_EXPECT_PENDING_OCR='0'
node .\test\scrum293ContextHistoryFullPipeline.live.e2e.test.js
```

Resultado: PASS, 1/1.

Estado real posterior de `id_respuesta_radicado=573`:

- `Documentos=5`.
- `DocumentosListos=4`.
- `DocumentosOmitidos=1`.
- `DocumentosPendientes=0`.
- `DocumentosFallidos=0`.
- `DocumentosPendientesOcr=0`.
- `Fragmentos=4`.
- `FragmentosPersistidos=4`.
- `DocumentosPorEstado`: `ready=4`, `skipped_duplicate=1`.

Este dataset valida extraccion documental real y persistencia de fragmentos. No valida OCR pendiente porque la seleccion real de `573` no contiene documentos que el pipeline haya clasificado como `pending_ocr`.

Para `.doc` legacy con LibreOffice:

```powershell
$env:RUN_LIBREOFFICE_DOC_CONVERSION_TESTS='1'
$env:LIBREOFFICE_EXECUTABLE_PATH='C:\Program Files\LibreOffice\program\soffice.exe'
```

No se ejecuta conversion `.doc` real si LibreOffice no esta instalado/configurado.
