# Servicio Office Extraction

## Cambios implementados

- SCRUM-310: [Modelo de datos y configuracion ra_office](../../DocumentProcessing/Office/Core/SCRUM-310-modelo-datos-configuracion-ra-office/01-Resumen.md)
- SCRUM-311: [Servicio interno de extraccion por formatos Office](../../DocumentProcessing/Office/Core/SCRUM-311-servicio-interno-extraccion-formatos/01-Resumen.md)
- SCRUM-312: [Artefactos, conversion PDF/PDF-A y retencion Office](../../DocumentProcessing/Office/Core/SCRUM-312-artefactos-conversion-pdf-pdfa-retencion/01-Resumen.md)
- SCRUM-313: [Worker asincrono, retry/cancelacion y reportes operativos](../../DocumentProcessing/Office/Core/SCRUM-313-worker-reportes-operativos/01-Resumen.md)
- SCRUM-314: [Integracion Office con Document Processing](SCRUM-314-integracion-document-processing-e2e-documentacion/01-Resumen.md)

## Proposito

Consolidar la arquitectura propuesta para un servicio de extraccion Office reutilizable dentro de DocuArchiCore. El servicio debe recibir desde el orquestador Document Processing una ruta fisica segura de un archivo Office-aplicable, procesarlo segun su tipo y entregar texto, calidad, artefactos y trazabilidad operativa a la capa superior.

Este servicio no debe mezclarse con OCR ni exponerse como API publica independiente. Office Extraction resuelve lectura textual y conversion controlada de documentos Office; OCR resuelve documentos digitalizados como PDF escaneado, PDF con capa textual corrupta e imagenes.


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
- Seleccionar Office Extraction solo cuando aplique.
- Reflejar artefactos especializados en `ra_docproc_artifact`.

Office Extraction es responsable solamente de:

- Extraer texto de documentos Office soportados.
- Convertir formatos legacy cuando el perfil lo permita.
- Generar artefactos Office/PDF/PDF-A cuando la politica documental lo exija.
- Registrar trazabilidad especializada en `ra_office_*`.

