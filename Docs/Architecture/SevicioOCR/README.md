# Servicio OCR

## Cambios Implementados

- SCRUM-300 implementa la base `ra_ocr_*` de configuracion, perfiles, jobs y artefactos OCR sin exponer API publica. Documentacion tecnica: `Docs/DocumentProcessing/Ocr/Core/SCRUM-300-servicio-ocr-modelo-dtos/`.
- SCRUM-305 implementa el servicio interno de artefactos OCR, politica de entrega PDF/PDF-A y decision de retencion sobre `ra_ocr_artifact`, sin API publica ni exposicion de rutas fisicas. Documentacion tecnica: `Docs/DocumentProcessing/Ocr/Core/SCRUM-305-servicio-ocr-artefactos/`.
- SCRUM-306 implementa la capa interna de cola, worker asincrono y reporte operativo OCR sobre `ra_ocr_job`, sin API publica ni hosted service productivo. Documentacion tecnica: `Docs/DocumentProcessing/Ocr/Core/SCRUM-306-servicio-ocr-worker-reporte-operativo/`.
- SCRUM-307 integra OCR como procesador interno de Document Processing mediante `IDocumentProcessingService`, `IOcrDocumentProcessorAdapter` y `ra_docproc_*`, sin API OCR separada. Extiende artefactos OCR con storage configurable, manifest y chunks consultables en `ra_ocr_text_chunk`. Documentacion tecnica: `Docs/DocumentProcessing/Ocr/Core/SCRUM-307-servicio-ocr-integracion-e2e-documentacion/`.
- SCRUM-308 implementa el consumo interno formal de texto OCR completo y chunks paginados desde Document Processing mediante `IDocumentProcessingOcrTextReadService`, sin API OCR publica separada. Documentacion tecnica: `Docs/DocumentProcessing/Ocr/Core/SCRUM-308-consumo-interno-texto-chunks-ocr/`.

## Proposito

Consolidar la arquitectura propuesta para un servicio OCR reutilizable dentro de DocuArchiCore. El servicio debe recibir desde el orquestador Document Processing una ruta fisica segura de un archivo OCR-aplicable, procesarlo y entregar resultados estructurados para que la capa superior decida si indexa, alerta, reintenta o escala operativamente.

Este servicio no debe quedar acoplado exclusivamente a Contexto Historico ni exponerse como API publica independiente. Contexto Historico debe consumirlo a traves de Document Processing o, si es estrictamente interno, mediante `IDocumentProcessingService`.


## Relacion con Document Processing

Este servicio es una capa interna especializada. No debe exponerse como API principal para clientes externos.

La API publica y el consumo funcional deben entrar por:

`Docs/Architecture/ServicioDocumentProcessing/README.md`

Document Processing es responsable de:

- Recibir solicitudes API o internas.
- Resolver fuentes `temporary-upload`, `stored-document` o `physical-path`.
- Validar permisos, ownership y estado de la fuente.
- Resolver ruta fisica segura.
- Detectar extension, MIME, tamano y perfil.
- Crear `ra_docproc_job`.
- Seleccionar OCR solo cuando aplique.
- Reflejar artefactos especializados en `ra_docproc_artifact`.

OCR es responsable solamente de:

- Procesar PDF escaneado, PDF con capa textual corrupta e imagenes.
- Generar texto, calidad OCR y artefactos OCR/PDF-A segun perfil.
- Registrar trazabilidad especializada en `ra_ocr_*`.

Regla de consumo:

```text
DocumentProcessingController/API
        |
        v
IDocumentProcessingService
        |
        v
DocumentProcessingOrchestrator
        |
        v
IOcrProcessingService
```

Ningun modulo funcional debe decidir por su cuenta si invoca OCR frente a Office. Esa decision pertenece al orquestador comun.

SCRUM-307 implementa esa regla para PDF e imagenes:

- `physical-path` interno resuelve ruta segura y encola OCR.
- `temporary-upload` reutiliza upload chunk completado.
- `stored-document` queda como contrato extensible por `IDocumentProcessingStoredDocumentResolver` para conectar la resolucion real de gabinete/idDocumento/alias sin re-subir archivo.
- Office no invoca OCR desde este flujo.

