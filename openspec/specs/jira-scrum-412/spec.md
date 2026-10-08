# jira-scrum-412 Specification

## Purpose
TBD - created by archiving change scrum-412-implementacion-api-sub-series. Update Purpose after archive.
## Requirements
### Requirement: RQ-01 Catálogo autorizado de subseries
El backend MUST exponer `GET /api/instrumentos-archivisticos/{idInstrumento:int}/series/{idSerie:int}/subseries`, protegido con JWT y sin aceptar `areaId`, alias, usuario o scope desde el cliente.

#### Scenario: Serie válida
- **WHEN** los IDs son positivos y la serie pertenece a un instrumento visible
- **THEN** responde 200 con `AppResponses<IReadOnlyList<InstrumentoArchivisticoSubSerieDto>>`
- **AND** cada elemento contiene solo `idSubSerie`, `codigoSubSerie`, `nombreSubSerie`, `idSerie`, `idInstrumento` y `seleccionable`

#### Scenario: Serie válida sin subseries
- **WHEN** no existen subseries para una relación válida
- **THEN** responde 200 con `data: []`

### Requirement: RQ-02 Alcance y anti-enumeración
El backend MUST resolver identidad y alcance desde el contexto autenticado y validar instrumento, relación serie-instrumento y área autorizada.

#### Scenario: Instrumento invisible
- **WHEN** un usuario restringido consulta un instrumento fuera de alcance
- **THEN** responde 404 `INSTRUMENTO_NOT_FOUND`

#### Scenario: Serie ajena o fuera de área
- **WHEN** la serie no pertenece al instrumento o su área no está autorizada
- **THEN** responde 404 `INSTRUMENTO_SERIE_NOT_FOUND`

### Requirement: RQ-03 Validación y errores sanitizados
La API MUST responder errores `AppResponses` con `Code`, `UserMessage`, `Field`, `meta.Status` y `meta.RequestId`, sin datos técnicos sensibles.

#### Scenario: IDs inválidos
- **WHEN** `idInstrumento <= 0`
- **THEN** responde 400 `INSTRUMENTO_ID_INVALID`
- **WHEN** `idSerie <= 0`
- **THEN** responde 400 `INSTRUMENTO_SERIE_ID_INVALID`

#### Scenario: Fallo técnico
- **WHEN** falla el repositorio
- **THEN** responde 500 `INSTRUMENTO_SUBSERIES_LIST_FAILED` sin mensaje crudo, SQL, rutas o stack trace

### Requirement: RQ-04 Mapeo público
El catálogo MUST usar `Id_SubSeries`, `Codigo_Arbitrario` o `Consecutivo_Subserie` como fallback, y MUST determinar `seleccionable` con estado activo y público.

#### Scenario: Orden por nombre
- **WHEN** el repositorio lista las subseries válidas para una serie y un instrumento
- **THEN** las ordena por `Nombre_Subserie` ascendente
- **AND** usa `Id_SubSeries` ascendente como desempate estable

#### Scenario: Código y estado
- **WHEN** `Codigo_Arbitrario` tiene valor
- **THEN** se usa como `codigoSubSerie`
- **WHEN** está vacío
- **THEN** se usa `Consecutivo_Subserie` en formato invariante
- **WHEN** `Estado_SubSerie != 1` OR `Estado_Publico_Sub_Serie != 1`
- **THEN** `seleccionable` es `false`

### Requirement: RQ-05 Precarga segura de responsable
`edit-model` MUST devolver `idResponsable` solo si la identificación persistida coincide con exactamente un responsable activo del tenant.

#### Scenario: Coincidencia única
- **WHEN** existe una única coincidencia activa
- **THEN** `idResponsable` contiene el ID canónico

#### Scenario: Coincidencia ausente o ambigua
- **WHEN** existen cero o varias coincidencias
- **THEN** `idResponsable` permanece `null`, se conserva el nombre y no se resuelve por nombre o usuario autenticado

### Requirement: RQ-06 Alcance uniforme
Ciclos y retención MUST aplicar la visibilidad usada por series y responder 404 ante instrumentos invisibles. Responsables MUST continuar como búsqueda tenant-wide por demanda, delimitada por `DefaultAlias`.

#### Scenario: Operación dependiente fuera de alcance
- **WHEN** un usuario restringido consulta ciclos o retención de un instrumento invisible
- **THEN** responde 404 sin revelar existencia

### Requirement: RQ-07 Arquitectura
La implementación MUST extender componentes existentes, usar `DapperCrudEngine` con `QueryOptions`, conservar DI modular y cumplir `OPSXJ_BACKEND_RULES.md`.

#### Scenario: Revisión estructural
- **WHEN** se inspecciona el cambio
- **THEN** no existe SQL en controller/service, Dapper directo, `/api/trd/*`, registro paralelo o nueva dependencia de `MiApp.Models`

### Requirement: RQ-08 Compatibilidad
El cambio MUST conservar `idSubSerie` anulable, cálculo autoritativo de retención y carga bajo demanda.

#### Scenario: Expediente sin subserie
- **WHEN** frontend omite `idSubSerie`
- **THEN** create/update continúan aceptándolo cuando la clasificación lo permita

### Requirement: RQ-09 Observabilidad y pruebas
La operación MUST registrar requestId, usuarioId, IDs, etapa, duración, cantidad, código y HTTP sin datos personales, y MUST contar con pruebas unitarias, contrato, DI, Swagger y E2E real o bloqueo formal.

#### Scenario: Consulta completada
- **WHEN** termina una consulta
- **THEN** existe telemetría segura y evidencia reproducible

### Requirement: RQ-10 Documentación frontend
La documentación MUST describir ruta, DTO, errores, alcance, responsable y secuencia instrumento → serie → subserie sin afirmar que subseries vienen en create/edit-model.

#### Scenario: Revisión documental
- **WHEN** frontend consulta la documentación
- **THEN** coincide con el código final