SCRUM-314 deja Office integrado como procesador interno de Document Processing. El routing comun selecciona `OFFICE` para formatos Office soportados, resuelve `temporary-upload`, `stored-document` y `physical-path`, y no crea endpoints Office publicos.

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
IOfficeExtractionService
```

Ningun modulo funcional debe decidir por su cuenta si invoca Office frente a OCR. Esa decision pertenece al orquestador comun.

## Estado actual detectado en codigo

Ruta actual:

`MiApp.Services/Service/GestionCorrespondencia/GestionRespuesta/AgentContext/ContextoHistorico/DocumentExtraction/Office`

Componentes existentes:

- `IRespuestaHistoricalOfficeTextExtractor`: contrato de extraccion textual Office.
- `RespuestaHistoricalOfficeTextExtractor`: implementacion para `.docx`, `.xlsx` y delegacion de `.doc` legacy.
- `IRespuestaHistoricalLegacyDocConverter`: contrato de conversion `.doc` legacy.
- `RespuestaHistoricalLibreOfficeDocConverter`: conversion `.doc` a `.docx` usando LibreOffice headless.
- `RespuestaHistoricalOfficeExtractionOptions`: configuracion de lectura Office, LibreOffice, timeouts, artefactos y limpieza.

Configuracion actual detectada:

- `EnableDocxExtraction`
- `EnableXlsxExtraction`
- `EnableLegacyDocConversion`
- `LibreOfficeExecutablePath`
- `ArtifactsRoot`
- `ConversionTimeoutSeconds`
- `MaxConvertedFileBytes`
- `CleanupArtifacts`

## Alcance funcional

Formatos objetivo iniciales:

- `.docx`: extraccion directa desde OpenXML/ZIP.
- `.xlsx`: extraccion directa con ClosedXML.
- `.doc`: conversion legacy a `.docx` mediante LibreOffice headless y extraccion posterior.

Formatos adicionales que deben quedar cubiertos en diseno:

- Word moderno: `.docx`, `.docm`, `.dotx`, `.dotm`.
- Word legacy/intercambio: `.doc`, `.rtf`, `.txt`.
- Excel moderno: `.xlsx`, `.xlsm`, `.xltx`, `.xltm`.
- Excel legacy/intercambio: `.xls`, `.csv`, `.tsv`.
- PowerPoint moderno: `.pptx`, `.pptm`, `.ppsx`, `.ppsm`, `.potx`, `.potm`.
- PowerPoint legacy: `.ppt`, `.pps`, `.pot`.
- OpenDocument: `.odt`, `.ott`, `.ods`, `.ots`, `.odp`, `.otp`.
- Salidas documentales generadas: `.pdf`, `.pdfa` como artefactos de entrega, no como entrada Office primaria.

Regla: que una extension este cubierta en diseno no significa que quede implementada en el primer incremento. Cada extension debe tener estrategia, dependencia, limites y estado operativo definido.

## Matriz de extensiones y estrategia

| Familia | Extensiones | Estrategia recomendada | Dependencia | Estado inicial |
| --- | --- | --- | --- | --- |
| Word OpenXML | `.docx`, `.docm`, `.dotx`, `.dotm` | Extraccion directa desde ZIP/OpenXML. Ignorar macros, leer texto/documento/header/footer. | .NET ZIP/XML | `ready` si hay texto valido |
| Word legacy | `.doc` | Convertir a `.docx` con LibreOffice headless y extraer como OpenXML. | LibreOffice opcional | `ready` o `conversion_failed` |
| Texto enriquecido | `.rtf` | Convertir a `.docx` o texto plano controlado. | LibreOffice opcional | `ready` o `unsupported` si no hay conversor |
| Texto plano | `.txt` | Lectura directa con deteccion de encoding y normalizacion. | .NET | `ready` |
| Excel OpenXML | `.xlsx`, `.xlsm`, `.xltx`, `.xltm` | Extraccion tabular con limites por hoja/fila/celda. No ejecutar macros. | ClosedXML/OpenXML | `ready` si hay datos utiles |
| Excel legacy | `.xls` | Convertir a `.xlsx` con LibreOffice o lector especializado si se aprueba. | LibreOffice opcional | `ready` o `conversion_failed` |
| Texto tabular | `.csv`, `.tsv` | Lectura directa delimitada, con limite de filas/columnas. | .NET | `ready` |
| PowerPoint OpenXML | `.pptx`, `.pptm`, `.ppsx`, `.ppsm`, `.potx`, `.potm` | Extraer texto de slides, notas y titulos desde OpenXML. No ejecutar macros. | OpenXML | `ready` o `low_text_quality` |
| PowerPoint legacy | `.ppt`, `.pps`, `.pot` | Convertir a `.pptx` o PDF/texto con LibreOffice. | LibreOffice opcional | `ready` o `conversion_failed` |
| OpenDocument texto | `.odt`, `.ott` | Extraer `content.xml` o convertir a `.docx`. | ZIP/XML o LibreOffice | `ready` |
| OpenDocument hoja | `.ods`, `.ots` | Extraer contenido tabular o convertir a `.xlsx`. | ZIP/XML o LibreOffice | `ready` |
| OpenDocument presentacion | `.odp`, `.otp` | Extraer texto de presentacion o convertir a `.pptx`. | ZIP/XML o LibreOffice | `ready` |
| PDF generado desde Office | `.pdf`, `.pdfa` | Solo como artefacto de salida Office; si entra como fuente debe ir al orquestador PDF/OCR. | LibreOffice/PDF policy | `artifact` |

Estados recomendados para extensiones no implementadas:

- `unsupported`: extension reconocida por diseno pero sin implementacion habilitada.
- `converter_unavailable`: requiere LibreOffice u otro conversor no configurado.
- `conversion_failed`: conversor disponible, pero fallo la conversion.
- `low_text_quality`: se obtuvo texto, pero no cumple calidad minima.
- `pending_ocr_embedded_image`: el archivo parece contener imagenes escaneadas sin texto util.
## Fuera de alcance

No corresponde a este servicio:

- OCR sobre PDF escaneado.
- OCR sobre imagenes.
- OCR sobre PDF con capa textual corrupta.
- Calculo de confianza OCR.
- Generacion de PDF OCR mediante OCRmyPDF.

Si un documento Office contiene imagenes escaneadas embebidas, el servicio Office puede detectar baja calidad textual o ausencia de texto, pero el tratamiento OCR debe delegarse a un flujo especializado posterior.

## Contrato de entrada

Entrada minima propuesta:

```json
{
  "operationId": "ctx-hist-office-20260626-001",
  "stableSourceId": "historico:principal:615:IMP03GESTIONTMP:5722",
  "filePath": "D:/ruta/documento.docx",
  "fileExtension": ".docx",
  "requestedProfileKey": null,
  "maxChars": 120000,
  "metadata": {
    "idRespuestaRadicado": 615,
    "gabinete": "IMP03GESTIONTMP",
    "idDocumento": 5722
  }
}
```

Reglas:

- Document Processing envia ruta fisica segura y metadata normalizada.
- El servicio valida aplicabilidad Office y resuelve estrategia segun extension y perfil `ra_office_`.
- El consumidor funcional no debe enviar comandos LibreOffice ni detalles internos de conversion. Document Processing puede enviar `requestedProfileKey`, pero la estrategia final queda gobernada por `ra_office_`.

## Entregas oficiales

Tipos de entrega:

- `plain_text`: texto extraido y normalizado.
- `structured_text`: texto con separadores por hoja, seccion o bloque cuando aplique.
- `converted_docx`: artefacto `.docx` generado desde `.doc` legacy.
- `converted_pdf`: artefacto PDF si el perfil requiere preservacion consultable.
- `converted_pdfa`: artefacto PDF/A si el perfil documental lo exige.
- `quality_report`: calidad textual, longitud, vacios, truncamiento y errores.
- `artifact_manifest`: listado de artefactos generados, logs, hashes y rutas.

## Estados operativos

Estados esperados:

- `ready`: extraccion textual valida.
- `unsupported`: extension no soportada, reconocida pero no implementada, o extractor deshabilitado.
- `failed`: fallo tecnico de lectura o conversion.
- `too_large`: archivo original o convertido excede limites.
- `conversion_failed`: LibreOffice no genero salida valida.
- `conversion_timeout`: conversion excedio timeout.
- `low_text_quality`: texto extraido insuficiente o inutil.
- `pending_ocr_embedded_image`: posible contenido escaneado embebido que requiere OCR posterior.
- `skipped_duplicate`: fuente fisica ya cubierta por otra entrada del lote.

## Separacion con OCR

```text
Document Processing Orchestrator
- Resuelve tipo de archivo.
- Decide ruta de procesamiento.
- Unifica resultado para el consumidor.