## Storage y chunks OCR

SCRUM-307 agrega una estrategia portable para artefactos OCR:

- El archivo completo se conserva como `plain_text.txt`.
- El manifest se conserva como `manifest.json` y se registra como `artifact_manifest`.
- `ra_ocr_artifact` mantiene `artifact_path` por compatibilidad, pero la ubicacion portable es `storage_provider + storage_root_key + relative_path`.
- La ruta fisica se reconstruye con el `RootPath` activo del ambiente y `relative_path`; esto permite mover el root de storage sin reescribir todos los registros.
- El texto OCR se segmenta en `ra_ocr_text_chunk` para consultas parciales y recuperacion rapida sin cargar archivos completos.

SCRUM-308 formaliza el consumo de esos datos para otros servicios backend:

- `GetFullTextAsync` lee el texto canonico desde `plain_text.txt`.
- `GetChunksAsync` consulta `ra_ocr_text_chunk` con `DapperCrudEngine + QueryOptions`, `Limit`, `Offset` y orden `chunk_index ASC, id ASC`.
- `ReconstructTextFromChunksAsync` reconstruye texto solo como fallback, evita duplicar overlap y detecta huecos de indices o caracteres.
- El servicio retorna metadata portable (`storageProvider`, `storageRootKey`, `relativePath`) y no expone rutas absolutas.
- No se usa `GROUP_CONCAT` ni se agrega endpoint OCR publico.

Configuracion activa:

```json
"ArtifactStorage": {
  "Provider": "FileSystem",
  "RootKey": "OCR_ARTIFACTS",
  "RootPath": "",
  "RelativeBasePath": "OCR",
  "CreateDirectories": true,
  "WriteManifest": true
},
"TextChunking": {
  "Enabled": true,
  "MaxCharsPerChunk": 4000,
  "OverlapChars": 0
}
```

Layout esperado:

```text
<RootPath>/OCR/yyyy/MM/dd/DOCUMENT_PROCESSING/0000000007/plain_text.txt
<RootPath>/OCR/yyyy/MM/dd/DOCUMENT_PROCESSING/0000000007/manifest.json
```

## Politica de ejecucion sincronica

OCR soporta ejecucion inmediata solo para documentos pequenos y controlados. La configuracion viva es:

```json
"SyncExecution": {
  "AllowSynchronousExecution": true,
  "MaxSyncFileBytes": 1048576,
  "MaxSyncDurationSeconds": 120
}
```

Si un consumidor interno solicita `metadata.executionMode=sync` y el archivo supera `MaxSyncFileBytes`, Document Processing no ejecuta OCR en la misma solicitud: deja el job en `queued`, registra `docproc_ocr_sync_bypassed` y el worker debe procesarlo en segundo plano.

## Runner OCR alojado para Document Processing

SCRUM-307 agrega `OcrWorkerHostedService` como runner productivo opcional del host API. No crea API OCR publica.

Configuracion:

```json
"DocumentProcessing": {
  "OcrWorker": {
    "Enabled": false,
    "DefaultDbAlias": "DA",
    "WorkerUser": "ocr-worker",
    "PollIntervalSeconds": 10,
    "MaxBatchSize": 1
  }
}
```

Con `Enabled=false`, el servicio queda inerte y permite que un scheduler externo procese la cola. Con `Enabled=true`, el runner invoca `IDocumentProcessingOcrWorkerCoordinator`, que reutiliza `IOcrJobWorker`, actualiza `ra_ocr_job`, localiza `ra_docproc_job` por `processor_job_id`, refleja artefactos y cierra el estado comun.

## Alcance funcional

El servicio OCR debe procesar documentos digitalizados en general, no solo PDF.

Formatos objetivo iniciales:

- PDF escaneado.
- PDF con capa de texto corrupta.
- Imagenes raster: jpg, jpeg, png, tif, tiff, bmp.

Formatos complementarios o futuros:

- Office convertido temporalmente a PDF o texto mediante herramientas externas controladas, por ejemplo LibreOffice headless, sin acoplar el servicio OCR a esa dependencia como requisito obligatorio.

## Contrato de entrada

El componente interno debe recibir como minimo desde Document Processing:

