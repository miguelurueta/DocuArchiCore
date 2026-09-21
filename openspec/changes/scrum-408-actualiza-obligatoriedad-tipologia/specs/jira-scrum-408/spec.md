## References

- Jira SCRUM-408.
- `openspec/context/OPSXJ_BACKEND_RULES.md`.
- `openspec/context/multi-repo-context.md`.
- `Docs/GestorDocumental/TipologiasDocumentales/Core/SCRUM-393-obligatoriedad-tipologias-documentales/`.
- `Docs/Architecture/GestorDocumental/TipologiasDocumentales/Core/contextos-explicitos-extensibles/`.

## MODIFIED Requirements

### Requirement: RQ-01 Compatibilidad con SCRUM-393

El sistema MUST conservar la forma publica V1 y V2, la politica `RequiereTipologia`, las banderas `Obligatorio`/`Unico`, la deduplicacion conservadora y el ID canonico entregados por SCRUM-393.

#### Scenario: V1 conserva arreglo

- **WHEN** se consulta sin `versionContrato=2`
- **THEN** `data` es un arreglo compatible con el contrato vigente

#### Scenario: V2 conserva objeto

- **WHEN** se consulta con `versionContrato=2`
- **THEN** `data` contiene `requiereTipologia`, `contextoSolicitado`, `contextoResuelto`, `fuenteConfiguracion` y `tipologias`

### Requirement: RQ-02 Contexto autoritativo

El sistema MUST seleccionar la resolucion exclusivamente por el `contexto` declarado y MUST NOT inferir `WORKFLOW` por la presencia de identificadores Workflow.

#### Scenario: Radicacion conserva identidad con IDs Workflow

- **GIVEN** `contexto=RADICACION`, tramite y direccion validos
- **AND** el request tambien contiene `idTareaWf` e `idRutaWf`
- **WHEN** se resuelve el catalogo
- **THEN** se usa la estrategia Radicacion
- **AND** `contextoResuelto` es `RADICACION`

#### Scenario: Contexto desconocido

- **WHEN** el literal no corresponde a una estrategia registrada
- **THEN** retorna `400` con `AppResponses`, codigo funcional y `requestId`

### Requirement: RQ-03 Radicacion V2 con direccion explicita

`RADICACION` V2 MUST requerir `idTipoTramite > 0` y una direccion canonica entrante o saliente; MUST NOT asumir entrada ante ausencia o valor invalido.

#### Scenario: Direccion ausente

- **WHEN** se consulta Radicacion V2 sin `tipoPlantillaTramite`
- **THEN** retorna `400`
- **AND** no consulta repositories de Workflow ni de tramite

#### Scenario: Direcciones validas

- **WHEN** se consulta con direccion entrante o saliente canonica
- **THEN** selecciona la relacion de configuracion correspondiente

### Requirement: RQ-04 Compatibilidad Workflow

`WORKFLOW` MUST conservar la resolucion por `idTareaWf` de SCRUM-304/309. `idRutaWf` MAY omitirse; si se envia MUST coincidir con la ruta persistida de la tarea.

#### Scenario: Ruta omitida

- **WHEN** se envia tarea valida sin ruta
- **THEN** el backend resuelve la ruta y el tipo de tramite

#### Scenario: Ruta contradictoria

- **WHEN** la ruta enviada no coincide con la tarea
- **THEN** retorna `400` con el codigo funcional vigente

## ADDED Requirements

### Requirement: RQ-05 Gestion Respuesta explicita

El sistema MUST reconocer `GESTION_RESPUESTA` como contexto funcional propio. MUST usar `idTareaWf` como clave minima y MAY aceptar `idRutaWf` como pista verificable. MUST NOT exigir `idRespuestaRadicado`.

#### Scenario: Gestion Respuesta valida

- **WHEN** se envia `contexto=GESTION_RESPUESTA`, tarea valida y V2
- **THEN** resuelve ruta, tramite, politica y tipologias mediante providers existentes
- **AND** ambos contextos de respuesta son `GESTION_RESPUESTA`

