# Comprobación real y revisión manual

Comprobado el 27 de octubre de 2026, aproximadamente a las 17:38 de Colombia. Instancia MySQL local, base `docuarchi`, alias de aplicación `DA`, gabinete `CORRESPO`. Los registros y archivos indicados se conservaron para revisión.

Se verifican dos comportamientos separados: las intenciones de SCRUM-451 llegan a `ready` sin crear jobs; una solicitud explícita a la API de DocumentProcessing sobre un documento escaneado almacenado sí ejecutó OCR real. El despacho automático desde esas intenciones corresponde a [fase 3](../../../../Architecture/ServicioDocumentProcessing/IntegracionAlmacenamientoContextoSolicitud/03-worker-extraccion-compartida.md) y sigue sin implementar. Esta comprobación no acredita ese automatismo ni el enlace de la extracción manual a una intención SCRUM-451.

| Documento | Intención | Manifiesto de almacenamiento | Job DocumentProcessing | Job OCR | Resultado |
| --- | --- | --- | --- | --- | --- |
| CORRESPO/10043 | 1, ready | 1 | Ninguno | Ninguno | PDF y XML presentes; cero vínculos de extracción |
| CORRESPO/10047 | 3, ready | 3 | Ninguno | Ninguno | PDF y XML presentes; cero vínculos de extracción |
| CORRESPO/10050 | Sin admisión SCRUM-451 en esta prueba | No aplica | 229, low_quality | 129, low_quality | Almacenamiento HTTP 200 y OCR solicitado explícitamente; texto y chunk persistidos |

La prueba de 10050 reutiliza la imagen sintética `Tools/e2e-agent/fixtures/files/ocr-sample.png` del trabajo OCR previo. Se convirtió a un PDF escaneado válido mediante Pillow (`Image.open(...).convert('RGB').save(..., 'PDF', resolution=150.0)`), sin capa textual. Fixture resultante: `Tools/e2e-agent/fixtures/files/scrum451-ocr-scanned.pdf`, 45032 bytes, SHA-256 `2617ab2e41ec995723a072059b4b01c1f7d8a0ae45ba3270d9131dca4d8084c9`. El hash del PDF almacenado coincide exactamente.

Archivos físicos de 10050:

```text
D:\imagenes\discos\CORRESPO2\00117\DIG00010050.pdf
D:\imagenes\discos\CORRESPO2\00117\FXL00010050.xml
```

Artefactos OCR:

```text
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\App_Data\AgentContext\ContextoHistorico\OcrArtifacts\OCR\2026\10\27\DOCUMENT_PROCESSING\0000000129\plain_text.txt
D:\imagenesda\GestorDocumental\DocuArchiCore\DocuArchi.Api\App_Data\AgentContext\ContextoHistorico\OcrArtifacts\OCR\2026\10\27\DOCUMENT_PROCESSING\0000000129\manifest.json
```

Texto leído del archivo real:

```text
DOCUARCHI OCR TEST 307
RADICACIÓN WORKFLOW PRODUCCION
```

El artefacto `plain_text` tiene ID OCR **237**, 59 bytes y SHA-256 `f88d5dd4c53be7e462e3300cbca924e168dc703a4732e571ea1dde5eef59fa96`; el manifiesto OCR tiene ID **238** y 1103 bytes. Sus referencias en `ra_docproc_artifact` son **542687** y **542688**. Ambos archivos existen y sus tamaños/hashes coinciden con MySQL. `ra_ocr_text_chunk` contiene **1 chunk y 55 caracteres** para el job 129. El estado `low_quality` se conserva: hay texto extraído, pero no se acredita calidad suficiente. El GET de job devolvió Quality null y ningún error; no se inventan métricas de confianza.

Para consultar manualmente:

1. Abrir el PDF y el TXT en las rutas anteriores.
2. Ejecutar [verificacion-manual-ocr.sql](Evidencias/verificacion-manual-ocr.sql) en la instancia local. Solo contiene consultas de lectura.
3. Con la API local iniciada y una sesión autorizada, consultar `GET /api/document-processing/jobs/229`. Se observó HTTP 200, JobId 229, ProcessorJobId 129 y Status low_quality. El proceso temporal de esta prueba ya se detuvo.

La solicitud que produjo el OCR fue `POST /api/document-processing/jobs` con source `stored-document`, gabinete CORRESPO, idDocumento 10050, alias DA y metadata `executionMode=sync`, `operationId=scrum451-manual-ocr-10050`. Es una ejecución explícita del camino existente de SCRUM-307, separada del HTTP de almacenamiento. Se habilitó la ejecución síncrona únicamente en ese proceso de diagnóstico y se mantuvieron detenidos ambos hosted workers, evitando consumir jobs ajenos. No se modificó appsettings ni se activó OCR productivo. La respuesta de creación fue HTTP 202 con Status low_quality y Accepted false; la evidencia conserva esos valores exactos.

Evidencias: [resultado con respuestas, SQL, rutas y texto](Evidencias/ocr-manual-proof.json), [dos intentos PNG fallidos previos](Evidencias/ocr-manual-failed-attempts.json). En esos dos intentos, almacenamiento respondió HTTP 500/STO-DB-TRANSACTION-FAILED antes de OCR, sin causa técnica disponible. No se atribuye el fallo a la extensión; el intento exitoso cambió a PDF escaneado y un nombre documental más corto. Los temporales de ambos intentos fallidos fueron retirados.

Reproducción del diagnóstico: `node Tools/e2e-agent/run-scrum451-ocr-proof.cjs --live`. Crea otro documento de prueba y otra solicitud OCR explícita; los IDs anteriores identifican exclusivamente la ejecución ya realizada.
