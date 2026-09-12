# jira-scrum-396 Specification

## Purpose

Definir el contrato implementado por SCRUM-396 para listar series archivísticas con alcance calculado exclusivamente en backend.

## Requirements

### Requirement: RQ-01 — Trazabilidad
Artefactos, documentación y reportes MUST identificar SCRUM-396.

#### Scenario: Evidencia trazable
- **WHEN** se revisan los artefactos y reportes
- **THEN** identifican SCRUM-396 y el requisito validado

### Requirement: RQ-02 — Endpoint sin área del cliente
El sistema MUST exponer `GET /api/instrumentos-archivisticos/{idInstrumento}/series` con autorización y MUST NOT aceptar `areaId` para decidir alcance. Un ID cero o negativo MUST responder `400`; una solicitud sin autenticación MUST responder `401`.

#### Scenario: Consulta autenticada
- **WHEN** un usuario autenticado consulta un ID positivo
- **THEN** el alcance se obtiene del backend sin aceptar `areaId`

### Requirement: RQ-03 — Instrumento contextual
El sistema MUST validar existencia dentro de la conexión seleccionada por el alias empresarial autenticado y, para restringidos, pertenencia al organigrama activo. Un instrumento inexistente o fuera de alcance MUST responder `404` sin revelar su existencia en otro contexto.

#### Scenario: Instrumento invisible
- **WHEN** el instrumento no existe o no pertenece al contexto restringido
- **THEN** responde `404` con información sanitizada

### Requirement: RQ-04 — Manager
El manager MUST listar todas las series del instrumento accesible mediante el alias empresarial autenticado, sin filtro adicional de área u organigrama.

#### Scenario: Manager multiárea
- **WHEN** el instrumento contiene series de varias áreas
- **THEN** el manager recibe todas sus series

### Requirement: RQ-05 — Restringido
El backend MUST calcular la unión del área principal y las áreas adicionales permitidas dentro del organigrama activo. Una serie de un área no autorizada MUST quedar excluida y la ausencia de alcance aplicable MUST responder `403`.

#### Scenario: Principal y adicional
- **WHEN** existen series en el área principal, una adicional autorizada y otra no autorizada
- **THEN** retorna las dos primeras y excluye la tercera

### Requirement: RQ-06 — TRD y TVD uniformes
El sistema MUST aplicar la misma política manager/restringido a instrumentos TRD y TVD.

#### Scenario: Política uniforme
- **WHEN** un restringido consulta instrumentos TRD y TVD
- **THEN** ambos se filtran por el mismo conjunto de áreas autorizadas

### Requirement: RQ-07 — Contrato exitoso
El endpoint MUST retornar `AppResponses<IReadOnlyList<InstrumentoArchivisticoSerieDto>>`. El DTO MUST contener `IdSerie:int`, `CodigoSerie:string`, `NombreSerie:string`, `IdInstrumento:int`, `IdArea:int?` y `Seleccionable:bool`. Un instrumento autorizado sin coincidencias MUST responder `200` con una lista vacía.

#### Scenario: Resultado vacío
- **WHEN** un instrumento autorizado no tiene series coincidentes
- **THEN** responde `200` con una colección vacía tipada

### Requirement: RQ-08 — Arquitectura y seguridad
La implementación MUST respetar las capas Controller, Service/Policy, Repository y DTO; usar DI modular y consultas Dapper parametrizadas; y producir errores y observabilidad sanitizados sin secretos, SQL ni excepciones crudas.

#### Scenario: Fallo de infraestructura
- **WHEN** el acceso a datos falla
- **THEN** responde con código estable y datos técnicos sanitizados

### Requirement: RQ-09 — Pruebas focales
El cambio MUST conservar pruebas unitarias, de repositorio, contrato, arquitectura, DI y documentación para las ramas funcionales y estructurales.

#### Scenario: Suite focal
- **WHEN** se ejecutan las pruebas de instrumentos archivísticos
- **THEN** todas las ramas funcionales y estructurales implementadas son verificadas

### Requirement: RQ-10 — E2E real
El cambio MUST probar contra API integrada y base real los perfiles manager y restringido, TRD y TVD, contenido completo, área principal, área adicional y ausencia de filtración. Si falta una precondición obligatoria, la prueba MUST fallar o quedar bloqueada y nunca aprobar falsamente.

#### Scenario: Ejecución real
- **WHEN** existen credenciales y datos reales obligatorios
- **THEN** la evidencia compara API con MySQL y demuestra contenido y no filtración