- Ruta fisica segura ya resuelta por Document Processing.
- Identificador estable de fuente.
- Metadata minima normalizada por Document Processing.
- Perfil OCR opcional.
- Correlation id u operation id para trazabilidad.

El consumidor funcional no debe enviar instrucciones internas del motor OCR. Document Processing puede enviar `requestedProfileKey`, pero la estrategia final debe resolverse con configuracion `ra_ocr_` y snapshot auditable.

## Entregas oficiales

Tipos de entrega explorados:

- `ocr_pdf`: PDF resultante con capa de texto, cuando aplique.
- `pdfa_pdf`: PDF OCR entregado como PDF/A cuando el perfil de salida lo exija.
- `plain_text`: texto extraido y normalizado.
- `fragments`: fragmentos listos para indexar.
- `quality_report`: resultado de calidad textual y OCR.
- `artifact_manifest`: listado de artefactos generados, logs, hashes y rutas.

Para PDF:

- PDF con capa de texto.
- PDF/A con capa de texto cuando aplique por politica documental.
- Texto extraido.
- Reporte de calidad.
- Artefactos tecnicos.

Para imagenes:

- Texto extraido.
- Reporte de confianza/calidad.
- Imagen normalizada opcional.
- PDF OCR derivado opcional si el flujo requiere conservar una version consultable.

## Politica de salida PDF/A

La generacion de PDF/A es viable y debe tratarse como politica de entrega, no como responsabilidad obligatoria del motor OCR base.

Separacion recomendada:

```text
OCR Engine
- Lee PDF o imagen.
- Extrae texto.
- Genera PDF con capa OCR cuando aplica.

Delivery / Artifact Policy
- Decide si la salida debe ser PDF normal o PDF/A.
- Define version PDF/A requerida.
- Valida el resultado cuando el perfil lo exige.
- Registra el artefacto generado.
```

Versiones objetivo disponibles para OCRmyPDF:

- `pdfa`
- `pdfa-1`
- `pdfa-2`
- `pdfa-3`

Reglas de arquitectura:

- Para conservacion documental, PDF/A es una entrega valida y recomendable.
- Para alto volumen, PDF/A debe ser configurable porque puede aumentar tiempo, tamano y probabilidad de fallo.
- Si falla la conversion o validacion PDF/A, el perfil debe definir la accion: fallar el job, entregar PDF OCR normal con alerta, o dejar estado `pdfa_validation_failed`.
- La generacion PDF/A no debe impedir que el servicio entregue texto y reporte de calidad cuando estos ya fueron obtenidos correctamente.

Estados adicionales relacionados:

- `pdfa_ready`: PDF/A generado y validado.
- `pdfa_validation_failed`: OCR exitoso, pero salida PDF/A no valida.
- `pdfa_generation_failed`: fallo al generar la variante PDF/A.

## Worker asincrono y reportes operativos

SCRUM-306 agrega una capa interna para jobs OCR costosos o grandes.

Estados oficiales del worker:

- `queued`
- `processing`
- `ready`
- `failed`
- `low_quality`
- `retry_pending`
- `cancelled`

Transiciones validas:

- `queued -> processing`
- `retry_pending -> processing`
- `processing -> ready`
- `processing -> low_quality`
- `processing -> failed`
- `failed -> retry_pending` con solicitud explicita.
- `low_quality -> retry_pending` con solicitud explicita.
- `ready -> retry_pending` solo con `ForceRetryReady=true`.
- `queued -> cancelled`
- `retry_pending -> cancelled`

Reglas:

- El worker no procesa jobs `ready` automaticamente.
- La toma del job se hace por filtro `id + status` para evitar doble procesamiento.
- No se crea cola paralela distinta a `ra_ocr_job`.
- La ejecucion real del motor OCR queda desacoplada por `IOcrJobProcessor`.
- Los reportes operativos son internos y agrupan estados, errores, provider, perfil, duracion y documentos grandes.

## Estados operativos

Estados esperados:

- `ready`: extraccion valida, texto util para indexar.
- `pending_ocr`: requiere OCR real o reproceso OCR.
- `failed`: fallo tecnico u operativo.
- `unsupported`: tipo no soportado por el perfil actual.
- `low_quality`: OCR ejecutado pero texto insuficiente o de baja confianza.
- `too_large`: documento excede limites operativos sin flujo asincrono especializado.
- `skipped_duplicate`: fuente fisica ya cubierta por otro documento del lote.

