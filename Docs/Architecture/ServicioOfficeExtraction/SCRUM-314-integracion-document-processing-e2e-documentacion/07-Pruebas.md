# Pruebas

## Ejecutadas

```powershell
dotnet build ..\DocuArchi.Api\DocuArchi.Api.csproj --no-restore -v:q /clp:ErrorsOnly
```

Resultado: compilacion correcta, 0 errores.

```powershell
dotnet test tests\TramiteDiasVencimiento.Tests\TramiteDiasVencimiento.Tests.csproj --no-build --filter "FullyQualifiedName~OfficeExtractionServicesTests|FullyQualifiedName~OcrDependencyInjectionTests|FullyQualifiedName~DocumentProcessingOcrIntegrationTests"
```

Resultado: 40/40 correctas, 0 fallos.

```powershell
RUN_SCRUM314_LIVE_E2E=1 npm.cmd --prefix Tools/e2e-agent test -- test/scrum314OfficeDocumentProcessing.live.e2e.test.js
```

Resultado live final con DB/JWT/documentos reales y PDF/A requerido: 5/5 superadas, 0 fallos, 0 omitidas. Duracion del runner: 112958.3749 ms.

Datos reales usados:

- `physical-path`: `D:\imagenes\discos\CORRESPO2\00015\DIG00007571.DOCX`, raiz permitida `D:\imagenes\discos`.
- `stored-document`: gabinete `CORRESPO`, idDocumento `7571`, alias `DA`; no hubo re-upload.
- `temporary-upload`: el mismo DOCX real subido por el flujo temporal existente.

Evidencias:

- `Tools/e2e-agent/reports/scrum-314-office-document-processing-live/physical-path-summary.json`
- `Tools/e2e-agent/reports/scrum-314-office-document-processing-live/temporary-upload-summary.json`
- `Tools/e2e-agent/reports/scrum-314-office-document-processing-live/stored-document-summary.json`

Resumen final:

- `physical-path`: jobId `74`, officeJobId `46`, `ready/ready`, provider `LibreOfficeHeadless`, textLength `563`, 6 artefactos Office, 1 `converted_pdfa`.
- `stored-document`: jobId `75`, officeJobId `47`, `ready/ready`, provider `LibreOfficeHeadless`, textLength `563`, 6 artefactos Office, 1 `converted_pdfa`.
- `temporary-upload`: jobId `76`, officeJobId `48`, `ready/ready`, provider `LibreOfficeHeadless`, textLength `563`, 6 artefactos Office, 1 `converted_pdfa`.
- `physical-path` inseguro: rechazo controlado con `DOCPROC_PHYSICAL_PATH_OUTSIDE_ROOT`.

Artefactos PDF/A generados:

- officeJobId `46`: `OFFICE/2026/07/03/DOCUMENT_PROCESSING/0000000046/DIG00007571.pdf`, 57359 bytes, hash `59a05b73845f194ef3cc26f5ad463e90e2e017f6c7a17205eae4a6e40ac784ad`.
- officeJobId `47`: `OFFICE/2026/07/03/DOCUMENT_PROCESSING/0000000047/DIG00007571.pdf`, 57359 bytes, hash `1101417665a3da0e42e70a4cace6672def3ce7f45753db1100d6c5b33705987e`.
- officeJobId `48`: `OFFICE/2026/07/03/DOCUMENT_PROCESSING/0000000048/af_9a77311588144aaeaa7d046e26b99334.pdf`, 57359 bytes, hash `9c02d7cd379e8a4eec04f8117ac3750e92d3dd91d6e0e9d6569e52fdb40e7f9b`.
- Cada job genero `pdfa_validation_report.txt` de 249 bytes y reflejo de artefactos en `ra_docproc_artifact`.

Nota de control posterior: el runner `Tools/e2e-agent/test/scrum314OfficeDocumentProcessing.live.e2e.test.js` ahora valida que cada `ra_office_artifact.artifact_path` exista fisicamente y que `size_bytes` coincida con el archivo. La evidencia anterior listaba rutas logicas `OFFICE/...`; si la configuracion efectiva apunta a una raiz como `D:\imagenes\discos`, una ruta fisica `D:\imagenes\discos\OFFICE\...` inexistente debe fallar el E2E y no considerarse cierre valido.