#### Scenario: Gestion Respuesta incompleta

- **WHEN** falta una tarea valida
- **THEN** retorna `400` sin consultar la configuracion de tipologias

#### Scenario: Pista de ruta inconsistente

- **WHEN** la ruta enviada contradice la ruta persistida de la tarea
- **THEN** retorna `400` sanitizado

### Requirement: RQ-06 Estrategias extensibles

Cada contexto MUST encapsular identificacion, validacion y resolucion en una estrategia registrada por DI. Agregar un contexto nuevo MUST NOT requerir modificar el controller ni estrategias existentes.

#### Scenario: Seleccion unica

- **WHEN** el coordinador recibe un contexto conocido
- **THEN** ejecuta exactamente una estrategia

#### Scenario: Registro duplicado

- **WHEN** existen dos estrategias para el mismo contexto
- **THEN** la composicion falla de forma determinista antes de atender requests

### Requirement: RQ-07 Reutilizacion de persistencia

La implementacion MUST reutilizar las operaciones parametrizadas actuales para tramite, politica, tarea, ruta y tipo de tramite. Cualquier operacion nueva MUST usar `DapperCrudEngine` y `QueryOptions` y MUST preservar el ID `tipo_doc_series.Id_Tipo_Doc_Series`.

#### Scenario: Gestion Respuesta reutiliza provider

- **WHEN** la tarea se resuelve al mismo tramite usado por Workflow
- **THEN** no se duplica SQL para obtener politica o tipologias

### Requirement: RQ-08 Contextos existentes sin regresion

`PRODUCCION`, `TRD_SERIE`, `TRD_SUBSERIE` y `MIGRACION` MUST conservar parametros, listados y semantica de SCRUM-393 sin inventar reglas de obligatoriedad.

#### Scenario: Contexto sin reglas de tramite

- **WHEN** se consulta cualquiera de esos contextos en V2
- **THEN** conserva `RequiereTipologia=false`, banderas individuales falsas y fuente no aplicable

### Requirement: RQ-09 Errores y observabilidad seguros

Todos los fallos MUST usar el catalogo/factory existente, incluir `requestId`, codigo funcional y mensaje de usuario, y MUST NOT exponer SQL, rutas, secretos, stack traces ni `ex.Message` crudo.

#### Scenario: Fallo de infraestructura

- **WHEN** un provider lanza una excepcion tecnica
- **THEN** retorna `500` sanitizado
- **AND** el log interno conserva trazabilidad estructurada

### Requirement: RQ-10 DI modular y controller neutral

Las estrategias MUST registrarse en `GestorDocumentalServiceCollectionExtensions`. El controller MUST permanecer sin SQL, repositories o reglas de contexto, y `Program.cs` MUST NOT registrar implementaciones concretas nuevas.

#### Scenario: Composicion valida

- **WHEN** se construye el contenedor
- **THEN** existe una estrategia unica por contexto y el controller depende solo del servicio coordinador

### Requirement: RQ-11 Evidencia automatizada y E2E live

El cambio MUST incluir unitarias, contrato/controller, DI, repository cuando aplique y E2E live contra API, JWT y MySQL reales. Un fixture faltante MUST fallar como precondicion y MUST NOT convertirse en skip silencioso.

#### Scenario: Matriz minima

- **WHEN** se ejecuta la validacion del cambio
- **THEN** cubre Radicacion entrante/saliente/sin direccion/con IDs Workflow, Workflow valido/inconsistente, Gestion Respuesta valida/incompleta, contexto desconocido y regresion V1/V2

### Requirement: RQ-12 Limites del cambio

El cambio MUST NOT modificar almacenamiento documental, terminacion Workflow, modelos/tablas persistentes ni crear un endpoint paralelo.

#### Scenario: Revision de alcance

- **WHEN** se inspecciona el diff final
- **THEN** no existen cambios productivos en componentes de almacenamiento ni migraciones de esquema