## Configuracion actual detectada

Actualmente existen configuraciones OCR en `appsettings` mediante `RespuestaHistoricalOcrOptions`.

Configuracion de motor:

- `Enabled`
- `Provider`
- `TesseractExecutablePath`
- `OcrMyPdfExecutablePath`
- `GhostscriptExecutablePath`
- `Languages`

Configuracion de ejecucion:

- `TimeoutSeconds`
- `OcrMyPdfJobs`
- `OcrMyPdfOptimize`

Configuracion de modo OCR PDF:

- `OcrMyPdfDeskew`
- `OcrMyPdfForceOcr`
- `OcrMyPdfRedoOcr`
- `OcrMyPdfSkipText`

Configuracion de calidad:

- `MinMeanConfidence`
- `MinTextLength`

Configuracion de artefactos:

- `ArtifactsRootPath`
- `KeepArtifactsOnSuccess`
- `KeepArtifactsOnFailure`

Tambien existen parametros por API como `includeOcr` y `ocrProvider`.

## Modelo propuesto `ra_ocr_`

Las configuraciones OCR deben tener tablas propias con prefijo `ra_ocr_`.

Tablas base propuestas:

- `ra_ocr_engine_config`
- `ra_ocr_profile_config`
- `ra_ocr_job`
- `ra_ocr_artifact`

### `ra_ocr_engine_config`

Responsabilidad: registrar motores OCR disponibles y configuracion base.

Contenido sugerido:

- Identificador del motor.
- Proveedor: `OcrMyPdfLocal`, `TesseractLocal`, futuro API externo.
- Idiomas.
- Timeout.
- Estado activo/inactivo.
- Version esperada del motor.
- Configuracion segura adicional.

Nota: las rutas absolutas de binarios pueden mantenerse en `appsettings` o variables de entorno por seguridad. Si se guardan en base de datos, deben quedar restringidas a administracion tecnica.

### `ra_ocr_profile_config`

Responsabilidad: definir perfiles de procesamiento por caso.

Ejemplos de perfil:

- PDF escaneado.
- PDF con capa textual corrupta.
- Imagen simple.
- Imagen multipagina TIFF.
- Documento grande.

Contenido sugerido:

- Motor asociado.
- Tipo de archivo aplicable.
- Idiomas.
- `force_ocr`.
- `redo_ocr`.
- `skip_text`.
- `deskew`.
- `jobs`.
- `optimize`.
- Minimo de caracteres.
- Confianza minima.
- Limites de tamano/paginas.
- Politica de reintentos.
- Modo de salida PDF: `pdf`, `pdfa`.
- Version PDF/A: `pdfa`, `pdfa-1`, `pdfa-2`, `pdfa-3`.
- Validacion PDF/A obligatoria o informativa.
- Accion ante fallo PDF/A: `fail_job`, `deliver_pdf_with_alert`, `keep_text_only`.

### `ra_ocr_job`

Responsabilidad: trazabilidad operativa de cada ejecucion OCR.

Contenido sugerido:

- Identificador de job.
- Identificador estable de fuente.
- Ruta de entrada.
- Perfil seleccionado.
- Estado.
- Inicio/fin.
- Intentos.
- Codigo de error.
- Mensaje de error.
- Calidad resultante.
- Snapshot de configuracion usada.

### `ra_ocr_artifact`

Responsabilidad: registrar archivos generados por OCR.

Contenido sugerido:

- Job asociado.
- Tipo de artefacto: `ocr_pdf`, `pdfa_pdf`, `plain_text`, `quality_report`, `artifact_manifest`, `stdout_log`, `stderr_log`, `normalized_image`, `pdfa_validation_report`.
- Ruta.
- Hash.
- Tamano.
- Fecha de creacion.
- Politica de retencion.


## Relacion con extractor Office existente

El repositorio ya contiene lectura Office en:

`MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/DocumentExtraction/Office`

Componentes detectados:

- `IRespuestaHistoricalOfficeTextExtractor`: extrae texto de `.docx`, `.xlsx` y delega `.doc` legacy.
- `RespuestaHistoricalOfficeTextExtractor`: lee `.docx` desde OpenXML/ZIP y `.xlsx` con ClosedXML.
- `IRespuestaHistoricalLegacyDocConverter`: contrato para convertir `.doc` legacy.
- `RespuestaHistoricalLibreOfficeDocConverter`: convierte `.doc` a `.docx` usando LibreOffice headless.
- `RespuestaHistoricalOfficeExtractionOptions`: configura lectura Office, LibreOffice, timeout, artefactos y limpieza.

Decision de arquitectura:

- Office no debe tratarse como OCR.
- OCR debe especializarse en PDF escaneado, PDF con capa textual corrupta e imagenes.
- Office debe quedar como extractor documental textual paralelo dentro de una capa superior de `DocumentExtraction` o `Document Processing`.
- El servicio OCR puede reutilizar artefactos producidos por Office solo si el flujo necesita una salida PDF/PDF-A o si un documento Office fue convertido a una representacion raster/PDF escaneada.

Separacion recomendada:

```text
Document Processing Orchestrator
- Resuelve tipo de archivo.
- Decide ruta de procesamiento.
- Unifica resultado para el consumidor.

Office Text Extractor
- docx
- xlsx
- doc legacy via LibreOffice a docx

OCR Service
- pdf escaneado
- pdf con texto corrupto
- imagenes
- PDF/A como politica de entrega
```

Regla de integracion:

- Si `.docx` o `.xlsx` entregan texto valido, no se debe invocar OCR.
- Si `.doc` legacy se convierte correctamente a `.docx`, se debe extraer texto con el extractor Office existente.
- Si se requiere conservar un artefacto consultable, la conversion Office a PDF/PDF-A debe ser una politica de entrega adicional, no parte del OCR base.
- Si un Office contiene imagenes embebidas escaneadas que no producen texto util, debe marcarse como `pending_ocr_embedded_image` o enviarse a un flujo especializado posterior, no forzar OCR sobre el Office completo sin decision explicita.

Impacto sobre `ra_ocr_`:

- Las tablas `ra_ocr_` no deben administrar configuracion general de Office.
- Si existe conversion Office para generar artefactos OCR/PDF-A, el job OCR debe referenciar el artefacto de entrada convertido, no reemplazar la trazabilidad Office.
- A futuro puede existir un prefijo separado, por ejemplo `ra_docproc_` o `ra_office_`, para controlar conversiones Office si el alcance crece.

## DDL preliminar

Este DDL no reemplaza la migracion final del producto, pero fija el modelo base que debe validarse contra los estandares SQL del proyecto.