## Ejecucion adicional stored-document CORRESPO/9987

```powershell
RUN_SCRUM314_LIVE_E2E=1 SCRUM314_STORED_ONLY=1 SCRUM314_STORED_GABINETE=CORRESPO SCRUM314_STORED_ID_DOCUMENTO=9987 npm.cmd --prefix Tools/e2e-agent test -- test/scrum314OfficeDocumentProcessing.live.e2e.test.js
```

Resultado: `2` pruebas pasadas, `0` fallos, `3` omitidas por modo `stored-only`. Duracion del runner: `46794.552 ms`.

Evidencia del documento almacenado:

- gabinete/idDocumento: `CORRESPO/9987`.
- docprocJobId: `79`.
- officeJobId: `50`.
- estado comun/especializado: `ready/ready`.
- provider: `LibreOfficeHeadless`.
- texto extraido: `textLength=119339`.
- archivo fisico de texto: `C:\Users\maum_\AppData\Local\Temp\DocuArchiCore\DocumentProcessing\OfficeArtifacts\OFFICE\2026\07\03\DOCUMENT_PROCESSING\0000000050\plain_text.txt`, `121194` bytes, hash `3d0f0516c8fd4bc326bb42380ddf97f39c2f87abcdf6cfeb7a1065bcb1f00fbf`.
- chunks: `32`, rango `char_start=0` a `char_end=119339`, cobertura con solape `125539`.
- PDF/A fisico: `C:\Users\maum_\AppData\Local\Temp\DocuArchiCore\DocumentProcessing\OfficeArtifacts\OFFICE\2026\07\03\DOCUMENT_PROCESSING\0000000050\DIG00009987.pdf`, `103108` bytes, hash `4ce70b3101ea4236599b9fcaeba376b527cec97a196f65baff56c624fd65de37`.
- reporte PDF/A: `OFFICE/2026/07/03/DOCUMENT_PROCESSING/0000000050/pdfa-validation-report.txt`, `263` bytes.

Revision de fidelidad de conversion: el DOCX fuente `D:\imagenes\discos\CORRESPO2\00108\DIG00009987.DOCX` declara `47` paginas en `docProps/app.xml`, mientras que el PDF/A generado contiene `3` paginas y empieza con el encabezado `Documento Office convertido a PDF/A`. El `stderr.log` indica `LibreOffice failed; generated PDF/A fallback from extracted OpenXML text.` Por tanto, este PDF/A no debe tratarse como conversion fiel del documento fuente. Para este cierre se acepta el alcance de extraccion de texto: texto no vacio, `plain_text.txt` fisico, chunks en `ra_office_text_chunk` y reflejo comun.

## Cobertura

- Routing Office para extensiones SCRUM-314.
- No invocar OCR en rutas Office.
- Resolver `stored-document` con metadata/ruta segura.
- DI de `IDocumentProcessingStoredDocumentResolver`.
- Generacion de `plain_text`, chunks `ra_office_text_chunk` y reflejo comun en `ra_docproc_artifact`.
- Existencia fisica y tamano real de cada archivo registrado en `ra_office_artifact.artifact_path`.
- La conversion PDF/A queda como artefacto opcional/diagnostico mientras no garantice fidelidad visual contra el documento fuente.
- Build transitivo de `MiApp.Repository`, `MiApp.Services`, `DocuArchi.Api` y tests.

## Repeticion

Variables minimas para repetir el E2E real:

- `RUN_SCRUM314_LIVE_E2E=1`
- `E2E_USER`
- `E2E_PASSWORD`
- `SCRUM314_OFFICE_PATH`
- `SCRUM314_ALLOWED_ROOT`
- `SCRUM314_MYSQL_HOST`
- `SCRUM314_MYSQL_USER`
- `SCRUM314_MYSQL_PASSWORD`
- `SCRUM314_MYSQL_DATABASE`
- `SCRUM314_REQUESTED_PROFILE_KEY` segun perfil activo. Para validar solo texto, usar un perfil sin conversion obligatoria o no configurar `SCRUM314_EXPECT_OFFICE_ARTIFACT`.

Para `stored-document` tambien:

- `SCRUM314_STORED_GABINETE`
- `SCRUM314_STORED_ID_DOCUMENTO`
- `SCRUM314_STORED_ALIAS` si difiere del alias por defecto.
