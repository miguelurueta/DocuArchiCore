# jira-scrum-424 Specification

## Purpose
TBD - created by archiving change scrum-424-expediente-correcion-default-dependencia. Update Purpose after archive.
## Requirements
### Requirement: RQ-01 Trazabilidad y arquitectura
El cambio MUST conservar trazabilidad con SCRUM-424, aplicar `OPSXJ_BACKEND_RULES.md`, reutilizar rutas/componentes existentes y respetar la secuencia multi-repo aprobada.

#### Scenario: Revisión del cambio
- **WHEN** se revisan proposal, design, spec, tasks y PRs
- **THEN** identifican SCRUM-424, archivos afectados, repositorio responsable, dependencias y verificación por tarea

### Requirement: RQ-02 Contexto inicial separado del alcance
El backend MUST separar `AuthorizationScope` de `InitialExpedienteContext` y resolver el área principal real sin usar `AuthorizedAreaIds.FirstOrDefault()`.

#### Scenario: Área principal válida
- **WHEN** el usuario tiene área principal activa, del organigrama y autorizada
- **THEN** esa área aparece en `areasIniciales` y en `defaults.idArea`

#### Scenario: Área principal inválida
- **WHEN** el área principal está inactiva, pertenece a otro organigrama o queda fuera del alcance
- **THEN** `defaults.idArea` es `null` sin elegir otra área como fallback

### Requirement: RQ-03 Alcance efectivo de áreas
El backend MUST limitar áreas visibles y utilizables al organigrama seleccionado y al alcance efectivo del usuario.

#### Scenario: Usuario restringido
- **WHEN** consulta áreas de su organigrama
- **THEN** recibe su área principal válida más las explícitamente permitidas y ninguna ajena

#### Scenario: Manager global
- **WHEN** selecciona un organigrama
- **THEN** recibe todas y solo las áreas activas de ese organigrama

### Requirement: RQ-04 Defaults completos y compatibles
`GET /api/gestion-expedientes/create-model` MUST retornar defaults deterministas para organigrama, área, instrumento, ciclo, tipo de expediente, tipo de unidad documental, fondo, unidad de conservación y fecha inicial. En catálogos con atributo de actividad MUST usar configuración o unicidad compatible; en catálogos sin dicho atributo MUST usar el primer candidato compatible bajo un orden backend explícito y estable.

#### Scenario: Default válido
- **WHEN** existe un candidato inequívoco, activo, autorizado y compatible
- **THEN** el default pertenece a la colección de la respuesta y la combinación es aceptada por el POST

#### Scenario: Ambigüedad
- **WHEN** existen varios candidatos sin regla/configuración explícita
- **THEN** el default correspondiente es `null`

#### Scenario: Catálogo sin atributo de actividad
- **WHEN** `tipoUnidadDocumental` o los ciclos compatibles del instrumento contienen varios candidatos
- **THEN** el backend selecciona el primero del orden explícito y estable, y el valor pertenece a la colección y es aceptado por el POST

### Requirement: RQ-05 Instrumentos seleccionables
`GET /api/instrumentos-archivisticos` MUST conservar el consumo global y, en contexto de creación, filtrar por organigrama, área, visibilidad, estado activo y existencia de series seleccionables.

#### Scenario: Instrumento no utilizable
- **WHEN** pertenece a otro organigrama, está inactivo, no es visible, es incompatible con el área o no tiene series seleccionables
- **THEN** no aparece como opción de creación

### Requirement: RQ-06 Series por instrumento y área
`GET /api/instrumentos-archivisticos/{idInstrumento}/series?areaId={idArea}` MUST validar instrumento, área, organigrama y autorización, y devolver solo series que pertenezcan simultáneamente al instrumento y al área.

#### Scenario: Área ajena
- **WHEN** el área no está autorizada o pertenece a otro organigrama
- **THEN** la API rechaza la consulta sin exponer series

### Requirement: RQ-07 Subseries contextualizadas
La API de subseries y los lookups de creación/edición MUST validar `idInstrumento + idSerie + idSubSerie` y el alcance del área de la serie.

