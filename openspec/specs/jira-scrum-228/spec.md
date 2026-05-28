# jira-scrum-228 Specification

## Purpose
TBD - created by archiving change scrum-228-cierre-funcional-api-eliminar-documento. Update Purpose after archive.
## Requirements
### Requirement: Shared document active relation MUST block delete
La API de eliminación MUST bloquear la eliminación cuando exista relación activa de documento compartido para el documento objetivo.

#### Scenario: Shared active relation is detected
- **GIVEN** un documento con relación en `ra_cd_doumentos_gabinete_compartidos`
- **AND** el registro principal compartido existe activo
- **WHEN** el pipeline evalúa `DeleteSharedDocumentRule`
- **THEN** el resultado de la regla es `CanDelete=false`
- **AND** emite código funcional estable `DEL-BIZ-SHARED-ACTIVE`
- **AND** la respuesta final conserva `meta.status=business` y HTTP 409

### Requirement: Production + Radicado relation MUST block delete
La API de eliminación MUST bloquear la eliminación cuando exista relación producción+radicado activa para el documento.

#### Scenario: Production and radicado linked
- **GIVEN** un documento con `registro_producion_documental` asociado
- **AND** existe radicado relacionado para ese registro
- **WHEN** el pipeline evalúa `DeleteProductionRadicadoRule`
- **THEN** el resultado de la regla es `CanDelete=false`
- **AND** emite código funcional estable `DEL-BIZ-PRODUCTION-RADICADO-ACTIVE`
- **AND** la respuesta final conserva `meta.status=business` y HTTP 409

### Requirement: Rule ownership MUST be non-ambiguous
Cada causal de bloqueo MUST tener una sola regla dueña y un solo código funcional.

#### Scenario: Same causal evaluated by pipeline
- **GIVEN** una causal funcional específica (ej: shared active)
- **WHEN** se ejecuta el pipeline completo
- **THEN** solo una regla genera el bloqueo principal de esa causal
- **AND** no se generan códigos alternos para la misma causa

### Requirement: Error contract MUST be backward-compatible
La normalización de errores MUST preservar compatibilidad con consumidores actuales.

#### Scenario: Existing frontend consumes legacy fields
- **GIVEN** un cliente que solo lee `success/message/data/meta/errors`
- **WHEN** recibe respuestas de delete normalizadas
- **THEN** el cliente sigue operando sin cambios obligatorios
- **AND** cualquier nuevo campo (`errors[].code`, `meta.requestId`) se comporta como extensión opcional

### Requirement: HTTP and meta.status mapping MUST remain unchanged
El módulo delete MUST preservar semántica actual de estatus HTTP y `meta.status`.

#### Scenario: Business rule block
- **GIVEN** una restricción de negocio bloqueante
- **WHEN** se construye la respuesta en controller/use case
- **THEN** `meta.status=business`
- **AND** HTTP = 409

#### Scenario: Validation/runtime invalid
- **GIVEN** error de validación
- **WHEN** se construye la respuesta
- **THEN** `meta.status=validation`
- **AND** HTTP = 400

### Requirement: Technical details MUST be sanitized
Los mensajes técnicos MUST evitar exposición de rutas físicas o stacktrace al cliente.

#### Scenario: Physical delete failure
- **GIVEN** error en fase física
- **WHEN** se responde al cliente
- **THEN** el mensaje público no contiene path absoluto ni stacktrace
- **AND** el detalle completo queda en logging interno correlacionado por `requestId`

### Requirement: Post-commit physical failures MUST persist compensation evidence
Las fallas físicas post-commit MUST dejar evidencia persistente para reconciliación.

#### Scenario: Physical partial failure
- **GIVEN** commit DB exitoso y fallo de al menos un archivo físico
- **WHEN** corre compensación
- **THEN** se registra evidencia persistida (requestId, idAlmacen, gabinete, failedFiles, code, timestamp)
- **AND** la respuesta emite código `DEL-FS-COMPENSATION-PERSISTED` o `DEL-FS-COMPENSATION-FAILED`

### Requirement: XML índice expediente policy MUST be explicit
La política para XML de índice de expediente en delete MUST ser explícita y auditable.

#### Scenario: Delete impacts expediente index XML
- **GIVEN** documento con vínculo de expediente electrónico
- **WHEN** se completa fase delete
- **THEN** se aplica una política única definida (`update_or_regenerate` o `mark_for_reconciliation`)
- **AND** no queda estado ambiguo sin evidencia de operación

### Requirement: Final architecture documentation package MUST be delivered
El cambio MUST generar documentación final integral del componente delete en estructura `Arquitectura-Final`.

#### Scenario: Architecture package review
- **GIVEN** revisión técnica/auditoría
- **WHEN** se inspecciona `Docs/GestorDocumental/EliminarDocumento/StorageEngine/Arquitectura-Final/`
- **THEN** existen los documentos principales (arquitectura, secuencia, clases, estados, matriz reglas, catálogo errores, observabilidad, pruebas, runbook, ADR)
- **AND** incluyen diagramas Mermaid alineados a clases/servicios reales

### Requirement: Representative services MUST have individual architecture docs
Los servicios representativos del módulo MUST tener documentación individual de arquitectura.

#### Scenario: Individual component architecture check
- **GIVEN** el listado de componentes representativos del módulo
- **WHEN** se revisa el paquete documental final
- **THEN** cada componente incluye al menos responsabilidad, contrato I/O, dependencias, reglas, códigos de error y diagrama(s)
- **AND** se referencia su ruta exacta en el código fuente