Office Extraction Service
- docx
- xlsx
- doc legacy via LibreOffice a docx
- conversion Office opcional a PDF/PDF-A

OCR Service
- pdf escaneado
- pdf con texto corrupto
- imagenes
- PDF/A como politica de entrega OCR
```

Reglas de integracion:

- Si `.docx`, `.xlsx` o `.doc` convertido entregan texto valido, no se invoca OCR.
- Si `.doc` se convierte correctamente a `.docx`, se extrae texto con el extractor Office.
- Si el documento Office requiere PDF/PDF-A como evidencia, esa conversion debe ser politica de entrega Office, no OCR.
- Si el contenido textual es insuficiente y se sospechan imagenes escaneadas embebidas, se debe marcar alerta y delegar a un flujo especializado.

## Modelo propuesto `ra_office_`

Office Extraction debe tener su propio modelo de configuracion y trazabilidad. No debe usar `ra_ocr_` salvo que delegue explicitamente un artefacto a OCR.

Tablas base propuestas:

- `ra_office_engine_config`
- `ra_office_profile_config`
- `ra_office_job`
- `ra_office_artifact`

### `ra_office_engine_config`

Responsabilidad: registrar motores y herramientas de extraccion/conversion Office.

Contenido sugerido:

- `engine_key`
- `provider`: `OpenXmlDirect`, `ClosedXmlDirect`, `LibreOfficeHeadless`
- `display_name`
- `executable_config_json`
- `timeout_seconds`
- `is_active`

Nota: la ruta de LibreOffice puede permanecer en `appsettings/env` por seguridad. Si se guarda en DB, debe ser administracion tecnica restringida.

### `ra_office_profile_config`

Responsabilidad: definir perfiles por extension y politica de entrega.

Contenido sugerido:

- Motor asociado.
- Extension aplicable.
- Extraccion habilitada.
- Conversion legacy habilitada.
- Maximo de caracteres.
- Maximo de hojas/filas/celdas para Excel.
- Maximo de archivo convertido.
- Timeout de conversion.
- Politica de artefactos.
- Modo de salida documental: `none`, `docx`, `pdf`, `pdfa`.
- Version PDF/A si aplica.
- Accion ante fallo de conversion.

### `ra_office_job`

Responsabilidad: registrar cada procesamiento Office.

Contenido sugerido:

- `operation_id`
- `stable_source_id`
- `input_file_path`
- `input_file_hash`
- `input_file_size_bytes`
- `profile_config_id`
- `provider`
- `status`
- `text_length`
- `sheet_count`
- `page_count`
- `converted_file_path`
- `attempt_count`
- `error_code`
- `error_message`
- `selected_config_json`
- `started_at`
- `finished_at`

### `ra_office_artifact`

Responsabilidad: registrar artefactos generados por lectura o conversion Office.

Tipos de artefacto:

- `converted_docx`
- `converted_pdf`
- `converted_pdfa`
- `plain_text`
- `stdout_log`
- `stderr_log`
- `conversion_manifest`
- `quality_report`

## DDL preliminar

```sql
CREATE TABLE ra_office_engine_config (
  id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  engine_key VARCHAR(80) NOT NULL,
  provider VARCHAR(60) NOT NULL,
  display_name VARCHAR(160) NOT NULL,
  timeout_seconds INT NOT NULL DEFAULT 60,
  executable_config_json LONGTEXT NULL,
  is_active TINYINT(1) NOT NULL DEFAULT 1,
  created_at DATETIME NOT NULL,
  updated_at DATETIME NULL,
  PRIMARY KEY (id),
  UNIQUE KEY ux_ra_office_engine_key (engine_key),
  KEY ix_ra_office_engine_provider (provider),
  KEY ix_ra_office_engine_active (is_active)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

CREATE TABLE ra_office_profile_config (
  id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  profile_key VARCHAR(100) NOT NULL,
  engine_config_id BIGINT UNSIGNED NOT NULL,
  file_extensions VARCHAR(300) NOT NULL,
  enable_text_extraction TINYINT(1) NOT NULL DEFAULT 1,
  enable_legacy_conversion TINYINT(1) NOT NULL DEFAULT 0,
  max_chars INT NOT NULL DEFAULT 120000,
  max_worksheets INT NULL,
  max_rows_per_sheet INT NULL,
  max_cells_per_row INT NULL,
  max_converted_file_bytes BIGINT UNSIGNED NULL,
  conversion_timeout_seconds INT NOT NULL DEFAULT 60,
  output_document_mode VARCHAR(20) NOT NULL DEFAULT 'none',
  pdfa_version VARCHAR(20) NULL,
  conversion_failure_action VARCHAR(40) NOT NULL DEFAULT 'fail_job',
  artifact_policy VARCHAR(60) NOT NULL DEFAULT 'default',
  is_active TINYINT(1) NOT NULL DEFAULT 1,
  created_at DATETIME NOT NULL,
  updated_at DATETIME NULL,
  PRIMARY KEY (id),
  UNIQUE KEY ux_ra_office_profile_key (profile_key),
  KEY ix_ra_office_profile_engine (engine_config_id),
  CONSTRAINT fk_ra_office_profile_engine FOREIGN KEY (engine_config_id)
    REFERENCES ra_office_engine_config (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

CREATE TABLE ra_office_job (
  id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  operation_id VARCHAR(120) NOT NULL,
  stable_source_id VARCHAR(300) NOT NULL,
  input_file_path VARCHAR(1000) NOT NULL,
  input_file_hash CHAR(64) NULL,
  input_file_size_bytes BIGINT UNSIGNED NULL,
  profile_config_id BIGINT UNSIGNED NULL,
  provider VARCHAR(60) NOT NULL,
  status VARCHAR(40) NOT NULL,
  text_length INT NULL,
  sheet_count INT NULL,
  page_count INT NULL,
  converted_file_path VARCHAR(1000) NULL,
  attempt_count INT NOT NULL DEFAULT 0,
  error_code VARCHAR(100) NULL,
  error_message LONGTEXT NULL,
  selected_config_json LONGTEXT NULL,
  started_at DATETIME NULL,
  finished_at DATETIME NULL,
  created_at DATETIME NOT NULL,
  updated_at DATETIME NULL,
  PRIMARY KEY (id),
  KEY ix_ra_office_job_operation (operation_id),
  KEY ix_ra_office_job_source (stable_source_id),
  KEY ix_ra_office_job_status (status),
  KEY ix_ra_office_job_profile (profile_config_id),
  CONSTRAINT fk_ra_office_job_profile FOREIGN KEY (profile_config_id)
    REFERENCES ra_office_profile_config (id)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

CREATE TABLE ra_office_artifact (
  id BIGINT UNSIGNED NOT NULL AUTO_INCREMENT,
  office_job_id BIGINT UNSIGNED NOT NULL,
  artifact_type VARCHAR(60) NOT NULL,
  artifact_path VARCHAR(1000) NOT NULL,
  artifact_hash CHAR(64) NULL,
  size_bytes BIGINT UNSIGNED NULL,
  mime_type VARCHAR(120) NULL,
  retention_policy VARCHAR(60) NOT NULL DEFAULT 'default',
  created_at DATETIME NOT NULL,
  PRIMARY KEY (id),
  KEY ix_ra_office_artifact_job (office_job_id),
  KEY ix_ra_office_artifact_type (artifact_type),
  KEY ix_ra_office_artifact_hash (artifact_hash),
  CONSTRAINT fk_ra_office_artifact_job FOREIGN KEY (office_job_id)
    REFERENCES ra_office_job (id) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8;
```

## Politica de calidad textual

Validaciones minimas:

- Texto no vacio.
- Longitud minima configurable.
- Truncamiento registrado cuando se alcanza `max_chars`.
- Deteccion de texto corrupto o caracteres de control.
- Para Excel, reporte de hojas leidas y limites aplicados.
- Para DOC legacy, registrar si hubo conversion previa.

## Politica de artefactos

Politicas propuestas:

- `default`: conserva artefactos principales y elimina temporales.
- `success_minimal`: conserva solo texto/manifest o conversion final requerida.
- `failure_diagnostic`: conserva logs y metadata de conversion.
- `audit_full`: conserva todos los artefactos para auditoria.

La limpieza de artefactos temporales debe ser configurable por perfil y no debe borrar diagnosticos de fallo.

## Integracion con Document Processing

El consumidor funcional no debe llamar directamente OCR u Office por extension dispersa. Document Processing decide:

```text
.pdf con texto valido -> extractor PDF normal
.pdf escaneado/corrupto -> OCR Service
.imagen -> OCR Service
.docx/.xlsx/.doc -> Office Extraction Service
otro -> unsupported
```

Document Processing debe normalizar la salida para Contexto Historico u otros consumidores y reflejar artefactos en `ra_docproc_artifact`.

## Permisos administrativos

Permisos sugeridos:

- `RA_OFFICE_CONFIG_ADMIN`: administrar motores y perfiles Office.
- `RA_OFFICE_OPERADOR`: reintentar o cancelar conversiones Office.
- `RA_OFFICE_CONSULTA`: consultar estados y artefactos permitidos.
- `RA_OFFICE_AUDITOR`: consultar snapshots de configuracion y diagnosticos.

## Decisiones tecnicas actuales

- Reutilizar el extractor Office existente.
- Mantener LibreOffice como dependencia opcional para `.doc` legacy.
- No mover configuraciones Office a `ra_ocr_`.
- Definir `ra_office_` como modelo separado si se requiere trazabilidad/configuracion operativa en base de datos.
- Permitir PDF/PDF-A como entrega Office solo por politica documental, no por OCR.

## Pendientes de diseno

- Validar si se requiere implementar `ra_office_` ahora o solo documentarlo para una fase posterior.
- Definir si LibreOffice path queda solo en `appsettings/env` o tambien en `ra_office_engine_config`.
- Definir si conversion Office a PDF/PDF-A entra en el primer alcance.
- Definir calidad minima por tipo Office.`r`n- Priorizar implementacion por extension: primero `.docx`, `.xlsx`, `.doc`, luego `.txt`, `.csv`, `.tsv`, `.rtf`, `.xls`, `.pptx`, `.odt`, `.ods`, `.odp`, y finalmente formatos legacy de presentacion.
- Definir reportes operativos compartidos desde `ra_docproc_*`, manteniendo detalle especializado en `ra_office_*`.
- `ra_docproc_` ya queda definido en `ServicioDocumentProcessing`; este documento debe mantenerse sincronizado con esa capa superior.