#### Scenario: Serie ajena al instrumento o alcance
- **WHEN** la serie no pertenece al instrumento o su área no está autorizada
- **THEN** responde como serie no encontrada en ese contexto y no expone subseries

### Requirement: RQ-08 Ciclos por tipo de instrumento
La API de ciclos MUST validar instrumento activo/visible y resolver `instrumento → idTipoInstrumento → ciclos`, usando `estado_ciclo_archivo` como discriminador del tipo y no como booleano.

#### Scenario: TRD y TVD
- **WHEN** se consultan instrumentos TRD y TVD
- **THEN** cada uno recibe exclusivamente ciclos compatibles con su tipo

### Requirement: RQ-09 POST como barrera de integridad
`POST /api/gestion-expedientes` MUST revalidar toda la jerarquía y autorización antes de consecutivo/transacción, manteniendo `FOR UPDATE`, log, índice XML, rollback y compensación.

#### Scenario: Resultado HTTP funcional
- **WHEN** procesa una solicitud
- **THEN** responde `201` válida, `400` request inválido, `403` área fuera de alcance, `404` referencia inexistente/no visible o `422` clasificación incompatible

### Requirement: RQ-10 Responsable opcional y textual
El creador autenticado MUST permanecer en `ID_USUARIO_GESTION`; `idResponsable` MUST eliminarse de defaults, requests, DTOs internos, servicios, repositorios, OpenAPI, ejemplos y pruebas, y el contrato canónico MUST aceptar nombre/identificación opcionales normalizados con `Trim`.

#### Scenario: Responsable textual
- **WHEN** llegan nombre/identificación, llegan vacíos o no se informan
- **THEN** guarda textos normalizados o `NULL`, sin inferir al creador ni resolver una identidad relacional

#### Scenario: Contrato sin identificador obsoleto
- **WHEN** se inspeccionan JSON, OpenAPI, implementación y pruebas
- **THEN** `idResponsable` no existe en ninguna capa del flujo de creación

### Requirement: RQ-11 Unidad de conservación y compatibilidad
La unidad MUST ser activa y obligatoria solo si el tipo de expediente la requiere. El cambio MUST preservar rutas, permisos, tenant/alias, retención, históricos, observabilidad segura y esquema físico.

#### Scenario: Tipo sin unidad requerida
- **WHEN** el tipo no requiere unidad de conservación
- **THEN** default y valor persistido pueden ser `null`

### Requirement: RQ-12 Documentación y evidencia E2E
Cada API modificada MUST actualizar su documentación propietaria y tener E2E real individual contra MySQL; además MUST existir documentación consolidada SCRUM-420 y un E2E encadenado de las ocho APIs que termine en `201`.

#### Scenario: Cierre incompleto
- **WHEN** falta documentación fuente/copia, E2E individual, `RequestId`, evidencia persistida o recorrido encadenado
- **THEN** SCRUM-424 no puede publicarse ni cerrarse

### Requirement: RQ-13 Autocomplete seguro de campos textuales
`POST /api/gestion-expedientes/campos/autocomplete` MUST ofrecer sugerencias opcionales para `nombreExpediente`, `aliasExpediente`, `nombreResponsable` e `identificacionResponsable` mediante allowlist fija, consulta parametrizada por prefijo, tenant y alcance efectivo de áreas. Para responsable MUST retornar nombre e identificación provenientes de la misma fila histórica.

#### Scenario: Sugerencia permitida
- **WHEN** un usuario autorizado consulta un campo permitido con al menos dos caracteres
- **THEN** recibe como máximo el límite aprobado, con valores distintos, orden determinista y sin datos fuera de su tenant/áreas

#### Scenario: Campo o búsqueda no permitida
- **WHEN** el request contiene campo desconocido, tabla/columna, texto vacío, prefijo corto o comodín global
- **THEN** responde `400` sin ejecutar una consulta masiva ni revelar metadatos internos

#### Scenario: Privacidad y texto libre
- **WHEN** se generan logs/evidencias o el usuario ignora una sugerencia
- **THEN** no se registra PII y el POST continúa aceptando texto libre o `NULL` sin crear una relación de identidad

