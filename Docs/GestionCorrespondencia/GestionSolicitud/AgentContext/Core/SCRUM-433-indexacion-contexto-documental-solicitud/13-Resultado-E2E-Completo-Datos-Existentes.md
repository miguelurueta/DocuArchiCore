# Resultado E2E real del indexador y OCR — SCRUM-433

**Aprobado en el alcance ejecutado:** pending → ready → ready. 10 intercambios HTTP, 2 logins normales y tres fases del indexador productivo con TRX aprobados. El runner existente de SCRUM-509 se amplió con --scrum433; no se usaron dobles, base clonada ni documentos nuevos.

## Entrada real y recorrido

Actor documental 136; actor 141 configura la política propia. Gabinete CORRESPO, documento 10077, una página PDF, respuesta 767, radicado 2600466700160.

```json
{
  "idRespuestaRadicado": 767
}
```

Se consulta primero el contexto HTTP existente, se habilita la política en el scope propio y se invoca ISolicitudDocumentalContextIndexingService.IndexarContextoSolicitudAsync mediante el driver interno. El driver valida firma, emisor, audiencia y vigencia del JWT obtenido por login normal; no fabrica claims.

El indexador admite la operación durable 5 con rango exclusivo 10076 → 10077 y batch 1, sin otro documento. El worker hosted real confirma manifiesto/intención, despacha y ejecuta OCR. Intención 7, job Document Processing 231 y job OCR 131 terminan completed/ready. El lector común HTTP autoriza y verifica el resultado; el índice conserva exactamente la misma versión y referencia de fragmento.

## Salida real

```json
{
  "states": [
    "pending",
    "ready",
    "ready"
  ],
  "documentId": 10077,
  "sourceVersion": "3e3d32211e9c2d3eb1d3a509461b4f1a26b009fadfd9bfcbd8896e795c482a8b",
  "extractionRef": "d195e2c8ed0888c839e5c9a7d76b42e29b76fc6aa034e1f6d91ce52bef778885",
  "fragmentIds": [
    "2b9085d3c3c2b3ae49e757936b36a96d6209c32927421f3ee2133acf58f59e1e"
  ]
}
```

Las tres fases repiten el mismo evento y comprueban idempotencia sin avanzar otra versión. La tercera deshabilita preparación y reutiliza el mismo resultado; no se crean nuevos jobs ni cambian versión/extractionRef/fragmentos. Los originales y las huellas de todas las filas previas permanecen iguales. La política propia termina inherit/sin pausa, revisión 4, y el host propio queda detenido. Los derivados y auditoría se conservan.

## Tablas reales antes/después

| Tabla | Antes | Después | Nuevas filas |
|---|---:|---:|---:|
| ra_contex_solic_context_index | 19 | 20 | 1 |
| ra_contex_solic_document_index | 37 | 38 | 1 |
| ra_contex_solic_document_fragment | 0 | 1 | 1 |
| ra_contex_solic_document_event | 178 | 184 | 6 |
| ra_contex_solic_checkpoint | 5 | 6 | 1 |
| ra_docproc_storage_backfill | 4 | 5 | 1 |
| ra_docproc_storage_intent | 6 | 7 | 1 |
| ra_docproc_storage_manifest | 6 | 7 | 1 |
| ra_docproc_storage_dispatch | 1 | 2 | 1 |
| ra_docproc_job | 190 | 191 | 1 |
| ra_ocr_job | 98 | 99 | 1 |
| ra_ocr_text_chunk | 116 | 117 | 1 |

Las filas concretas, IDs y valores finales están en tablas-modificadas-resumen.json y tablas-despues.json; los snapshots no son ejemplos. No se ejecutó DDL ni se modificaron relaciones, permisos o documentos de negocio.

## Evidencia y reproducción

Comando ejecutado:

```powershell
node Tools/e2e-agent/run-scrum509-existing-data.cjs --live --authorized-shared-test --scrum433
```

Entradas HTTP, salidas, comando/selección, snapshots, originales y frames se conservan en [Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-5de8b0241e26479a8926d98f19bedb40](Evidencias/E2E-Completo-Datos-Existentes/scrum433-e2ed-5de8b0241e26479a8926d98f19bedb40/resultado.json). Entradas internas: entrada-indexador-pending.json, entrada-indexador-ready.json y entrada-indexador-ready-policy-disabled.json. Resultados/TRX en Indexador/pending, Indexador/ready y Indexador/ready-policy-disabled. Los textos privados se representan por longitud/hash; tokens y credenciales se omiten.

La selección ejecutada se guardó como fixture versionado Tools/e2e-agent/fixtures/scrum-433-indexacion-datos-existentes.inputs.json. La única adaptación posterior fue mover la lectura del plan desde .tmp al fixture; igualdad de selección y dry-run comprobados. Las fuentes exactas copiadas por el runner y los hashes de los binarios se mantienen separadas de las fuentes actuales en fuentes-y-entradas.json.

Los dos intentos previos fallidos se conservan: configuración Windows EventLog del host y DbEngine omitido en el driver. Restauración/huellas comprobadas; ninguno ejecutó el extractor. No se sustituyen por el resultado aprobado.

## Límites concretos

El fragmento del OCR 131 tiene `PageNumber: null`, también conservado por el índice. `OcrTextChunkService.BuildChunks` fragmenta el texto por caracteres y no asigna `PageNumber`; el repositorio solo agrega `page_number` cuando el modelo lo informa. El E2E compara texto disponible, versión y referencias, pero no acredita ubicación por página. Aunque el contrato admite página desconocida como null, la trazabilidad de página real requiere completarse en el productor OCR, antes de propagarla al índice. No se actualizó el dato mediante una página supuesta.

Esta prueba acredita el tramo completo indexador interno → demanda común → worker OCR hosted → artefactos/chunks reales → referencias e índice. No acredita un host automático para el indexador ni la integración del endpoint preparado de fases posteriores. El POST existente sigue siendo la consulta metadata compatible de 431.

Office no se ejecutó en este nuevo recorrido. La consulta de candidatos observó jobs históricos stored-document de IMP03GESTIONTMP/5722; no quedó acreditada una relación a este contexto de solicitud/actor. La verificación adicional solo SELECT no encontró filas de respuesta con ese gabinete/ID en sus referencias directas ni tipos de radicación configurados para ese gabinete; resultados en Evidencias/office-vinculo-contexto-verificado.json. Esto no demuestra ausencia de toda relación histórica indirecta. No se inventaron relaciones ni se cambiaron originales para forzar ese caso. Revisión final, invalidaciones completas y CI permanecen pendientes antes de publicar/mergear/cerrar SCRUM-433.
