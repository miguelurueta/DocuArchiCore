# identidad-entrada-solicitud Specification

## Purpose
TBD - created by archiving change scrum-431-agente-redactor-respuesta-contratos. Update Purpose after archive.
## Requirements
### Requirement: Identificador opcional de respuesta RQ-17
El contrato de contexto de solicitud MUST admitir `idRespuestaRadicado` como referencia opcional a `ra_respuesta_radicado.ID_RESPUESTA_RADICADO`, sin reemplazar los recorridos válidos de Radicación y Workflow ni equipararlo a una tarea, aprobación o idSolicitud genérico. Este requisito define comportamiento por implementar; no acredita un endpoint disponible.

#### Scenario: Referencia omitida
- **WHEN** una entrada válida de Radicación o Workflow omite idRespuestaRadicado o lo informa null
- **THEN** el servicio resuelve con las referencias existentes sin rechazar únicamente por esa ausencia

#### Scenario: Referencia válida informada
- **WHEN** se informa un idRespuestaRadicado positivo existente
- **THEN** el servicio verifica autorización y coherencia con las demás referencias antes de utilizar sus datos

#### Scenario: Referencia inválida o discordante
- **WHEN** el identificador no es válido, no existe, no está autorizado o contradice las demás referencias
- **THEN** la operación devuelve un rechazo controlado y no oculta el fallo seleccionando otra fila

#### Scenario: Radicado con varias filas candidatas
- **WHEN** la consulta por radicado obtiene varias filas de respuesta candidatas
- **THEN** el servicio aplica una regla de resolución acreditada o devuelve ambigüedad sin elegir arbitrariamente

#### Scenario: Regresión y contrato HTTP
- **WHEN** se implementa la referencia opcional en el endpoint
- **THEN** se prueban presencia y ausencia del campo, recorridos RA/WF existentes y errores HTTP serializados conforme a ERR-01..08, sin atribuir E2E a pruebas con dobles

