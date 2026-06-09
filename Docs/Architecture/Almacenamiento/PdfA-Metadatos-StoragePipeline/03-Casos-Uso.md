# Casos de uso

## CU-001 - Almacenar documento sin procesamiento documental

Actor: Cliente API, workflow o integracion.

Precondiciones:

- Upload temporal completado.
- Politica no exige PDF/A ni metadata embebida.

Flujo:

1. Cliente invoca `POST api/gestor-documental/almacenamiento`.
2. Se valida upload completado.
3. Se ejecuta almacenamiento actual.
4. No se crean jobs documentales.
5. API responde OK.

Resultado:

- Documento almacenado.
- Estado final actual conservado.

## CU-002 - Almacenar documento y encolar PDF/A

Precondiciones:

- Upload temporal completado.
- Politica habilita PDF/A async.

Flujo:

1. Cliente almacena documento.
2. El flujo actual finaliza correctamente.
3. `IStorageProcessingJobEnqueuer` crea job `PDF_A_CONVERSION`.
4. API responde con almacenamiento OK y procesamiento pendiente.
5. Worker toma job.
6. Worker convierte PDF/A.
7. Worker valida resultado.
8. Worker marca job `COMPLETED`.

Resultado:

- Documento original queda almacenado.
- Version PDF/A queda generada o el archivo queda actualizado segun decision de versionado.

## CU-003 - Almacenar documento y escribir metadata embebida

Precondiciones:

- Politica habilita metadata embebida async.
- Existen metadatos requeridos.

Flujo:

1. Almacenamiento finaliza.
2. Se crea job `EMBED_METADATA`.
3. Worker resuelve metadata.
4. Worker escribe metadata embebida en PDF.
5. Worker marca job `COMPLETED`.

Resultado:

- Documento mantiene metadata de negocio en BD.
- PDF contiene metadata embebida.

## CU-004 - Falla PDF/A y reintento

Precondiciones:

- Existe job `PDF_A_CONVERSION`.
- La conversion falla.

Flujo:

1. Worker marca job `RUNNING`.
2. La conversion falla.
3. Worker incrementa `attempt_count`.
4. Worker guarda `last_error_code` y `last_error_message`.
5. Si quedan intentos, marca `RETRY_PENDING`.
6. Si no quedan intentos, marca `FAILED`.
7. Operador revisa job.
8. Operador ejecuta retry manual.

Resultado:

- La falla queda auditada.
- El documento original no se pierde.
- El proceso puede reintentarse.

## CU-005 - API independiente de conversion PDF/A

Actor: Integracion o proceso interno.

Flujo:

1. Cliente invoca API de procesamiento documental.
2. API valida archivo o referencia temporal.
3. `IDocumentProcessingService` ejecuta conversion.
4. API responde resultado de conversion o error controlado.

Resultado:

- La capacidad PDF/A se reutiliza fuera del almacenamiento.

## CU-006 - API independiente de metadata embebida

Actor: Integracion o proceso interno.

Flujo:

1. Cliente envia archivo/referencia y metadata.
2. API valida metadata permitida.
3. `IPdfMetadataEmbedder` escribe metadata.
4. API devuelve archivo procesado o referencia.

Resultado:

- Metadata embebida disponible como capacidad reutilizable.

