# jira-scrum-353 Specification

## Purpose
TBD - created by archiving change scrum-353-api-copiar-datos-consulta-previa. Update Purpose after archive.
## Requirements
### Requirement: Preparar copia de datos de radicado consultado
El sistema MUST exponer `POST /api/radicacion/consulta-previa/copiar-datos` para preparar campos copiables de un radicado origen hacia una plantilla destino sin guardar automaticamente ningun radicado.

#### Scenario: Copia exitosa con datos reales compatibles
- **GIVEN** un JWT valido con `defaulalias` y `usuarioid`
- **AND** un `radicadoOrigen` existente con `idPlantillaOrigen` y `idPlantillaDestino` compatibles
- **WHEN** frontend envia `radicadoOrigen`, plantillas, `tipoDestino` y `modo`
- **THEN** la API retorna `200 OK`
- **AND** retorna `AppResponses<ConsultaPreviaRadicadoCopiarDatosResponseDto>`
- **AND** `data.campos` contiene campos mapeados por nombre canonico
- **AND** `data.camposNoMapeados` es un array
- **AND** el endpoint no ejecuta inserts, updates ni deletes.

### Requirement: Excluir campos operativos y artefactos legacy
La API MUST excluir identificadores internos, consecutivos operativos y artefactos WebForms legacy del payload publico.

#### Scenario: Payload sin campos peligrosos
- **WHEN** la API prepara campos copiables
- **THEN** `data.campos` no contiene `radicado`, `codigoBarras`, `fechaRadicacion`, `idRadicado`, `idPlantilla`, `tipo`, `idExpedienteActual`, `idEstadoRadicado`, `idTarea` ni `acciones`
- **AND** el payload no contiene `Button_`, `Hidden_`, `FindControl`, `UpdatePanel`, `__doPostBack`, HTML ni SQL.

### Requirement: Detectar riesgo de sobrescritura
La API MUST informar si un campo copiable sobrescribe un valor existente enviado por frontend en `camposDestinoActuales`.

#### Scenario: Valor destino distinto al origen
- **GIVEN** `camposDestinoActuales` contiene un valor no vacio para un campo destino
- **AND** el valor origen preparado es distinto
- **WHEN** se prepara la copia
- **THEN** el campo retorna `sobrescribeValorExistente=true`
- **AND** la respuesta retorna `requiereConfirmacionSobrescritura=true`.

### Requirement: Errores funcionales catalogados
La API MUST retornar errores sanitizados con `requestId`, `Code`, `UserMessage` y `metaStatus` para validaciones y fallas controladas.

#### Scenario: Request invalido
- **WHEN** `radicadoOrigen`, plantillas, `tipoDestino`, `modo` o claims son invalidos
- **THEN** la API retorna `400` con codigo `CONSULTA_PREVIA_COPIAR_*` correspondiente.

#### Scenario: Radicado origen inexistente
- **WHEN** el radicado origen no existe para la plantilla/tipo solicitados
- **THEN** la API retorna `404` con `CONSULTA_PREVIA_COPIAR_RADICADO_ORIGEN_NOT_FOUND`.

#### Scenario: Sin campos compatibles
- **WHEN** no existe ningun campo visible compatible entre origen y destino
- **THEN** la API retorna `409` con `CONSULTA_PREVIA_COPIAR_SIN_CAMPOS_COMPATIBLES`.

### Requirement: Trazabilidad, arquitectura y pruebas reales
El cambio MUST cumplir `openspec/context/OPSXJ_BACKEND_RULES.md`, documentacion tecnica enterprise y E2E real obligatorio.

#### Scenario: Evidencia de validacion
- **WHEN** se revisa el ticket
- **THEN** existe documentacion en `Docs/Radicacion/ConsultaPrevia/Core/SCRUM-353-copiar-datos-radicado-consulta-previa/`
- **AND** existe E2E real en `Tools/e2e-agent/test/consultaPreviaRadicadoCopiarDatos.live.e2e.test.js`
- **AND** la evidencia registra radicado, plantillas, conteos, sobrescritura, negativos y no persistencia.

