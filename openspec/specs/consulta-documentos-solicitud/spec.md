# consulta-documentos-solicitud Specification

## Purpose
TBD - created by archiving change scrum-431-agente-redactor-respuesta-contratos. Update Purpose after archive.
## Requirements
### Requirement: Adaptación interna del listado autorizado RQ-03
El adaptador interno MUST reutilizar IContextoDocumentalRadicadoService y IListaDocumentosRadicadosRepository, en ese orden, para los contextos de Radicación o Workflow ya definidos por esos contratos. Su entrada interna no decide el request HTTP ni admite un idSolicitud aislado.

#### Scenario: Contexto autorizado y listado disponible
- **WHEN** el resolutor entrega gabinete, campo RADICADO o ENLASE y radicado efectivos
- **THEN** el adaptador construye el request legacy con esos valores, paginación explícita, filtros estructurados vacíos y alcance documentsOnly, e invoca una vez SolicitaDocumentosRelacionadosAsync

#### Scenario: Contexto rechazado o incompleto
- **WHEN** la resolución rechaza el contexto, no entrega data o carece de los campos canónicos requeridos
- **THEN** el adaptador no consulta el listado y conserva el fallo de contexto o un rechazo de configuración controlado

### Requirement: Conservación interna de causa y cancelación
El adaptador MUST conservar los resultados legacy completos y las causas originales en memoria, excluirlos de JSON, y propagar la cancelación del consumidor sin convertirla en éxito o empty. Este requisito no certifica todavía ERR de la frontera HTTP pendiente.

#### Scenario: El repositorio devuelve fallo con diagnóstico
- **WHEN** SolicitaDocumentosRelacionadosAsync devuelve success=false con errores y diagnóstico interno
- **THEN** el adaptador devuelve fallo de lectura y conserva la misma instancia del resultado para la traducción posterior

#### Scenario: Una dependencia arroja excepción
- **WHEN** el resolutor o el listado arrojan una excepción distinta de cancelación
- **THEN** el adaptador conserva la excepción original y la etapa controlada en el resultado interno, sin copiar mensajes crudos a una respuesta pública

#### Scenario: Cancelación solicitada
- **WHEN** el token está cancelado antes de resolver o se cancela durante una dependencia
- **THEN** la operación propaga OperationCanceledException y no inicia las lecturas posteriores

### Requirement: Aislamiento de preparación y frontera pública
El adaptador MUST limitarse a resolución y listado. No registra DI HTTP en esta etapa, no inicia OCR ni indexación, no abre originales y no retorna datos como respuesta HTTP. Los totales legacy son candidatos internos: la futura API deberá acreditar ACL y cobertura antes de exponerlos.

#### Scenario: El adaptador conserva su responsabilidad interna
- **WHEN** solo se integra el adaptador interno
- **THEN** ese resultado interno no se publica directamente como contrato HTTP; la frontera y el servicio de solicitud componen el envelope y las pruebas con dobles no se reportan como E2E

