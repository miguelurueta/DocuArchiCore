# jira-scrum-397 Specification

## Purpose
TBD - created by archiving change scrum-397-lista-ciclos-archivo-instrumento. Update Purpose after archive.
## Requirements
### Requirement: RQ-01 — Trazabilidad
Los artefactos, pruebas y reportes MUST identificar SCRUM-397 y el requisito validado.

#### Scenario: Evidencia trazable
- **WHEN** se revisa cualquier evidencia del cambio
- **THEN** identifica SCRUM-397 y su requisito asociado

### Requirement: RQ-02 — Endpoint autenticado
El sistema MUST exponer `GET /api/instrumentos-archivisticos/{idInstrumento:int}/ciclos` con autorización y sin aceptar alias empresarial ni tipo de instrumento desde el cliente.

#### Scenario: Solicitud válida
- **WHEN** un usuario autenticado consulta un identificador positivo
- **THEN** el backend obtiene alias, identidad y contexto desde la autenticación

#### Scenario: Identificador inválido
- **WHEN** `idInstrumento` es cero o negativo
- **THEN** responde `400`

#### Scenario: Sin autenticación
- **WHEN** no existe identidad autenticada
- **THEN** responde `401`

### Requirement: RQ-03 — Resolución del instrumento
El backend MUST comprobar que el instrumento existe dentro de la conexión empresarial autenticada y MUST resolver internamente su tipo.

#### Scenario: Instrumento existente
- **WHEN** el instrumento existe en el contexto empresarial
- **THEN** su tipo es usado para consultar ciclos

#### Scenario: Instrumento inexistente
- **WHEN** el instrumento no existe en ese contexto
- **THEN** responde `404` sin revelar información de otra empresa

### Requirement: RQ-04 — Compatibilidad legacy
La consulta MUST conservar la regla verificable de `ClassGaExpediente.Lista_ciclo_archivo_instrumento`: seleccionar `Id_tipos_ciclo_archivo` y `Nombre_Tipo_ciclo_archivo` desde `ra_de_tipos_ciclos_archivo` donde `estado_ciclo_archivo` coincide con el tipo resuelto del instrumento.

#### Scenario: Instrumento TRD
- **WHEN** el tipo resuelto corresponde a TRD
- **THEN** retorna exactamente los ciclos configurados para ese tipo

#### Scenario: Instrumento TVD
- **WHEN** el tipo resuelto corresponde a TVD
- **THEN** retorna exactamente los ciclos configurados para ese tipo

### Requirement: RQ-05 — Resultado vacío
El sistema MUST NOT inventar ciclos ni reproducir el elemento visual vacío del `DropDownList` legacy.

#### Scenario: Tipo sin configuración
- **WHEN** no existen filas configuradas para el tipo resuelto
- **THEN** responde `200` con una colección vacía

### Requirement: RQ-06 — Contrato tipado verificable
El endpoint MUST retornar `AppResponses<List<CicloArchivoDto>>` con `IdCiclo:int`, `NombreCiclo:string`, `IdInstrumento:int`, `IdTipoInstrumento:int` y `TipoInstrumento:string`. El DTO MUST NOT incluir `Activo` porque el esquema verificado no contiene una fuente booleana de actividad.

#### Scenario: Fuente de cada propiedad
- **WHEN** se valida el contrato DTO definitivo
- **THEN** cada una de sus cinco propiedades está trazada a columna o contexto implementado y probado, sin constantes de actividad inventadas

### Requirement: RQ-07 — Arquitectura y seguridad
La implementación MUST usar Controller, Service, Repository, DTO, DI modular, `DapperCrudEngine`, `QueryOptions` y parámetros; MUST NOT usar SQL concatenado, Session, ASMX legacy ni alias del frontend.

#### Scenario: Fronteras estructurales
- **WHEN** se ejecutan pruebas de arquitectura y DI
- **THEN** fallan ante dependencias de capa o registros incorrectos

### Requirement: RQ-08 — Errores y observabilidad
Los fallos MUST usar el catálogo y la fábrica de errores, incluir `requestId`, `Code`, `UserMessage` y `metaStatus`, y excluir secretos, SQL y excepciones crudas.

#### Scenario: Fallo de infraestructura
- **WHEN** falla el acceso a datos
- **THEN** retorna `500` sanitizado y registra solo metadatos permitidos

### Requirement: RQ-09 — Pruebas automáticas focales
El cambio MUST incluir pruebas unitarias, repository, contrato HTTP/JSON, arquitectura, DI y sanitización para RQ-02 a RQ-08.

#### Scenario: Suite focal
- **WHEN** se ejecuta el filtro `InstrumentoArchivisticoCiclo`
- **THEN** valida las ramas funcionales y estructurales implementadas

### Requirement: RQ-10 — E2E contra API y MySQL reales
El cambio MUST ejecutar una prueba E2E contra una API integrada y una base MySQL reales, validando contenido y no solamente códigos HTTP.

#### Scenario: Datos reales TRD y TVD
- **WHEN** existen instrumentos reales obligatorios de ambos tipos
- **THEN** la respuesta de cada instrumento coincide en identificadores, nombres y cantidad con la consulta MySQL por su tipo resuelto

#### Scenario: Contratos alternativos reales
- **WHEN** se ejecutan solicitudes inválida, no autenticada, inexistente y válida sin filas
- **THEN** se observan respectivamente `400`, `401`, `404` y `200` con colección vacía

#### Scenario: Precondición ausente
- **WHEN** falta un instrumento TRD, TVD, caso vacío o configuración necesaria declarada obligatoria
- **THEN** la E2E falla o queda bloqueada con el motivo y nunca reporta aprobación falsa

#### Scenario: Evidencia segura
- **WHEN** termina la E2E
- **THEN** genera un contrato JSON con fixture, consultas y resultados reales, sin credenciales ni cadenas de conexión

### Requirement: RQ-11 — Esquema técnico trazable al código
El cambio MUST entregar un esquema técnico legible con cajas, flechas y decisiones que represente Cliente → Controller → Service → Repository → Respuesta y MUST actualizarlo después de terminar la implementación.

#### Scenario: Contenido del flujo
- **WHEN** se revisa el esquema final
- **THEN** cada bloque indica clases e interfaces implementadas, métodos exactos, parámetros y tipos, retornos, validaciones, reglas, seguridad, filtros y resultados

#### Scenario: Alternativas y errores
- **WHEN** el código contiene decisiones por rol, tipo, existencia, datos o error
- **THEN** el esquema representa cada rama implementada y su código HTTP sin agregar ramas conceptuales

#### Scenario: Correspondencia estructural
- **WHEN** se ejecuta la prueba automática de documentación
- **THEN** falla si falta el diagrama o si una clase, interfaz, método, pertenencia, parámetro o retorno no coincide con los metadatos compilados

