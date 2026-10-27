# jira-scrum-450 Specification

## Purpose
TBD - created by archiving change scrum-450-01-ocr-almacenamiento-politica-identidad. Update Purpose after archive.
## Requirements
### Requirement: RQ-01 Reutilización y alcance
The implementation MUST satisfy the following SCRUM-450 constraint: Reutilizar ra_docproc_job, ra_docproc_artifact, ra_docproc_event, motores/perfiles OCR y lector existente. La intención durable administra admisión/confirmación/versionado y futura entrega al menos una vez hacia jobs existentes, nunca una segunda cola de ejecución. No implementar disparo, procesamiento, worker, adaptador Solicitud, backfill, React ni API pública en esta fase.

#### Scenario: Acceptance RQ-01
- **WHEN** Se persiste una intención
- **THEN** La ejecución se referencia mediante jobs existentes y no se registra otro worker

#### Scenario: No production activation
- **WHEN** SCRUM-450 is integrated
- **THEN** storage does not dispatch OCR, no extra worker starts and no public HTTP contract changes

### Requirement: RQ-02 Identidad técnica y procesamiento por gabinete
The implementation MUST process by effective base/cabinet policy independently of the storing, owning or assigned user. Identity MUST include server-configured stable base scope, canonical cabinet and positive document ID; the server MUST resolve connection aliases from configured mappings.

#### Scenario: Different users same document
- **WHEN** different users originate work for the same cabinet/document/content/profile
- **THEN** identity and processing eligibility are identical and no per-user extraction is created

#### Scenario: Base or cabinet isolation
- **WHEN** idDocumento is equal across different configured bases or canonical cabinets
- **THEN** identity and queries remain distinct

#### Scenario: Unknown server scope
- **WHEN** alias is absent from configured connections or has no stable server scope mapping, or cabinet cannot be resolved unambiguously from metadata
- **THEN** the identity resolver fails without reading document content or trusting a client alias/path

### Requirement: RQ-03 Política y pausa independiente
The implementation MUST satisfy the following SCRUM-450 constraint: Base ausente = disabled. Gabinete inherit/enabled/disabled: respectivamente hereda base, habilita o deshabilita. Perfil efectivo de gabinete si se especifica, en otro caso base. Perfil debe existir/estar activo; límites efectivos nunca exceden los límites técnicos del perfil. Sin perfil válido, enabled es configuración inválida. Actualización incrementa revision y escribe auditoría en la misma transacción; snapshot de revisiones/perfil/versiones/límites inmutable por intención. Pausa base o gabinete suspende pendientes, no borra trabajo dispatched/completed; reanudar no descubre históricos. No cambiar Enabled del hosted service.

#### Scenario: Acceptance RQ-03
- **WHEN** No existe configuración o se combinan herencia/overrides y pausa
- **THEN** Por defecto no se procesa; la tabla de combinaciones y la reanudación sin backfill se cumplen

#### Scenario: Invalid profile
- **WHEN** effective enablement is true but no active valid profile exists
- **THEN** admission fails validation without creating ready work

#### Scenario: Pause and resume
- **WHEN** base or cabinet is paused or disabled and later resumed
- **THEN** pending work is suspended, running work is retained and resume creates no historical backfill

#### Scenario: Concurrent policy update
- **WHEN** two writers use the same expected policy revision
- **THEN** one update and its audit commit; the stale writer does not overwrite it

### Requirement: RQ-04 Persistencia y migración compatible
The implementation MUST satisfy the following SCRUM-450 constraint: Tras inventario sin equivalente en código/DDL versionado, proponer ra_docproc_storage_policy, policy_audit, manifest, manifest_file, intent, extraction_link y retention_reference. Diccionario y restricciones en documentación del SCRUM. InnoDB, utf8; SHA-256 y estados ascii_bin; snapshots LONGTEXT, DATETIME UTC sin precisión fraccional. No JSON nativo, CHECK ni sintaxis reciente. SQL de creación exclusiva exige inventario de colisiones previo; rollback guardado se niega ante datos poblados/dependencias no reconocidas y no elimina tablas anteriores DocumentProcessing/OCR. No ejecutar migraciones sobre una base compartida. El inventario de código no certifica esquema desplegado.

