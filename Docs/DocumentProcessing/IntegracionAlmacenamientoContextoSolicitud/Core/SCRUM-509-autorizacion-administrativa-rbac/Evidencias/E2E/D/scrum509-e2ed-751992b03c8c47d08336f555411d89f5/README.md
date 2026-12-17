# E2E-D real de PROTOCOLO — SCRUM-509

Siete escenarios verificados, 106 intercambios HTTP, tres logins normales y documentos existentes 5006–5009 en docuarchi. API propia en Production, OCR Tesseract nativo y worker alojado real. Sin clones, documentos sintéticos, JWT fabricados, mocks o invocación manual de workers.

El backfill terminó con **processedCount=1 y failedCount=3**. Los tres fallos de formato corresponden a los conjuntos con componentes .00000; esta limitación del código existente se identificó antes de escribir. El documento **5009** fue el caso apto: timeout nativo real, retry y recuperación completa. No se afirma extracción exitosa de los cuatro documentos ni se modifica la compatibilidad de formatos.

## Resultados verificados

| Caso | Resultado real |
|---|---|
| Preflight | Cuatro filas/17 páginas, originales con SHA256, colas sin trabajos ajenos y tres logins normales. |
| Política/pausa | Override propio, revisión optimista, conflicto 409 y cinco eventos de auditoría al terminar la restauración. |
| Backfill/replay | 202 pausado y la misma operación pública c4c48db53a3c46b2bcd7512d3d5fc77b; sin duplicados por replay. |
| Reinicio | El checkpoint pausado y su revisión sobrevivieron al reinicio del host propio. |
| Reanudación | 202 y replay conservan la identidad original; checkpoint avanza hasta completed, uno procesado/tres fallos. |
| Retry | Intención 6, timeout CTX_HIST_OCR_TIMEOUT; operación b92c26c704744e11bfa2261632ca07d4 completada. Docproc job 230/OCR job 130, intentos 1→2 y mismo hash de configuración. |
| Lectura y ACL | 141 y 136: 200/ready, un fragmento y búsqueda total=1. 140: 404 en texto y búsqueda por ACL. |

## Entradas y salidas efectivas

POST /api/document-processing/storage/backfills

```json
{
  "gabinete": "PROTOCOLO",
  "batchSize": 1,
  "idempotencyKey": "scrum509-e2ed-751992b03c8c47d08336f555411d89f5-backfill"
}
```

HTTP 202; campo data recibido:

```json
{
  "operationId": "c4c48db53a3c46b2bcd7512d3d5fc77b",
  "status": "paused",
  "statusUrl": "/api/document-processing/storage/operations/c4c48db53a3c46b2bcd7512d3d5fc77b"
}
```

POST /api/document-processing/storage/intents/6/retry

```json
{
  "expectedRevision": 6,
  "idempotencyKey": "scrum509-e2ed-751992b03c8c47d08336f555411d89f5-retry"
}
```

[Entradas completas](entradas-http.json), [salidas completas](salidas-http.json), [intercambios con status, duración, correlación y Location](intercambios-http.json), [comando exacto](commands.json), [plan autorizado archivado](plan-autorizado.md) y [alcance de aprobación de ejecución](aprobacion-ejecucion.json). GET sin cuerpo. Los campos text/snippet conservan su tipo string con marcador privado y hash/longitud en redactions; los literales de búsqueda se redactan con SHA256.

## Tablas modificadas

| Tabla | Filas previas | Filas nuevas |
|---|---:|---:|
| ra_docproc_artifact | 542624 | 2 |
| ra_docproc_event | 1554 | 2 |
| ra_docproc_job | 189 | 1 |
| ra_docproc_storage_admin_operation | 0 | 3 |
| ra_docproc_storage_backfill | 0 | 1 |
| ra_docproc_storage_dispatch | 0 | 1 |
| ra_docproc_storage_dispatch_attempt | 0 | 4 |
| ra_docproc_storage_extraction_link | 0 | 2 |
| ra_docproc_storage_intent | 5 | 1 |
| ra_docproc_storage_manifest | 5 | 1 |
| ra_docproc_storage_manifest_file | 5 | 1 |
| ra_docproc_storage_policy | 1 | 1 |
| ra_docproc_storage_policy_audit | 8 | 5 |
| ra_ocr_artifact | 174 | 2 |
| ra_ocr_job | 97 | 1 |
| ra_ocr_text_chunk | 115 | 1 |

[Filas nuevas y hashes reales](tablas-modificadas.json), [antes](tablas-antes.json), [admisión pausada](tablas-admitida-pausada.json), [retry admitido](tablas-retry-admitido.json), [antes de restaurar](tablas-antes-restauracion.json) y [después](tablas-despues.json). La captura fija el máximo ID anterior y contrasta count/XOR de mitades MD5/suma CRC de las filas anteriores; guarda las filas nuevas con campos seguros y hash de fila. Evita volcar los 542.624 artefactos históricos. No afirma disponer de una copia fila a fila de todo el histórico.

## Restauración y límites

Política propia ID 2 en inherit/sin pausa/revisión 5; auditorías 9–13 conservadas. Los originales y XML conservaron hashes, y las huellas de las filas preexistentes de las 29 tablas coinciden. Host propio detenido; proveedor controlado liberado/finalizado. Se conservan derivados y filas referenciadas para no dejar vínculos rotos. RBAC y los archivos appsettings ajenos se preservaron.

[Originales antes](originales-antes.json), [después](originales-despues.json), [resultado completo](resultado.json), [resumen](resumen.json), [fuentes ejecutadas](sources/) y [manifiesto](manifiesto.json). Esta aprobación E2E no es aprobación OpenSpec, publicación, merge ni full_reconstruct final.
