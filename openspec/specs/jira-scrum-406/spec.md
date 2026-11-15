# jira-scrum-406 Specification

## Purpose
TBD - created by archiving change scrum-406-api-autocomplete-consulta-previa. Update Purpose after archive.
## Requirements
### Requirement: RQ-01 Endpoint autenticado de autocomplete
El sistema MUST exponer `POST /api/radicacion/consulta-previa/plantillas/{idPlantilla}/campos/{nombreCanonico}/autocomplete` bajo `[Authorize]` y `AppResponses<T>`.

#### Scenario: Autenticación y claims válidos
- **WHEN** un cliente autenticado envía una solicitud válida y posee `defaulalias` y `usuarioid`
- **THEN** el controller pasa el alias y usuario validados al servicio y retorna el HTTP resuelto por el catálogo real

#### Scenario: Credenciales o claims inválidos
- **WHEN** falta el JWT
- **THEN** el middleware retorna `401` sin invocar el repositorio
- **WHEN** el JWT es válido pero falta `defaulalias` o `usuarioid` válido
- **THEN** el controller retorna `400` sin invocar el repositorio

### Requirement: RQ-02 Contrato público sin identificadores físicos
El request MUST aceptar únicamente `tipo`, `texto`, `limite` y `contexto`; alias, usuario, tabla, columna, proveedor y SQL MUST NOT formar parte del contrato.

#### Scenario: Propiedades físicas maliciosas
- **WHEN** el cliente agrega `defaultDbAlias`, `tbl_control`, `name_campo`, tabla, columna o proveedor
- **THEN** esos valores no alteran tenant, fuente, columna ni estrategia

#### Scenario: Contexto inicial cerrado
- **WHEN** `contexto` contiene una clave en la primera versión
- **THEN** el servicio retorna `400` antes del acceso a datos

### Requirement: RQ-03 Catálogo híbrido de campos
El sistema MUST combinar metadata de plantilla con un catálogo interno versionado para autorizar autocomplete.

#### Scenario: Campo dinámico autorizado
- **WHEN** el campo pertenece a la plantilla, está activo/visible, no es de sistema, es `DIGITACION` y figura en el catálogo
- **THEN** se habilita la estrategia configurada

#### Scenario: Metadata insuficiente
- **WHEN** `campo_sistema` es nulo, el campo no pertenece a la plantilla o no figura en el catálogo
- **THEN** no se infiere autocomplete

### Requirement: RQ-04 Campos fijos incluidos por estrategia
El sistema MUST clasificar todos los campos fijos conocidos sin excluirlos globalmente del alcance.

#### Scenario: Proveedores especializados
- **WHEN** se solicita `remitente`, `destinatario` o `radicado`
- **THEN** se usa respectivamente el adaptador de tercero, destinatario restringido o radicado, sin fallback silencioso a `distinct_values`

#### Scenario: Campo de fecha
- **WHEN** se construye metadata para `fechaRadicacion`
- **THEN** conserva control de fecha/rango y autocomplete deshabilitado

### Requirement: RQ-05 Resolución servidor-side compartida
Query y Autocomplete MUST resolver columnas mediante una política compartida y una allowlist servidor-side.

#### Scenario: Fuente histórica autorizada
- **WHEN** un campo `distinct_values` es válido
- **THEN** se consulta la tabla acreditada para la plantilla explícita, restringida por `idPlantilla` y con dirección contrastada desde configuración; la modalidad Nuevo/Anexo/Relacionado no se interpreta como dirección

#### Scenario: Columna no autorizada
- **WHEN** la columna no pertenece a la allowlist defensiva
- **THEN** no se ejecuta la consulta

### Requirement: RQ-06 Resultado compatible con Query
Cada sugerencia MUST contener `value` y `label`, y `value` MUST ser el valor que `ConsultaPreviaRadicadoQueryService` puede recibir en `Filtros[].Valor`.

#### Scenario: Respuesta exitosa o vacía
- **WHEN** existen coincidencias
- **THEN** retorna valores ordenados y sin duplicados con `hasMore` real
- **WHEN** no existen coincidencias
- **THEN** retorna `200`, `items: []` y `hasMore: false`

### Requirement: RQ-07 Límites del servidor
El servicio MUST usar límite predeterminado `20`, máximo absoluto `50` y rechazar límites fuera del rango permitido con `400`.

#### Scenario: Más resultados disponibles
- **WHEN** el repositorio obtiene `limite + 1` filas
- **THEN** el servicio devuelve solo `limite` y `hasMore: true` sin ejecutar `COUNT`

### Requirement: RQ-08 Acceso a datos seguro
Los repositorios nuevos MUST usar `IDapperCrudEngine` y `QueryOptions`; los valores de request MUST ir en `RawParameters` y los identificadores MUST surgir de allowlists.

#### Scenario: Texto con caracteres SQL
- **WHEN** el texto contiene caracteres especiales o contenido similar a SQL
- **THEN** permanece como parámetro y no modifica la estructura de la consulta

### Requirement: RQ-09 Metadata aditiva y compatibilidad
La estructura MUST publicar `control` y configuración opcional de autocomplete sin alterar controles existentes ni consumidores legacy.

#### Scenario: Campo no habilitado
- **WHEN** un campo no está autorizado para autocomplete
- **THEN** conserva su control actual y `select/Opciones` continúa funcionando

### Requirement: RQ-10 Errores sanitizados y trazables
El sistema MUST extender el catálogo/factory existente, conservar `requestId` y no exponer excepción, SQL, conexión, rutas, JWT ni datos sensibles.

#### Scenario: Fallo de repository o inesperado
- **WHEN** el acceso a datos falla o ocurre una excepción no controlada
- **THEN** se retorna el código estable y HTTP implementado sin detalles internos

### Requirement: RQ-11 Pruebas verificables
El cambio MUST incluir pruebas unitarias, repository/contrato, controller, DI y un inventario E2E real.

#### Scenario: E2E no disponible
- **WHEN** el ambiente no permite ejecutar el recorrido real estructura → sugerencia → query
- **THEN** el ticket no se declara cerrado y documenta comando, bloqueo, riesgo y reejecución

### Requirement: RQ-12 AS-BUILT fiel al código final
El flujo técnico MUST actualizarse después de estabilizar código y pruebas y antes del merge.

#### Scenario: Gate documental
- **WHEN** quedan marcadores `[POR IMPLEMENTAR]` o el diagrama contradice firmas, HTTP, filtros o pruebas reales
- **THEN** el cambio no está listo para publicación

### Requirement: RQ-13 Reglas backend y trazabilidad multi-repo
El cambio MUST respetar `openspec/context/OPSXJ_BACKEND_RULES.md`, `openspec/context/multi-repo-context.md` y conservar referencia a SCRUM-406.

#### Scenario: Revisión de artefactos
- **WHEN** se revisan propuesta, diseño y tareas
- **THEN** incluyen alcance por repositorio, composición de PR, validaciones y revisión arquitectónica