#### Scenario: Acceptance RQ-04
- **WHEN** Se aplica/revierte la migración en una base aislada compatible
- **THEN** Los objetos de integración se crean/revierten con datos ajenos preservados y recuperación durable tras reinicio

#### Scenario: Durable recovery
- **WHEN** a transaction commits and the application restarts
- **THEN** intent identity, snapshot, state and scheduling metadata remain recoverable

#### Scenario: Guarded rollback
- **WHEN** integration tables contain data or dependencies are not recognized
- **THEN** rollback refuses destructive deletion and preserves unrelated objects

### Requirement: RQ-05 Estados y actualización condicional
The implementation MUST satisfy the following SCRUM-450 constraint: waiting_physical_confirmation, ready, paused, dispatched, completed, failed, cancelled y obsolete son estados de integración. La matriz del documento Diagramas/03-Estados.md gobierna transiciones. Actualizar con id + identidad + estado esperado + revision; cero filas = conflicto. No renombrar estados OCR existentes. Lease, attempts y next_attempt_at se persisten para fases posteriores; no ejecutan despacho en SCRUM-450.

#### Scenario: Acceptance RQ-05
- **WHEN** Una transición no figura en la matriz o su revisión esperada está vencida
- **THEN** No se modifica la intención; ready exige confirmación física y manifiesto estable

#### Scenario: Physical confirmation required
- **WHEN** physical confirmation or a stable complete manifest is absent
- **THEN** waiting work cannot become ready or dispatched

#### Scenario: Stale state update
- **WHEN** two updates compete on the same expected state and revision
- **THEN** only the winning conditional update changes the row

### Requirement: RQ-06 Unicidad y serialización canónica
The implementation MUST satisfy the following SCRUM-450 constraint: Codificación v1: UTF-8 estricto sin BOM; campos de texto NFC precedidos de longitud UInt32 big-endian en bytes; enteros positivos con representación decimal invariante dentro del campo; nulos diferenciados de vacío. SHA-256 en hexadecimal lowercase. Clave de intención contiene ámbito completo, gabinete, idDocumento, content_version, operation, profile_key, profile_version y extractor_version. No requestId, hora ni versión de política; cambios efectivos de extracción se reflejan en profile_version. UNIQUE(dedupe_key) completo; solo error específico de duplicado provoca relectura y comparación de bytes canónicos originales. Colisión con identidad distinta = conflicto controlado. Índices estado/next_attempt_at/id y ámbito/gabinete/documento. No SKIP LOCKED ni promesa de exactamente una vez.

#### Scenario: Acceptance RQ-06
- **WHEN** Transacciones concurrentes registran la misma clave o existe un conflicto de digest
- **THEN** Hay una intención para identidades equivalentes; identidad diferente nunca se acepta como el mismo trabajo

#### Scenario: Digest collision
- **WHEN** the unique digest matches but original canonical bytes differ
- **THEN** the conflict is not treated as an equivalent existing intent

#### Scenario: Materialize a duplicate pending intent
- **WHEN** background preparation finds a canonical intent with the same complete identity
- **THEN** the pending admission is reconciled as obsolete with duplicate_of_id and its evidence is preserved

### Requirement: RQ-07 Manifiesto completo y versiones
The implementation MUST satisfy the following SCRUM-450 constraint: Archivo confirmado = ordinal estable + logical_file_id + SHA-256 individual + tamaño. Ordenar por ordinal y logical_file_id ordinal; rechazar conjunto vacío, duplicados, hashes inválidos y tamaños negativos. ContentVersion deriva del manifiesto completo, sin rutas ni timestamps. ProfileVersion = digest de configuración efectiva de perfil/motor; ExtractorVersion = identificador explícito de implementación/configuración. Cambiar perfil/extractor cambia identidad de extracción aunque el contenido sea igual. Preparación futura fuera de HTTP captura token del conjunto confirmado, calcula hashes y revalida token/listado; cambio descarta preparación y conserva espera. Esta fase implementa cálculo puro/persistencia, no lectura de archivos en almacenamiento HTTP.

#### Scenario: Acceptance RQ-07
- **WHEN** Cambia el orden de enumeración o se agrega/retira/modifica archivo o perfil
- **THEN** Enumerar igual conjunto conserva versión; cambios relevantes generan nueva identidad y conservan versiones previas

