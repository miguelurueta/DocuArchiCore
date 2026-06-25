# Pruebas Y Evidencia

## Comandos Ejecutados

Build:

```powershell
dotnet build "D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\DocuArchi.Api.csproj" --no-restore
```

Resultado:

```text
Compilacion correcta. 0 errores. 176 advertencias existentes.
```

Tests focales:

```powershell
dotnet test "D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj" --filter "RespuestaHistoricalDocumentExtractionServiceTests"
```

Resultado:

```text
Correctas! Superado: 4, Total: 4.
```

Cobertura focal agregada:

- Texto extraido con glyphs corruptos o area privada Unicode termina en `pending_ocr`.
- El error funcional queda como `CTX_HIST_DOC_LOW_TEXT_QUALITY`.
- No se insertan fragmentos nuevos para texto no usable.
- Si habia fragmentos previos del mismo `document_context_id`, se eliminan antes de persistir el estado no usable.

E2E simulado:

```powershell
node "D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Tools\e2e-agent\test\scrum293ContextHistoryIndexacion.e2e.test.js"
```

Resultado:

```text
pass 1, fail 0.
```

Este E2E simulado solo valida contrato rapido. La evidencia de aceptacion de SCRUM-297 es la corrida live contra API y BD reales.

## E2E Real

Archivo:

```text
Tools/e2e-agent/test/scrum293ContextHistoryIndexacion.live.e2e.test.js
Tools/e2e-agent/test/scrum293ContextHistoryFullPipeline.live.e2e.test.js
```

Comando:

```powershell
cd D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Tools\e2e-agent

$env:RUN_SCRUM293_LIVE_E2E='1'
$env:E2E_DEFAULT_ALIAS='DA'
$env:SCRUM293_FROM_ID='1'
$env:SCRUM293_TO_ID='14'
$env:SCRUM293_REINDEX_ID='14'
$env:SCRUM293_DOC_EXTRACTION_ID='615'
$env:SCRUM293_REQUIRED_PERMISSION='gcor.ctxhist.index.operar'

node .\test\scrum293ContextHistoryFullPipeline.live.e2e.test.js
```

Resultado real ejecutado:

```text
pass 1, fail 0.
La prueba exige fragmentosPersistidos > 0 cuando hay documentos ready.
La prueba exige pendingOcr > 0 para texto ilegible o digitalizado.
```

Evidencia adicional de `extraer-documentos` para `idRespuestaRadicado=615` contra API y BD reales:

```text
HTTP 200
success=true
requested=6
processed=5
ready=3
pendingOcr=1
unsupported=1
failed=0
skipped=1
fragmentCount=3
fragmentosPersistidos=3
warning=Documento duplicado omitido: CORRESPO:9739.
```

Estados observados:

- `ready`: documentos PDF extraidos y fragmentados.
- `pending_ocr`: PDF digitalizado o con texto extraido no usable por glyphs Unicode de area privada (`CTX_HIST_DOC_LOW_TEXT_QUALITY`).
- `unsupported`: documento `.docx`.
- `skipped_duplicate`: fuente duplicada por `gabinete + id_documento`.

La corrida confirma que los documentos seleccionados no quedaron en `pending`.
La corrida tambien confirma filas reales en `ra_context_history_document_fragment` mediante `GET /estado?idRespuestaRadicado=615&maxDocumentos=20`, campo `fragmentosPersistidos`.
La verificacion SQL confirma que `document_context_id=4` (`CORRESPO:9706`) queda `pending_ocr`, `fragment_count=0` y sin filas en `ra_context_history_document_fragment`.

La prueba live usa JWT real emitido por login. No se permite emulacion de permiso ni firma local de tokens.

Si el JWT no trae `perm=gcor.ctxhist.index.operar`, la prueba falla antes de ejecutar mutaciones. La correccion operativa es activar el permiso en base de datos/perfil y hacer login nuevo.

## E2E Real Caso 573

Comando ejecutado para una respuesta sin pendiente OCR:

```powershell
cd D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchiCore\Tools\e2e-agent

$env:RUN_SCRUM293_LIVE_E2E='1'
$env:E2E_DEFAULT_ALIAS='DA'
$env:SCRUM293_FROM_ID='573'
$env:SCRUM293_TO_ID='573'
$env:SCRUM293_REINDEX_ID='573'
$env:SCRUM293_DOC_EXTRACTION_ID='573'
$env:SCRUM293_REQUIRED_PERMISSION='gcor.ctxhist.index.operar'
$env:SCRUM293_EXPECT_PENDING_OCR='0'

node .\test\scrum293ContextHistoryFullPipeline.live.e2e.test.js
```

Resultado:

```text
pass 1, fail 0.
selected=5
processed=4
ready=3
pendingOcr=0
unsupported=1
failed=0
skipped=1
```

La variable `SCRUM293_EXPECT_PENDING_OCR=0` solo ajusta la expectativa del test para datasets que no producen OCR pendiente. No cambia el comportamiento de la API.

## Fases Del E2E Real

1. Login real.
2. Validacion de permiso `gcor.ctxhist.index.operar`.
3. `GET /estado`.
4. `POST /backfill` en dry-run por rango.
5. `POST /reindexar`.
6. `POST /reconciliar` dry-run.
7. `POST /reconciliar` efectivo.
8. `GET /estado` con rango.
9. `POST /extraer-documentos`.
10. `GET /estado` por respuesta.
11. `POST /reintentar-fallidos` de indexacion.
12. `POST /reintentar-fallidos` con `scope=document_extraction`.

El test falla si `extraer-documentos` deja documentos seleccionados en `pending`.
El test falla si hay documentos `ready` y no existen fragmentos persistidos en `ra_context_history_document_fragment`.
La evidencia SQL debe fallar operacionalmente si un documento `pending_ocr`, `unsupported` o `failed` conserva fragmentos persistidos.

## Riesgos Residuales

- Si los documentos fisicos no existen en ruta de almacenamiento, el estado terminal sera `failed`.
- Si el documento es imagen, el estado terminal sera `pending_ocr`; OCR no hace parte de SCRUM-297.
- Si un PDF contiene solo imagen o mapa de glyphs sin texto legible, el estado terminal sera `pending_ocr` con `CTX_HIST_DOC_LOW_TEXT_QUALITY`; OCR queda como capacidad posterior.
- Si el formato no esta soportado para texto, el estado terminal sera `unsupported`.
- TXT/PDF con texto extraible deben terminar en `ready` y generar fragmentos.
