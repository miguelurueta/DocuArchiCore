# jira-scrum-299 Specification

## Purpose
TBD - created by archiving change scrum-299-agente-resp-context-history-extraccion-o. Update Purpose after archive.
## Requirements
### Requirement: OCR local extensible para contexto historico
El extractor documental historico SHALL exponer una abstraccion de OCR extensible e implementar un proveedor local inicial basado en Tesseract CLI/headless.

#### Scenario: OCR deshabilitado por configuracion
- **WHEN** un documento queda en `pending_ocr`
- **AND** el request solicita OCR
- **AND** OCR esta deshabilitado por configuracion
- **THEN** el documento permanece en `pending_ocr`
- **AND** no se persisten fragmentos nuevos
- **AND** se registra codigo operacional `CTX_HIST_OCR_DISABLED`

#### Scenario: Motor Tesseract no disponible
- **WHEN** OCR esta habilitado
- **AND** el ejecutable configurado no existe o no puede ejecutarse
- **THEN** el documento no queda `ready`
- **AND** el error operacional es `CTX_HIST_OCR_ENGINE_NOT_FOUND`
- **AND** la respuesta administrativa reporta el fallo sin exponer paths ni secretos.

### Requirement: Reprocesamiento controlado de pending_ocr
La API administrativa existente de `extraer-documentos` SHALL poder reprocesar documentos `pending_ocr` cuando el request incluya `includeOcr=true`, conservando permiso `gcor.ctxhist.index.operar`.

#### Scenario: OCR exitoso genera fragmentos validos
- **WHEN** un documento `pending_ocr` se procesa con `includeOcr=true`
- **AND** Tesseract retorna texto con calidad suficiente
- **THEN** el documento cambia a `ready`
- **AND** se persisten fragmentos con `stable_source_hash`, `fragment_id`, `fragment_hash`, `sequence`, `metadata_json` y `created_at`
- **AND** la metadata identifica proveedor OCR, idiomas, confianza y duracion.

#### Scenario: OCR sin texto util conserva pending_ocr
- **WHEN** OCR retorna texto vacio, corrupto o con baja confianza
- **THEN** el documento permanece en `pending_ocr`
- **AND** se limpian fragmentos previos del documento si existian
- **AND** no se persisten fragmentos corruptos.

### Requirement: Observabilidad OCR
El flujo SHALL registrar eventos operativos OCR en la infraestructura de eventos existente sin exponer texto OCR completo, rutas fisicas ni contenido documental.

#### Scenario: Eventos OCR por resultado
- **WHEN** se ejecuta OCR sobre un documento
- **THEN** se registra evento de inicio
- **AND** se registra evento de resultado con codigo estable para `ready`, baja confianza, sin texto, timeout, motor no encontrado o fallo general.

### Requirement: Backend update rules baseline
Backend update requests MUST follow repository, architecture and testing constraints defined in openspec/context/OPSXJ_BACKEND_RULES.md.

#### Scenario: Missing implementation constraints
- **WHEN** proposal/design/tasks are reviewed
- **THEN** they explicitly include route confirmation, interface policy, DI registration, AppResponses/try-catch and test requirements.

