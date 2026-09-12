# jira-scrum-396 Specification

## Purpose

Definir el contrato implementado por SCRUM-396 para listar series archivísticas con alcance calculado exclusivamente en backend.

## Requirements

### Requirement: RQ-01 — Trazabilidad
Artefactos, documentación y reportes MUST identificar SCRUM-396.

#### Scenario: Evidencia
- **WHEN** se revisa el cambio
- **THEN** cada evidencia identifica ticket y requisito validado

### Requirement: RQ-02 — Endpoint sin área del cliente
El sistema MUST exponer `GET /api/instrumentos-archivisticos/{idInstrumento}/series` con autorización y MUST NOT aceptar `areaId` para decidir alcance.

#### Scenario: Identificador válido
- **WHEN** un autenticado consulta un ID positivo
- **THEN** usa solo identidad y contexto de backend

#### Scenario: Identificador inválido
- **WHEN** el ID es cero o negativo
- **THEN** responde `400`

#### Scenario: Sin autenticación
- **WHEN** no hay identidad válida
- **THEN** responde `401`

### Requirement: RQ-03 — Instrumento contextual
El sistema MUST validar existencia dentro de la conexión seleccionada por el alias empresarial autenticado y, para restringidos, pertenencia al organigrama activo reutilizando el alcance de SCRUM-395.

#### Scenario: Inexistente
- **WHEN** no existe en el contexto empresarial
- **THEN** responde `404` sanitizado

#### Scenario: Fuera de alcance
- **WHEN** existe pero el usuario no accede a su contexto
- **THEN** responde `404` sin revelar si existe fuera de su alcance

### Requirement: RQ-04 — Manager
El manager MUST listar todas las series del instrumento accesible mediante el alias empresarial autenticado, sin filtro adicional de área u organigrama.

#### Scenario: Varias áreas
- **WHEN** existen series del instrumento en varias áreas
- **THEN** devuelve las series reales de todas ellas

### Requirement: RQ-05 — Restringido
El backend MUST calcular área principal más áreas adicionales permitidas; MUST NOT tratar permisos de nivel como permisos directos de serie.

#### Scenario: Principal y adicional
- **WHEN** hay series del instrumento en ambas clases de área autorizada
- **THEN** pueden aparecer en la respuesta

#### Scenario: Área no autorizada
- **WHEN** una serie pertenece a otra área
- **THEN** no aparece

#### Scenario: Sin alcance aplicable
- **WHEN** no hay áreas autorizadas aplicables
- **THEN** responde `403`

### Requirement: RQ-06 — TRD y TVD uniformes
El sistema MUST aplicar la misma política manager/restringido a TRD y TVD.

#### Scenario: Restringido TRD/TVD
- **WHEN** consulta cualquiera de los dos tipos
- **THEN** recibe solo series de sus áreas autorizadas

### Requirement: RQ-07 — Contrato exitoso
El endpoint MUST retornar `AppResponses<IReadOnlyList<InstrumentoArchivisticoSerieDto>>` con los seis campos tipados de D-08.

#### Scenario: Con coincidencias
- **WHEN** existen series autorizadas
- **THEN** responde `200` con datos reales completos

#### Scenario: Sin coincidencias
- **WHEN** el instrumento es válido/autorizado pero no coincide ninguna serie
- **THEN** responde `200` con lista vacía

### Requirement: RQ-08 — Arquitectura y seguridad
La implementación MUST respetar `OPSXJ_BACKEND_RULES.md`, capas, DI modular, Dapper parametrizado, errores/observabilidad sanitizados y sin secretos.

#### Scenario: Fronteras
- **WHEN** se ejecutan pruebas de arquitectura y DI
- **THEN** detectan dependencias o registros incorrectos

#### Scenario: Fallo de datos
- **WHEN** falla infraestructura
- **THEN** responde con `requestId`, `Code`, `UserMessage` y `metaStatus`, sin SQL ni excepción cruda

### Requirement: RQ-09 — Pruebas focales
El cambio MUST incluir pruebas unitarias, repository, contrato, DI y documentación para RQ-02 a RQ-08.

#### Scenario: Suite focal
- **WHEN** se ejecuta el filtro `InstrumentoArchivisticoSerie`
- **THEN** valida todas las ramas funcionales y estructurales

### Requirement: RQ-10 — E2E real
El cambio MUST ejecutar escenarios contra API integrada y base real, validando contenido y no fuga, no solamente HTTP.

#### Scenario: Manager y restringido
- **WHEN** se autentican ambos perfiles
- **THEN** los reportes demuestran IDs/nombres/áreas reales y exclusión no autorizada

#### Scenario: TRD y TVD
- **WHEN** existen datos reales de ambos tipos
- **THEN** demuestran la misma política

#### Scenario: Falta de precondición
- **WHEN** faltan datos obligatorios para demostrar una rama
- **THEN** falla o queda bloqueada, nunca aprobada