#### Scenario: Changed set during preparation
- **WHEN** the confirmed file set changes while hashes are prepared outside HTTP
- **THEN** the prepared manifest is discarded and cannot make the intent ready

#### Scenario: Invalid manifest
- **WHEN** the set is empty or contains duplicate logical IDs/ordinals, invalid hashes or negative sizes
- **THEN** validation rejects it without persisting ready work

#### Scenario: Changed extraction configuration
- **WHEN** content bytes stay unchanged but effective profile or extractor version changes
- **THEN** extraction deduplication identity changes while the prior version remains retained

### Requirement: RQ-08 Contratos previstos y ERR-01..08
The implementation MUST satisfy the following SCRUM-450 constraint: Documentar propuestas bajo api/document-processing siguiendo AppResponses<T> y reglas reales del módulo; no crear controllers ni DTOs públicos en esta fase. Diseño de autorización depende de D-02 y no puede declararse congelado antes de resolverlo. Aplicar Docs/Architecture/Core/REGLA-DIAGNOSTICO-ERRORES-API.md a futuras fronteras HTTP y sus productores. apiErrorReview.scope=not_applicable solo tras demostrar que diff interno no modifica errores/contratos HTTP existentes; no alegar cumplimiento runtime por prompt-review/build.

#### Scenario: Acceptance RQ-08
- **WHEN** Una fase futura implementa las rutas previstas
- **THEN** Exige ERR-01..08 y pruebas HTTP serializadas Production de sanitización, propagación de causa, correlación y compatibilidad

#### Scenario: Existing HTTP compatibility
- **WHEN** the internal phase is reviewed
- **THEN** existing message, Code and HTTP status semantics remain unchanged and apiErrorReview applicability is justified by the actual diff

### Requirement: RQ-09 Retención y revocación
The implementation MUST satisfy the following SCRUM-450 constraint: Vincular extracción por versión/archivo con jobs/artefactos existentes, sin duplicar texto. Referencias consumidoras opacas en retention_reference; vínculos restrictivos, sin purga silenciosa ni TTL inventado. Verificar tipos/engine reales antes de FK a ra_docproc_job/ra_docproc_artifact; protección debe impedir su borrado en cascada cuando hay referencias. Reextracción genera nueva versión y conserva anterior; liberar referencia es explícito y auditado. Retener por auditoría no autoriza leer: el futuro lector debe comprobar acceso vigente y borrado del documento. No modificar lector actual ni prometer revocación desplegada en esta fase.

#### Scenario: Acceptance RQ-09
- **WHEN** Se retiene extracción referenciada y después se revoca acceso o se borra documento
- **THEN** La referencia no se purga silenciosamente y no habilita lectura del contenido retenido

#### Scenario: Versioned reextraction
- **WHEN** a referenced document is reextracted
- **THEN** a new extraction version/link is created without overwriting the retained predecessor

#### Scenario: Restrictive deletion
- **WHEN** a delete would remove a job or artifact still referenced by retained extraction
- **THEN** the operation cannot silently cascade away the retained evidence

### Requirement: SCRUM-450 evidence and repository rules
The implementation MUST keep Jira traceability, follow openspec/context/OPSXJ_BACKEND_RULES.md and provide SCRUM-specific documentation, commits and sanitized results of executed tests.

#### Scenario: Database verification unavailable
- **WHEN** no isolated compatible database is available
- **THEN** migration, rollback and concurrency remain unverified; mocks or build alone do not complete acceptance

### Requirement: Future operational administration contracts
The phase MUST define retry, backfill and operation status/resume contracts for later phases without implementing endpoints or execution in SCRUM-450. Administrative permission MUST NOT become a per-user processing restriction.

#### Scenario: Equivalent manual retry requests
- **WHEN** the same idempotency key and payload are submitted for a recoverable failed current intent
- **THEN** future API returns the same accepted operation rather than duplicate extraction; stale revision or changed payload returns 409

#### Scenario: Paused or resumed backfill
- **WHEN** a cabinet backfill is paused and resumed
- **THEN** future execution respects policy and resumes a durable checkpoint without rediscovering completed work