```sql
CREATE TABLE ra_ocr_engine_config (
  id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  engine_key VARCHAR(80) NOT NULL,
  provider VARCHAR(60) NOT NULL,
  display_name VARCHAR(160) NOT NULL,
  languages VARCHAR(120) NOT NULL DEFAULT 'spa+eng',
  timeout_seconds INT NOT NULL DEFAULT 120,
  max_parallel_jobs INT NOT NULL DEFAULT 2,
  executable_config_json LONGTEXT NULL,
  is_active TINYINT(1) NOT NULL DEFAULT 1,
  created_at DATETIME NOT NULL,
  updated_at DATETIME NULL,
  PRIMARY KEY (id),
  UNIQUE KEY ux_ra_ocr_engine_key (engine_key),
  KEY ix_ra_ocr_engine_provider (provider),
  KEY ix_ra_ocr_engine_active (is_active)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

CREATE TABLE ra_ocr_profile_config (
  id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  profile_key VARCHAR(100) NOT NULL,
  engine_config_id BIGINT UNSIGNED NOT NULL,
  source_kind VARCHAR(40) NOT NULL,
  file_extensions VARCHAR(300) NOT NULL,
  force_ocr TINYINT(1) NOT NULL DEFAULT 0,
  redo_ocr TINYINT(1) NOT NULL DEFAULT 0,
  skip_text TINYINT(1) NOT NULL DEFAULT 1,
  deskew TINYINT(1) NOT NULL DEFAULT 1,
  optimize_level INT NOT NULL DEFAULT 1,
  min_text_length INT NOT NULL DEFAULT 80,
  min_mean_confidence DECIMAL(6,2) NOT NULL DEFAULT 60.00,
  max_file_bytes BIGINT UNSIGNED NULL,
  max_pages INT NULL,
  output_pdf_mode VARCHAR(20) NOT NULL DEFAULT 'pdf',
  pdfa_version VARCHAR(20) NULL,
  validate_pdfa TINYINT(1) NOT NULL DEFAULT 0,
  pdfa_failure_action VARCHAR(40) NOT NULL DEFAULT 'deliver_pdf_with_alert',
  retry_policy_json LONGTEXT NULL,
  is_active TINYINT(1) NOT NULL DEFAULT 1,
  created_at DATETIME NOT NULL,
  updated_at DATETIME NULL,
  PRIMARY KEY (id),
  UNIQUE KEY ux_ra_ocr_profile_key (profile_key),
  KEY ix_ra_ocr_profile_engine (engine_config_id),
  KEY ix_ra_ocr_profile_source (source_kind),
  CONSTRAINT fk_ra_ocr_profile_engine FOREIGN KEY (engine_config_id)
    REFERENCES ra_ocr_engine_config (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

CREATE TABLE ra_ocr_job (
  id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  operation_id VARCHAR(120) NOT NULL,
  stable_source_id VARCHAR(300) NOT NULL,
  input_file_path VARCHAR(1000) NOT NULL,
  input_file_hash CHAR(64) NULL,
  input_file_size_bytes BIGINT UNSIGNED NULL,
  profile_config_id BIGINT UNSIGNED NULL,
  provider VARCHAR(60) NOT NULL,
  status VARCHAR(40) NOT NULL,
  mean_confidence DECIMAL(6,2) NULL,
  text_length INT NULL,
  page_count INT NULL,
  attempt_count INT NOT NULL DEFAULT 0,
  error_code VARCHAR(100) NULL,
  error_message LONGTEXT NULL,
  selected_config_json LONGTEXT NULL,
  started_at DATETIME NULL,
  finished_at DATETIME NULL,
  created_at DATETIME NOT NULL,
  updated_at DATETIME NULL,
  PRIMARY KEY (id),
  KEY ix_ra_ocr_job_operation (operation_id),
  KEY ix_ra_ocr_job_source (stable_source_id),
  KEY ix_ra_ocr_job_status (status),
  KEY ix_ra_ocr_job_profile (profile_config_id),
  KEY ix_ra_ocr_job_created (created_at),
  CONSTRAINT fk_ra_ocr_job_profile FOREIGN KEY (profile_config_id)
    REFERENCES ra_ocr_profile_config (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

CREATE TABLE ra_ocr_artifact (
  id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  ocr_job_id BIGINT UNSIGNED NOT NULL,
  artifact_type VARCHAR(60) NOT NULL,
  artifact_path VARCHAR(1000) NOT NULL,
  artifact_hash CHAR(64) NULL,
  size_bytes BIGINT UNSIGNED NULL,
  mime_type VARCHAR(120) NULL,
  retention_policy VARCHAR(60) NOT NULL DEFAULT 'default',
  created_at DATETIME NOT NULL,
  PRIMARY KEY (id),
  KEY ix_ra_ocr_artifact_job (ocr_job_id),
  KEY ix_ra_ocr_artifact_type (artifact_type),
  KEY ix_ra_ocr_artifact_hash (artifact_hash),
  CONSTRAINT fk_ra_ocr_artifact_job FOREIGN KEY (ocr_job_id)
    REFERENCES ra_ocr_job (id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8;
```

## DTO oficial de entrada/salida

Entrada minima propuesta:

```json
{
  "operationId": "ctx-hist-ocr-20260626-001",
  "stableSourceId": "historico:principal:615:CORRESPO:9706",
  "filePath": "D:/ruta/documento.pdf",
  "sourceKind": "pdf",
  "fileExtension": ".pdf",
  "requestedProfileKey": null,
  "metadata": {
    "idRespuestaRadicado": 615,
    "gabinete": "CORRESPO",
    "idDocumento": 9706
  }
}
```

Salida minima propuesta:

```json
{
  "status": "ready",
  "ocrJobId": 123,
  "stableSourceId": "historico:principal:615:CORRESPO:9706",
  "deliveryTypes": ["ocr_pdf", "plain_text", "fragments", "quality_report"],
  "text": "texto extraido normalizado",
  "quality": {
    "textLength": 2400,
    "meanConfidence": 88.5,
    "isCorruptText": false,
    "requiresReview": false
  },
  "artifacts": [
    {
      "type": "ocr_pdf",
      "path": "App_Data/OcrArtifacts/.../documento.ocr.pdf",
      "hash": "..."
    }
  ],
  "errors": []
}
```

Regla: el DTO de salida debe ser estable aunque internamente cambie el motor OCR.

## Politica de retencion de artefactos

Politicas propuestas:

- `default`: conserva artefactos principales y elimina temporales.
- `success_minimal`: conserva solo PDF OCR/PDF-A y manifest.
- `failure_diagnostic`: conserva logs, archivos temporales relevantes y manifest.
- `audit_full`: conserva todos los artefactos para auditoria o soporte.

Reglas:

- Los artefactos tecnicos no deben quedar sin registro en `ra_ocr_artifact`.
- Los logs deben conservarse siempre en fallo.
- En exito masivo, evitar conservar temporales innecesarios.
- El hash del artefacto debe permitir detectar reutilizacion o reproceso.

## Mecanismo asincrono para documentos grandes

Los documentos grandes obligatorios no deben bloquear el flujo sin control. Se propone una cola logica basada en `ra_ocr_job`.

Flujo:

1. El consumidor solicita OCR.
2. Si el documento excede limites sincronos, se crea `ra_ocr_job` en estado `queued`.
3. Un worker especializado toma jobs `queued` o `retry_pending`.
4. El worker procesa por paginas, lotes o archivo completo segun perfil.
5. El resultado queda en `ready`, `low_quality`, `failed`, `too_large` o `pending_external_ocr`.
6. El consumidor consulta el reporte operativo o recibe evento de finalizacion si existe bus/evento.

Estados adicionales para asincronia:

- `queued`
- `processing`
- `retry_pending`
- `cancelled`
- `expired`
- `pending_external_ocr`

## Integracion con reportes operativos

El servicio debe exponer reportes por rango, estado, perfil, motor y consumidor.

Indicadores minimos:

- Total de documentos enviados a OCR.
- OCR listos.
- OCR fallidos.
- OCR pendientes.
- OCR con baja calidad.
- PDF/A exitosos.
- PDF/A fallidos.
- Documentos demasiado grandes.
- Tiempo promedio de procesamiento.
- Errores agrupados por `error_code`.

Consultas operativas deben poder filtrar por:

- `operation_id`
- `stable_source_id`
- `status`
- `provider`
- `profile_key`
- Fecha de creacion.
- Fecha de finalizacion.

## Permisos administrativos

La administracion OCR debe separarse de permisos de consumo.

Permisos sugeridos:

- `RA_OCR_CONFIG_ADMIN`: crear/editar motores y perfiles OCR.
- `RA_OCR_OPERADOR`: reintentar, cancelar o priorizar jobs OCR.
- `RA_OCR_CONSULTA`: consultar estados, reportes y artefactos permitidos.
- `RA_OCR_AUDITOR`: consultar configuracion historica, snapshots y diagnosticos.

Reglas:

- Solo administradores tecnicos deben modificar paths de binarios o proveedores externos.
- El consumidor funcional solo debe invocar OCR, no cambiar estrategia global.
- Toda ejecucion debe persistir snapshot de configuracion para auditoria.

## Diagrama de arquitectura

```text
                      +-----------------------------+
                      | Servicio consumidor          |
                      | ContextoHistorico           |
                      | DocumentExtraction          |
                      +--------------+--------------+
                                     |
                                     | ruta archivo + metadata minima
                                     v
+-----------------------------------------------------------------------+
|                         ra_ocr_service                                |
|                                                                       |
|  +-------------------+      +----------------------+                  |
|  | File Intake       | ---> | File Type Resolver   |                  |
|  | - path            |      | - pdf                |                  |
|  | - source id       |      | - image              |                  |
|  +-------------------+      | - office futuro      |                  |
|                             +----------+-----------+                  |
|                                        |                              |
|                                        v                              |
|                         +--------------+--------------+               |
|                         | OCR Profile Resolver         |               |
|                         | lee config ra_ocr_*          |               |
|                         +--------------+--------------+               |
|                                        |                              |
|              +-------------------------+-------------------------+    |
|              |                                                   |    |
|              v                                                   v    |
|  +-------------------------+                         +-------------------------+
|  | PDF OCR Processor       |                         | Image OCR Processor     |
|  | OCRmyPDF + Tesseract    |                         | Tesseract               |
|  | genera PDF con texto    |                         | genera texto/confianza  |
|  +------------+------------+                         +------------+------------+
|               |                                                   |            |
|               +-------------------------+-------------------------+            |
|                                         v                                      |
|                         +---------------+---------------+                      |
|                         | Text Quality Evaluator        |                      |
|                         | - texto suficiente            |                      |
|                         | - confianza OCR               |                      |
|                         | - texto corrupto              |                      |
|                         +---------------+---------------+                      |
|                                         |                                      |
|                                         v                                      |
|                         +---------------+---------------+                      |
|                         | Delivery Builder              |                      |
|                         | - ocr_pdf / pdfa_pdf          |                      |
|                         | - plain_text                  |                      |
|                         | - fragments                   |                      |
|                         | - quality_report              |                      |
|                         | - artifact_manifest           |                      |
|                         +---------------+---------------+                      |
|                                         |                                      |
+-----------------------------------------+--------------------------------------+
                                          |
                                          v
                    +---------------------+---------------------+
                    | Resultado estructurado                     |
                    | status, artifacts, text, fragments, quality|
                    +---------------------+---------------------+
                                          |
                                          v
        +---------------------------------+---------------------------------+
        | Persistencia / trazabilidad                                      |
        | ra_ocr_job                                                       |
        | ra_ocr_artifact                                                  |
        | ra_ocr_engine_config                                             |
        | ra_ocr_profile_config                                            |
        +---------------------------------+---------------------------------+
```

## Relacion con Contexto Historico

`ContextoHistorico.DocumentExtraction` debe consumir `IDocumentProcessingService`. OCR queda como servicio interno seleccionado por el orquestador cuando el documento sea PDF escaneado, PDF con texto corrupto o imagen.

Responsabilidades del consumidor:

- Resolver documentos del dominio.
- Enviar ruta y metadata minima al servicio OCR.
- Recibir resultado estructurado.
- Persistir fragmentos cuando el resultado sea `ready`.
- Marcar `pending_ocr`, `low_quality`, `failed` o `too_large` segun respuesta.
- Mostrar reporte operativo.

Responsabilidades del servicio OCR:

- Detectar tipo de archivo.
- Seleccionar perfil.
- Ejecutar motor.
- Generar artefactos.
- Evaluar calidad.
- Entregar resultado normalizado.
- Registrar trazabilidad `ra_ocr_` y devolver referencia para `ra_docproc_*`.

## Decisiones tecnicas actuales

- OCRmyPDF + Tesseract es la alternativa preferida para PDF a alto volumen.
- Tesseract directo aplica para imagenes.
- Los PDFs con capa corrupta deben procesarse con estrategia tipo `force_ocr`.
- La salida PDF/A debe ser configurable por perfil y registrarse como artefacto independiente.
- No se deben indexar fragmentos corruptos.
- Los documentos obligatorios demasiado grandes deben ir a flujo asincrono especializado, no fallar silenciosamente.
- El servicio debe quedar preparado para extenderse a APIs externas OCR sin cambiar el contrato del consumidor.

## Pendientes de diseno

- Validar DDL preliminar contra convenciones de migracion del proyecto.
- Definir si los paths de binarios quedan solo en `appsettings/env` o tambien en `ra_ocr_engine_config`.
- Definir si `fragments` se entregan desde OCR o si el consumidor conserva la fragmentacion final.
- Alinear worker OCR con el worker comun definido por Document Processing.
- Definir politica final de seguridad para acceso a artefactos OCR.
- Definir versionado de perfiles OCR y estrategia de rollback.


